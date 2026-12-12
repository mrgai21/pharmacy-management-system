using System.Text.Json;

namespace Pharmacy.DevTools.Api;

/// <summary>
/// Where each entry of a top-level array starts in the uploaded file, so a rejected herb is reported at
/// the line the developer can jump to instead of at an index they have to count.
/// </summary>
public static class JsonLines
{
    /// <summary>Maps a path such as <c>herbs[2]</c> to the 1-based line its object starts on.</summary>
    public static Dictionary<string, int> ForArrayEntries(byte[] utf8, params string[] arrayNames)
    {
        var lines = new Dictionary<string, int>(StringComparer.Ordinal);
        var wanted = new HashSet<string>(arrayNames, StringComparer.Ordinal);

        // A stack of property names, so an object knows which array holds it.
        var names = new Stack<string>();
        var index = 0;
        var pending = string.Empty;

        var reader = new Utf8JsonReader(utf8, new JsonReaderOptions { CommentHandling = JsonCommentHandling.Skip });

        while (reader.Read())
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.PropertyName:
                    pending = reader.GetString() ?? string.Empty;
                    break;
                case JsonTokenType.StartArray:
                    names.Push(wanted.Contains(pending) ? pending : string.Empty);
                    index = 0;
                    pending = string.Empty;
                    break;
                case JsonTokenType.EndArray:
                    if (names.Count > 0)
                    {
                        names.Pop();
                    }

                    break;
                case JsonTokenType.StartObject:
                    var arrayName = names.Count > 0 ? names.Peek() : string.Empty;
                    if (arrayName.Length > 0)
                    {
                        lines[$"{arrayName}[{index}]"] = LineOf(utf8, reader.TokenStartIndex);
                        index++;
                    }

                    break;
            }
        }

        return lines;
    }

    private static int LineOf(byte[] utf8, long offset)
    {
        var line = 1;

        for (var i = 0; i < offset && i < utf8.Length; i++)
        {
            if (utf8[i] == (byte)'\n')
            {
                line++;
            }
        }

        return line;
    }
}
