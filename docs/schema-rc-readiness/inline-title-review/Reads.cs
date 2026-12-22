// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 22 December 2026
// PURPOSE              : Compare title values and XML exports across both public sessions.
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

using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Bosak.Schema;

try
{
    var options = new NativeSchemaSessionOptions(256, 256, 1024, 65536, 2, 256, 16, 256, 1024);
    var context = new NativeSchemaAssessmentContext(DateTimeOffset.UnixEpoch, 0);
    using var input = JsonDocument.Parse(File.ReadAllBytes(args[0]));
    var report = new Dictionary<string, string[]>();
    const string xml = """
        <t:root xmlns:t="http://xstest-tns"><title type="text">007</title><title type="number">007</title><title type="mixed">007</title><title type="mixed">abc</title><title>007</title></t:root>
        """;
    foreach (var group in input.RootElement.EnumerateArray())
    {
        var id = group.GetProperty("id").GetString()!;
        var uri = group.GetProperty("rootUri").GetString()!;
        var catalog = group.GetProperty("documents").Deserialize<Dictionary<string, string>>()!;
        using var scalar = NativeSchemaSession.Create(uri, catalog, options).Value;
        using var node = NativeSchemaNodeDataSession.Create(uri, catalog, options).Value;
        if (scalar is null || node is null) throw new InvalidOperationException(id);
        using var a = scalar.Assess(xml, context).Value;
        using var b = node.Assess(xml, context).Value;
        if (a is null || b is null || a.ScalarCount != 5)
            throw new InvalidOperationException($"Unexpected assessment for {id}, count {a?.ScalarCount}");
        var values = new string[5];
        for (var i = 0; i < values.Length; i++)
        {
            values[i] = Describe(a.ReadScalarItems(i).Single());
            if (values[i] != Describe(b.ReadElementItems([i]).Single()))
                throw new InvalidOperationException($"Session mismatch for {id} at {i}");
        }
        var root = XElement.Parse(xml);
        if (!XNode.DeepEquals(root, XElement.Parse(a.ExportXml())) ||
            !XNode.DeepEquals(root, XElement.Parse(b.ExportXml())))
            throw new InvalidOperationException($"Export mismatch for {id}");
        report.Add(id, values);
    }
    File.WriteAllBytes(args[1], JsonSerializer.SerializeToUtf8Bytes(report));
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

static string Describe(NativeScalarValue value) => value.Kind + "/" +
    (value.Kind == NativeScalarKind.Integer ? value.IntegerValue.ToString(CultureInfo.InvariantCulture) : value.StringValue);
