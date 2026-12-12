using System.Text;

namespace Pharmacy.Application.Features.Items;

/// <summary>One run of the barcode: a bar or a space, and how many modules wide it is.</summary>
public sealed record BarcodeModule(bool IsBar, int Width);

/// <summary>
/// Code 128 subset B, which every pharmacy scanner reads: the start symbol, one symbol per character,
/// a check symbol and the stop pattern. The widths below are the standard 107 patterns, and the tests
/// decode the result back to the text to prove the encoding is right.
/// </summary>
public static class Code128Barcode
{
    private const int StartB = 104;
    private const int Stop = 106;

    private static readonly int[][] Patterns =
    [
        [2,1,2,2,2,2],[2,2,2,1,2,2],[2,2,2,2,2,1],[1,2,1,2,2,3],[1,2,1,3,2,2],[1,3,1,2,2,2],
        [1,2,2,2,1,3],[1,2,2,3,1,2],[1,3,2,2,1,2],[2,2,1,2,1,3],[2,2,1,3,1,2],[2,3,1,2,1,2],
        [1,1,2,2,3,2],[1,2,2,1,3,2],[1,2,2,2,3,1],[1,1,3,2,2,2],[1,2,3,1,2,2],[1,2,3,2,2,1],
        [2,2,3,2,1,1],[2,2,1,1,3,2],[2,2,1,2,3,1],[2,1,3,2,1,2],[2,2,3,1,1,2],[3,1,2,1,3,1],
        [3,1,1,2,2,2],[3,2,1,1,2,2],[3,2,1,2,2,1],[3,1,2,2,1,2],[3,2,2,1,1,2],[3,2,2,2,1,1],
        [2,1,2,1,2,3],[2,1,2,3,2,1],[2,3,2,1,2,1],[1,1,1,3,2,3],[1,3,1,1,2,3],[1,3,1,3,2,1],
        [1,1,2,3,1,3],[1,3,2,1,1,3],[1,3,2,3,1,1],[2,1,1,3,1,3],[2,3,1,1,1,3],[2,3,1,3,1,1],
        [1,1,2,1,3,3],[1,1,2,3,3,1],[1,3,2,1,3,1],[1,1,3,1,2,3],[1,1,3,3,2,1],[1,3,3,1,2,1],
        [3,1,3,1,2,1],[2,1,1,3,3,1],[2,3,1,1,3,1],[2,1,3,1,1,3],[2,1,3,3,1,1],[2,1,3,1,3,1],
        [3,1,1,1,2,3],[3,1,1,3,2,1],[3,3,1,1,2,1],[3,1,2,1,1,3],[3,1,2,3,1,1],[3,3,2,1,1,1],
        [3,1,4,1,1,1],[2,2,1,4,1,1],[4,3,1,1,1,1],[1,1,1,2,2,4],[1,1,1,4,2,2],[1,2,1,1,2,4],
        [1,2,1,4,2,1],[1,4,1,1,2,2],[1,4,1,2,2,1],[1,1,2,2,1,4],[1,1,2,4,1,2],[1,2,2,1,1,4],
        [1,2,2,4,1,1],[1,4,2,1,1,2],[1,4,2,2,1,1],[2,4,1,2,1,1],[2,2,1,1,1,4],[4,1,3,1,1,1],
        [2,4,1,1,1,2],[1,3,4,1,1,1],[1,1,1,2,4,2],[1,2,1,1,4,2],[1,2,1,2,4,1],[1,1,4,2,1,2],
        [1,2,4,1,1,2],[1,2,4,2,1,1],[4,1,1,2,1,2],[4,2,1,1,1,2],[4,2,1,2,1,1],[2,1,2,1,4,1],
        [2,1,4,1,2,1],[4,1,2,1,2,1],[1,1,1,1,4,3],[1,1,1,3,4,1],[1,3,1,1,4,1],[1,1,4,1,1,3],
        [1,1,4,3,1,1],[4,1,1,1,1,3],[4,1,1,3,1,1],[1,1,3,1,4,1],[1,1,4,1,3,1],[3,1,1,1,4,1],
        [4,1,1,1,3,1],[2,1,1,4,1,2],[2,1,1,2,1,4],[2,1,1,2,3,2]
    ];

    private static readonly int[] StopPattern = [2,3,3,1,1,1,2];

    public static bool IsEncodable(string? value) =>
        !string.IsNullOrWhiteSpace(value) && value.All(character => character is >= ' ' and <= '~');

    /// <summary>The symbols a value encodes to, including the start, the check symbol and the stop.</summary>
    public static IReadOnlyList<int> Symbols(string value)
    {
        if (!IsEncodable(value))
        {
            throw new ArgumentException("The value cannot be encoded in Code 128 subset B.", nameof(value));
        }

        var symbols = new List<int> { StartB };

        foreach (var character in value)
        {
            symbols.Add(character - ' ');
        }

        var checksum = symbols[0];

        for (var index = 1; index < symbols.Count; index++)
        {
            checksum += symbols[index] * index;
        }

        symbols.Add(checksum % 103);
        symbols.Add(Stop);

        return symbols;
    }

    /// <summary>The bars and spaces of a value, in modules, ready to be drawn.</summary>
    public static IReadOnlyList<BarcodeModule> Modules(string value)
    {
        var modules = new List<BarcodeModule>();

        foreach (var symbol in Symbols(value))
        {
            var widths = symbol == Stop ? StopPattern : Patterns[symbol];
            var isBar = true;

            foreach (var width in widths)
            {
                modules.Add(new BarcodeModule(isBar, width));
                isBar = !isBar;
            }
        }

        return modules;
    }

    /// <summary>The symbol value a run of six widths stands for, or null when it is the stop pattern.</summary>
    public static int? ValueOf(IReadOnlyList<int> widths)
    {
        if (widths.Count == 7)
        {
            return widths.SequenceEqual(StopPattern) ? Stop : null;
        }

        if (widths.Count != 6)
        {
            return null;
        }

        for (var symbol = 0; symbol < Patterns.Length; symbol++)
        {
            if (widths.SequenceEqual(Patterns[symbol]))
            {
                return symbol;
            }
        }

        return null;
    }

    /// <summary>An SVG of the barcode, sized in modules so it prints sharply at any width.</summary>
    public static string ToSvg(string value, int moduleWidth = 2, int height = 60, int quietZone = 10)
    {
        var modules = Modules(value);
        var totalModules = modules.Sum(module => module.Width) + quietZone * 2;
        var width = totalModules * moduleWidth;
        var builder = new StringBuilder();
        var x = quietZone * moduleWidth;

        builder.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\" viewBox=\"0 0 {width} {height}\" role=\"img\">");
        builder.Append($"<rect width=\"{width}\" height=\"{height}\" fill=\"#ffffff\"/>");

        foreach (var module in modules)
        {
            var barWidth = module.Width * moduleWidth;

            if (module.IsBar)
            {
                builder.Append($"<rect x=\"{x}\" y=\"0\" width=\"{barWidth}\" height=\"{height}\" fill=\"#000000\"/>");
            }

            x += barWidth;
        }

        builder.Append("</svg>");

        return builder.ToString();
    }
}
