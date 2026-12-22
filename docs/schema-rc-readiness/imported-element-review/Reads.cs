// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Compare element values and XML exports across both public sessions.
// SPECIAL NOTES        : Diagnostic only. Runs against the pinned local package assembly.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 22-12-2026     | Creation                                                                                 |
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
        var values = new List<string>();
        foreach (var probe in group.GetProperty("cases").EnumerateArray())
        {
            var name = probe.GetProperty("id").GetString();
            if (id == "catalog/single/renamed" ? name != "wrong-name" : name is not ("text" or "alias" or "default"))
                continue;
            var xml = probe.GetProperty("instance").GetString()!;
            using var a = scalar.Assess(xml, context).Value;
            using var b = node.Assess(xml, context).Value;
            if (a is null || b is null || a.ScalarCount != 1)
                throw new InvalidOperationException($"Unexpected assessment for {id}/{name}");
            var value = a.ReadScalarItems(0).Single();
            var element = b.ReadElementItems([0]).Single();
            if (value.Kind != element.Kind || value.StringValue != element.StringValue)
                throw new InvalidOperationException($"Session mismatch for {id}/{name}");
            var root = XElement.Parse(xml);
            if (!XNode.DeepEquals(root, XElement.Parse(a.ExportXml())) ||
                !XNode.DeepEquals(root, XElement.Parse(b.ExportXml())))
                throw new InvalidOperationException($"Export mismatch for {id}/{name}");
            values.Add($"{name}/{value.Kind}/{value.StringValue}");
        }
        report.Add(id, values.ToArray());
    }
    File.WriteAllBytes(args[1], JsonSerializer.SerializeToUtf8Bytes(report));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
