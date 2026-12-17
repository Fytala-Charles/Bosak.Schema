// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Checks issuer mutation and cancellation around stored container proofs.
// SPECIAL NOTES        : Unit tests verifying correctness of the underlying implementation.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 16-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Collections.Immutable;
using System.Text.Json;
using Bosak.XPath.Core.Schema;
using Bosak.XPath.Core.Xdm;
using Bosak.XPath.Runtime.Vm;
using Xunit;
using Xunit.Abstractions;
using Fixture = Bosak.XPath.Runtime.Tests.QueryTypedContainerTests.Fixture;

namespace Bosak.XPath.Runtime.Tests;

/// <summary>Checks issuer mutations across stored container and return boundaries.</summary>
/// <param name="output">Captures observed callback progress before assertions.</param>
public sealed class IssuerBoundaryTests(ITestOutputHelper output)
{
    private sealed class Issuer(IQueryTypedContainerIssuer inner, Func<bool> trigger, bool late, Action change)
        : IQueryTypedContainerIssuer
    {
        private bool pending;
        SchemaQueryEnvironment IQueryTypedContainerIssuer.Environment => inner.Environment;
        ISchemaAuthority IQueryTypedContainerIssuer.Authority => inner.Authority;
        void IQueryTypedContainerIssuer.ThrowIfUnavailable(CancellationToken token) => inner.ThrowIfUnavailable(token);

        bool IQueryTypedContainerIssuer.OwnsInput(ISchemaAssessmentInput original, IQuerySourceInput current)
        {
            if (pending)
            {
                pending = false;
                change();
            }
            return inner.OwnsInput(original, current);
        }

        bool IQueryTypedContainerIssuer.OwnsOrigin(ISchemaAssessmentOrigin origin,
            ISchemaAssessmentInput original, IQuerySourceInput current) => inner.OwnsOrigin(origin, original, current);

        bool IQueryTypedContainerIssuer.OwnsContainer(ISchemaTypedValue value,
            ISchemaAssessmentInput original, IQuerySourceInput current, ISchemaAssessmentOrigin? origin)
        {
            if (trigger())
            {
                if (late) pending = true;
                else change();
            }
            return inner.OwnsContainer(value, original, current, origin);
        }
    }

    /// <summary>Enumerates callback interruptions at each distinct kind of boundary.</summary>
    /// <returns>Cell count, completed ownership calls, local check ordinal, timing and mutation.</returns>
    public static IEnumerable<object[]> Cases()
    {
        foreach (var (count, done, ordinal) in new[] {
            (0, 0, 1), (0, 1, 1), (1, 1, 1), (1, 2, 1), (1, 3, 2), (2, 3, 2), (2, 4, 1), (2, 5, 2) })
        foreach (bool late in new[] { false, true })
        foreach (var fault in new[] { "cancel", "issuer", "source", "origin", "authority", "container", "throw" })
            yield return [count, done, ordinal, late, fault];
    }

    /// <summary>Requires refusal inside the reader before another authority operation.</summary>
    /// <param name="count">Stored cells.</param>
    /// <param name="done">Completed authority calls at injection.</param>
    /// <param name="ordinal">Container observation after that authority call.</param>
    /// <param name="late">Inject in the subsequent input callback.</param>
    /// <param name="fault">State transition or exception.</param>
    [Theory]
    [MemberData(nameof(Cases))]
    public void Refuse(int count, int done, int ordinal, bool late, string fault)
    {
        using var f = new Fixture();
        using var cancel = new CancellationTokenSource();
        var container = f.Value(count, true, false);
        var cells = Enumerable.Range(0, count).Select(i =>
            new QueryTypedContainer.Cell(XdmValue.FromInteger(i), f.Governing, f.Actual, f.Origin)).ToImmutableArray();
        int calls = 0, observations = 0;
        bool fired = false, delivered = false;
        f.Authority.OnOwn = _ => calls++;
        var issuer = new Issuer(f.Issuer, () => !fired && calls == done && ++observations == ordinal, late, () =>
        {
            fired = true;
            switch (fault)
            {
                case "cancel": cancel.Cancel(); break;
                case "issuer": f.Issuer.Available = false; break;
                case "source": f.Input.Available = false; break;
                case "origin": f.Issuer.OriginOwned = false; break;
                case "authority": f.Issuer.SelectedAuthority = new QueryTypedContainerTests.Authority(); break;
                case "container": f.Issuer.Values.Remove(container); break;
                case "throw": throw new FormatException("Injected callback failure");
            }
        });
        var error = Record.Exception(() => f.Run(op =>
        {
            var reader = new QueryTypedContainerReader(op, f.Snapshot, f.Session.Environment, issuer,
                f.Input, f.Origin, container, 8, 128, 128, cancel.Token);
            reader.ValidateStored(f.Governing, cells);
            delivered = true;
            return 0;
        }, cancel.Token));
        output.WriteLine(JsonSerializer.Serialize(new { count, done, ordinal, late, fault,
            fired, delivered, calls, error = error?.GetType().Name }));
        Assert.True(fired);
        Assert.False(delivered);
        Assert.Equal(done, calls);
        Assert.Empty(container.Reads);
        Assert.Equal(fault switch
        {
            "cancel" => typeof(OperationCanceledException),
            "issuer" or "source" => typeof(ObjectDisposedException),
            "throw" => typeof(FormatException),
            _ => typeof(ArgumentException)
        }, error?.GetType());
    }
}
