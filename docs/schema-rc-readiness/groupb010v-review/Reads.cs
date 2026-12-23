// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 23 December 2026
// PURPOSE              : Check direct and wrapped group values and XML exports across both public sessions.
// SPECIAL NOTES        : Diagnostic only. Runs against the pinned local package assembly.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 23-12-2026     | Creation                                                                                 |
//                      |==================|=======|================|=========================================================================================
// ===========================================================================================================================================================

using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;

try
{
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    using var input = JsonDocument.Parse(File.ReadAllBytes(args[0]));
    var report = new Dictionary<string, string[]>();
    foreach (var group in input.RootElement.EnumerateArray())
    {
        var id = group.GetProperty("id").GetString()!;
        var uri = group.GetProperty("rootUri").GetString()!;
        var catalog = group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        using var scalar = NativeSchemaSession.Create(uri, catalog, options).Value;
        using var node = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value;
        if (scalar is null || node is null) throw new InvalidOperationException(id);
        foreach (var probe in group.GetProperty("cases").EnumerateArray())
        {
            var key = id + "/" + probe.GetProperty("id").GetString();
            var xml = probe.GetProperty("instance").GetString()!;
            using var a = scalar.Assess(xml, context).Value;
            using var b = node.Assess(xml, context).Value;
            if (a is null || b is null)
                throw new InvalidOperationException($"Unexpected assessment for {key}");
            var root = XElement.Parse(xml, LoadOptions.PreserveWhitespace);
            var wrapped = root.Name == "doc";
            var owner = wrapped ? root.Elements().Single() : root;
            if (a.ScalarCount != owner.Elements().Count())
                throw new InvalidOperationException($"Unexpected child count for {key}");
            var values = new string[a.ScalarCount];
            for (var index = 0; index < a.ScalarCount; index++)
            {
                values[index] = Describe(a.ReadScalarItems(index).Single());
                if (values[index] != Describe(b.ReadElementItems(wrapped ? [0, index] : [index]).Single()))
                    throw new InvalidOperationException($"Session mismatch for {key} at {index}");
            }
            if (!XNode.DeepEquals(root, XElement.Parse(a.ExportXml(), LoadOptions.PreserveWhitespace)) ||
                !XNode.DeepEquals(root, XElement.Parse(b.ExportXml(), LoadOptions.PreserveWhitespace)))
                throw new InvalidOperationException($"Export mismatch for {key}");
            report.Add(key, values);
        }
    }
    File.WriteAllBytes(args[1], JsonSerializer.SerializeToUtf8Bytes(report));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

static string Describe(NativeScalarValue value) => value.Kind switch
{
    NativeScalarKind.String => "String/" + value.StringValue,
    NativeScalarKind.Integer => "Integer/" + value.IntegerValue.ToString(System.Globalization.CultureInfo.InvariantCulture),
    _ => throw new InvalidOperationException($"Unexpected kind {value.Kind}")
};
