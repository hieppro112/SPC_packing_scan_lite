namespace ScaleScanLite.Core.Logic;

/// <summary>
/// Mã hóa chuỗi thành mã vạch Code 128 (máy quét barcode thông dụng đều đọc được).
/// Chuỗi toàn chữ số dùng bộ C (2 chữ số một ký hiệu, mã vạch ngắn hơn), còn lại dùng bộ B (ASCII 32–126).
/// Kết quả là độ rộng các vạch/khoảng trắng xen kẽ, bắt đầu bằng vạch đen, đơn vị là "module".
/// </summary>
public static class Code128
{
    private const int StartB = 104;
    private const int StartC = 105;
    private const int CodeB = 100;   // trong bộ C: chuyển sang bộ B
    private const int Stop = 106;

    // Độ rộng (vạch, trắng, vạch, trắng, vạch, trắng) của 107 ký hiệu; ký hiệu Stop có thêm một vạch cuối.
    private static readonly string[] Patterns =
    {
        "212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312", "132212", "221213",
        "221312", "231212", "112232", "122132", "122231", "113222", "123122", "123221", "223211", "221132",
        "221231", "213212", "223112", "312131", "311222", "321122", "321221", "312212", "322112", "322211",
        "212123", "212321", "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
        "231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121", "313121", "211331",
        "231131", "213113", "213311", "213131", "311123", "311321", "331121", "312113", "312311", "332111",
        "314111", "221411", "431111", "111224", "111422", "121124", "121421", "141122", "141221", "112214",
        "112412", "122114", "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
        "111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112", "421211", "212141",
        "214121", "412121", "111143", "111341", "131141", "114113", "114311", "411113", "411311", "113141",
        "114131", "311141", "411131", "211412", "211214", "211232", "2331112"
    };

    /// <summary>Bảng độ rộng của các ký hiệu (dùng cho kiểm tra).</summary>
    public static IReadOnlyList<string> PatternTable => Patterns;

    /// <summary>Các giá trị ký hiệu (gồm Start, dữ liệu, checksum, Stop); false nếu chuỗi rỗng hoặc có ký tự ngoài ASCII 32–126.</summary>
    public static bool TryGetSymbols(string? text, out List<int> symbols)
    {
        symbols = new List<int>();
        if (string.IsNullOrEmpty(text) || text.Any(ch => ch < 32 || ch > 126))
            return false;

        bool allDigits = text.All(char.IsAsciiDigit);
        if (allDigits && text.Length >= 2)
        {
            symbols.Add(StartC);
            int pairs = text.Length / 2;
            for (int i = 0; i < pairs; i++)
                symbols.Add((text[2 * i] - '0') * 10 + (text[2 * i + 1] - '0'));

            if (text.Length % 2 == 1)
            {
                symbols.Add(CodeB);
                symbols.Add(text[^1] - 32);
            }
        }
        else
        {
            symbols.Add(StartB);
            foreach (var ch in text)
                symbols.Add(ch - 32);
        }

        int checksum = symbols[0];
        for (int i = 1; i < symbols.Count; i++)
            checksum += symbols[i] * i;
        symbols.Add(checksum % 103);
        symbols.Add(Stop);
        return true;
    }

    /// <summary>Độ rộng vạch/khoảng trắng xen kẽ (bắt đầu bằng vạch đen), chưa gồm vùng trắng hai bên.</summary>
    public static bool TryEncode(string? text, out int[] widths)
    {
        widths = Array.Empty<int>();
        if (!TryGetSymbols(text, out var symbols))
            return false;

        var list = new List<int>(symbols.Count * 6 + 1);
        foreach (var s in symbols)
            foreach (var c in Patterns[s])
                list.Add(c - '0');

        widths = list.ToArray();
        return true;
    }
}
