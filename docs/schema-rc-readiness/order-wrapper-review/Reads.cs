// ===========================================================================================================================================================
// AUTHOR               : Charles Korthout
// CREATE DATE          : 25 December 2026
// PURPOSE              : Check ORDER values, attribute paths and XML exports through both public sessions.
// SPECIAL NOTES        : Diagnostic only. Runs against the pinned local package assembly.
//
// COPYRIGHT            : Fytala
// LICENSE              : LICENSE.md (Apache-2.0)
// SPDX-License-Identifier: Apache-2.0
// ===========================================================================================================================================================
// Change History:      |==================|=======|================|=========================================================================================
//                      |     Author       |Version|  Date          | Notes                                                                                    |
//                      |==================|=======|================|=========================================================================================
//                      | Charles Korthout | 0.1   | 25-12-2026     | Creation                                                                                 |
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
            var values = new List<string>();
            var seen = new HashSet<string>();
            if (a.AttributeCount != root.Attributes().Count() ||
                a.DescendantAttributeCount != root.Descendants().Attributes().Count())
                throw new InvalidOperationException($"Unexpected attribute count for {key}");
            for (var i = 0; i < a.AttributeCount + a.DescendantAttributeCount; i++)
            {
                var j = i - a.AttributeCount;
                var attribute = j < 0 ? a.ReadAttribute(i) : a.ReadDescendantAttribute(j);
                var value = Describe(j < 0 ? a.ReadAttributeItems(i).Single() : a.ReadDescendantAttributeItems(j).Single());
                var path = attribute.OwnerElementPath;
                var owner = root;
                foreach (var index in path) owner = owner.Elements().ElementAt(index);
                var name = string.Join("/", path) + "/@" + attribute.LocalName;
                if (attribute.NamespaceUri.Length != 0 || !seen.Add(name) || owner.Attribute(attribute.LocalName) is null ||
                    value != Describe(attribute.Value) || value != Describe(b.ReadAttributeItems(path, "", attribute.LocalName).Single()))
                    throw new InvalidOperationException($"Attribute mismatch for {key}");
                values.Add(name + "/" + value);
            }
            values.Sort(StringComparer.Ordinal);
            var leaf = 0;
            foreach (var field in root.Descendants().Where(e => !e.HasElements &&
                e.Name.LocalName is not ("item" or "shipping-address" or "billing-address")))
            {
                var path = field.AncestorsAndSelf().Reverse().Skip(1).Select(e => e.ElementsBeforeSelf().Count()).ToArray();
                var text = Describe(a.ReadScalarItems(leaf++).Single());
                if (text != Describe(b.ReadElementItems([.. path]).Single()))
                    throw new InvalidOperationException($"Field mismatch for {key}");
                values.Add(string.Join("/", path) + "/" + text);
            }
            if (leaf != a.ScalarCount) throw new InvalidOperationException($"Unexpected scalar count for {key}");
            if (!XNode.DeepEquals(root, XElement.Parse(a.ExportXml(), LoadOptions.PreserveWhitespace)) ||
                !XNode.DeepEquals(root, XElement.Parse(b.ExportXml(), LoadOptions.PreserveWhitespace)))
                throw new InvalidOperationException($"Export mismatch for {key}");
            report.Add(key, values.ToArray());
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
    NativeScalarKind.Decimal => "Decimal/" + value.DecimalValue.ToInvariantString(256),
    NativeScalarKind.Integer => "Integer/" + value.IntegerValue.ToString(System.Globalization.CultureInfo.InvariantCulture),
    _ => throw new InvalidOperationException($"Unexpected kind {value.Kind}")
};
