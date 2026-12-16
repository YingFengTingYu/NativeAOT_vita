using System.Buffers.Binary;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Xml.Linq;

// Shared with desktop tools. This project has no reference to the Vita SDK.
public static partial class Level
{
    [GeneratedRegex("^stage-([0-9]+)$", RegexOptions.CultureInvariant)]
    private static partial Regex StageName();

    public static int Load(string xml)
    {
        var stage = XElement.Parse(xml);
        var match = StageName().Match((string)stage.Attribute("name"));
        if (!match.Success) return -1;
        byte[] bytes = new byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(bytes, int.Parse(match.Groups[1].Value));
        var v = new Vector2(bytes[0], bytes[1]);
        return (int)Vector2.Dot(v, new Vector2(1, 256));
    }
}
