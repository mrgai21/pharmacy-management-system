using Pharmacy.Application.Features.Items;

namespace Pharmacy.Tests;

/// <summary>
/// A printed barcode that does not scan is worse than none. These tests read the drawn bars back into
/// symbols and rebuild the text, so the pattern table and the checksum are checked rather than assumed.
/// </summary>
public sealed class Code128BarcodeTests
{
    private static string Decode(string value)
    {
        var modules = Code128Barcode.Modules(value);
        var widths = new List<int>();
        var symbols = new List<int>();
        var isBar = modules[0].IsBar;

        foreach (var module in modules)
        {
            Assert.Equal(isBar, module.IsBar);
            widths.Add(module.Width);
            isBar = !isBar;

            if (widths.Count == 6 || widths.Count == 7)
            {
                var symbol = Code128Barcode.ValueOf(widths);

                if (symbol is not null && (widths.Count == 6 || symbol == 106))
                {
                    symbols.Add(symbol.Value);
                    widths.Clear();
                }
            }
        }

        Assert.Empty(widths);
        Assert.Equal(104, symbols[0]);
        Assert.Equal(106, symbols[^1]);

        var checksum = symbols[0];

        for (var index = 1; index < symbols.Count - 2; index++)
        {
            checksum += symbols[index] * index;
        }

        Assert.Equal(checksum % 103, symbols[^2]);

        return string.Concat(symbols.Skip(1).Take(symbols.Count - 3).Select(symbol => (char)(symbol + ' ')));
    }

    [Theory]
    [InlineData("1234567890123")]
    [InlineData("PARA-500")]
    [InlineData("A")]
    [InlineData("2027-12-31 B-12")]
    public void A_barcode_reads_back_as_the_value_it_was_drawn_from(string value) =>
        Assert.Equal(value, Decode(value));

    [Fact]
    public void The_same_value_always_draws_the_same_bars()
    {
        var first = Code128Barcode.Modules("12345");
        var second = Code128Barcode.Modules("12345");

        Assert.Equal(first, second);
    }

    [Fact]
    public void A_different_value_draws_different_bars() =>
        Assert.NotEqual(Code128Barcode.Modules("12345"), Code128Barcode.Modules("12346"));

    [Fact]
    public void The_barcode_ends_with_the_stop_pattern()
    {
        var modules = Code128Barcode.Modules("42");
        var tail = modules.TakeLast(7).Select(module => module.Width).ToList();

        Assert.Equal([2, 3, 3, 1, 1, 1, 2], tail);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("عربي")]
    public void A_value_that_cannot_be_encoded_is_refused(string? value) =>
        Assert.False(Code128Barcode.IsEncodable(value));

    [Fact]
    public void The_svg_is_black_bars_on_a_white_sheet()
    {
        var svg = Code128Barcode.ToSvg("12345");

        Assert.StartsWith("<svg", svg);
        Assert.Contains("fill=\"#ffffff\"", svg);
        Assert.Contains("fill=\"#000000\"", svg);
        Assert.EndsWith("</svg>", svg);
    }
}
