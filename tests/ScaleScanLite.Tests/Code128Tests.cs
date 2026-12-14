using ScaleScanLite.Core.Logic;
using Xunit;

namespace ScaleScanLite.Tests;

public class Code128Tests
{
    [Fact]
    public void Pattern_table_is_well_formed()
    {
        var table = Code128.PatternTable;
        Assert.Equal(107, table.Count);
        for (int i = 0; i < 106; i++)
        {
            Assert.Equal(6, table[i].Length);
            Assert.Equal(11, table[i].Sum(c => c - '0'));
        }

        Assert.Equal(13, table[106].Sum(c => c - '0'));     // Stop
        Assert.Equal(107, table.Distinct().Count());        // không có ký hiệu trùng
    }

    [Fact]
    public void Even_length_digits_use_code_c_with_correct_checksum()
    {
        Assert.True(Code128.TryGetSymbols("520006656409", out var s));
        // Start C, 52 00 06 65 64 09, checksum (105 + 52 + 0*2 + 6*3 + 65*4 + 64*5 + 9*6) % 103 = 88, Stop
        Assert.Equal(new[] { 105, 52, 0, 6, 65, 64, 9, 88, 106 }, s);

        Assert.True(Code128.TryEncode("520006656409", out var widths));
        Assert.Equal(101, widths.Sum());                    // 11*8 ký hiệu + 13 cho Stop
        Assert.Equal(55, widths.Length);
    }

    [Fact]
    public void Odd_length_digits_switch_to_code_b_for_the_last_digit()
    {
        Assert.True(Code128.TryGetSymbols("12345", out var s));
        Assert.Equal(new[] { 105, 12, 34, 100, 21, 54, 106 }, s);
    }

    [Fact]
    public void Text_uses_code_b()
    {
        Assert.True(Code128.TryGetSymbols("AB1", out var s));
        Assert.Equal(new[] { 104, 33, 34, 17, 50, 106 }, s);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("PO\t1")]
    [InlineData("Đơn")]
    public void Empty_or_unsupported_text_is_rejected(string? text)
        => Assert.False(Code128.TryEncode(text, out _));
}
