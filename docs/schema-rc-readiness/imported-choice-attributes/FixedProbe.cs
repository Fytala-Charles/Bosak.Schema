// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 21 December 2026
// PURPOSE              : Verify typed reads and XML export for optional fixed integer attributes.
// SPECIAL NOTES        : Offline diagnostic for the two public assessment sessions.
//
// COPYRIGHT            : Fytala
// LICENSE              : license.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 21-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;

try
{
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    using var input = JsonDocument.Parse(File.ReadAllText(args.Single()));
    var augmented = 0;
    foreach (var group in input.RootElement.EnumerateArray())
    {
        var id = group.GetProperty("id").GetString()!;
        var root = group.GetProperty("rootUri").GetString()!;
        var files = new Dictionary<string, string> { [root] = group.GetProperty("documents").GetProperty(root).GetString()! };
        using var scalar = NativeSchemaSession.Create(root, files, options).Value!;
        using var node = NativeSchemaNodeDataSession.Create(root, files, options).Value!;
        foreach (var test in group.GetProperty("cases").EnumerateArray())
        {
            var label = test.GetProperty("id").GetString()!;
            var xml = test.GetProperty("instance").GetString()!;
            var first = scalar.Assess(xml, context);
            var second = node.Assess(xml, context);
            using var a = first.Value;
            using var b = second.Value;
            if (first.Outcome != second.Outcome) throw new InvalidOperationException(id);
            if (first.Outcome != NativeSchemaOutcome.Valid) continue;
            var nested = id.StartsWith("nested/", StringComparison.Ordinal);
            var expected = XElement.Parse(xml);
            var owner = nested ? expected.Elements().Single() : expected;
            if (label == "absent" && id.EndsWith("/fixed", StringComparison.Ordinal))
            {
                owner.SetAttributeValue("n", "37");
                augmented++;
            }
            if (!XNode.DeepEquals(expected, XElement.Parse(a!.ExportXml())) ||
                !XNode.DeepEquals(expected, XElement.Parse(b!.ExportXml())))
                throw new InvalidOperationException($"XML drift {id} {label}");
            if (owner.Attribute("n") is not { } value) continue;
            var scalarValue = nested ? a.ReadDescendantAttribute(0).Value : a.ReadAttribute(0).Value;
            var nodeValue = b.ReadAttribute(nested ? [0] : [], "", "n");
            if ((int)scalarValue.IntegerValue != (int)value || (int)nodeValue.IntegerValue != (int)value)
                throw new InvalidOperationException($"Typed value drift {id} {label}");
        }
    }
    if (augmented != 5) throw new InvalidOperationException("Unexpected fixed value count.");
    Console.WriteLine("Verified typed reads and XML export, including five schema-supplied values.");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
