// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 16 December 2026
// PURPOSE              : Verifies stored container guards and ownership callback refusal boundaries.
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
using Bosak.XPath.Core.Xdm;
using Bosak.XPath.Runtime.Vm;
using Xunit;
using Fixture = Bosak.XPath.Runtime.Tests.QueryTypedContainerTests.Fixture;

namespace Bosak.XPath.Runtime.Tests;

/// <summary>Exercises stored container proof boundaries under the real operation lifetime.</summary>
public sealed class StoredGuardReviewTests
{
    private static void Validate(Fixture f, int count, CancellationToken token)
    {
        var container = f.Value(count, true, false);
        var cells = Enumerable.Range(0, count).Select(i =>
            new QueryTypedContainer.Cell(XdmValue.FromInteger(i), f.Governing, f.Actual, f.Origin)).ToImmutableArray();
        f.Run(op =>
        {
            var reader = new QueryTypedContainerReader(op, f.Snapshot, f.Session.Environment, f.Issuer,
                f.Input, f.Origin, container, 8, 128, 128, token);
            reader.ValidateStored(f.Governing, cells);
            return 0;
        }, token);
        Assert.Empty(container.Reads);
    }

    /// <summary>Checks authority order and complete guards including the last cell.</summary>
    /// <param name="count">Number of stored cells.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(8)]
    public void SuccessfulProof(int count)
    {
        using var f = new Fixture();
        int authorities = 0, checks = 0, last = 0;
        f.Issuer.OnOwn = () => checks++;
        f.Authority.OnOwn = type =>
        {
            Assert.True(checks > last);
            last = checks;
            Assert.Same(authorities > 0 && authorities % 2 == 0 ? f.Actual : f.Governing, type);
            authorities++;
        };
        Validate(f, count, default);
        Assert.Equal(1 + 2 * count, authorities);
        Assert.True(checks > last);
    }

    /// <summary>Interrupts the governing, declared and actual callbacks across two cells.</summary>
    /// <param name="at">One-based callback position.</param>
    /// <param name="fault">Failure injected before the callback returns.</param>
    [Theory]
    [MemberData(nameof(Failures))]
    public void InterruptedProof(int at, string fault)
    {
        using var f = new Fixture();
        using var cancellation = new CancellationTokenSource();
        int calls = 0;
        f.Authority.OnOwn = type =>
        {
            if (++calls != at) return;
            switch (fault)
            {
                case "cancel": cancellation.Cancel(); break;
                case "source": f.Input.Available = false; break;
                case "issuer": f.Issuer.Available = false; break;
                case "origin": f.Issuer.OriginOwned = false; break;
                case "input": f.Issuer.InputOwned = false; break;
                case "container": f.Issuer.Values.Clear(); break;
                case "deny": f.Authority.Types.Remove(type); break;
                case "throw": throw new FormatException("Injected");
            }
        };
        var error = Record.Exception(() => Validate(f, 2, cancellation.Token));
        Assert.Equal(at, calls);
        switch (fault)
        {
            case "cancel": Assert.IsType<OperationCanceledException>(error); break;
            case "issuer":
            case "source": Assert.IsType<ObjectDisposedException>(error); break;
            case "throw": Assert.IsType<FormatException>(error); break;
            default: Assert.IsType<ArgumentException>(error); break;
        }
    }

    /// <summary>Enumerates each callback and interruption.</summary>
    /// <returns>Pairs of callback position and injected failure.</returns>
    public static IEnumerable<object[]> Failures()
    {
        foreach (var at in Enumerable.Range(1, 5))
            foreach (var fault in new[] { "cancel", "source", "issuer", "origin", "input", "container", "deny", "throw" })
                yield return [at, fault];
    }
}
