using System.Text;

namespace ViTextEditor.Core.Editor;

/// <summary>
/// Approximates Vim's mb_get_class()/utf_class_buf() word classes.
/// Equal class values belong to the same lowercase word motion.
/// </summary>
internal static class VimWordClassifier
{
    internal const int Whitespace = 0;
    internal const int Punctuation = 1;
    internal const int Keyword = 2;
    internal const int Emoji = 3;
    internal const int Hiragana = 0x3040;
    internal const int Katakana = 0x30A0;
    internal const int Cjk = 0x4E00;
    internal const int Hangul = 0xAC00;

    internal static int Classify(string? character)
    {
        if (string.IsNullOrEmpty(character) || !Rune.TryGetRuneAt(character, 0, out var rune))
            return Punctuation;

        var value = rune.Value;
        if (Rune.IsWhiteSpace(rune)) return Whitespace;

        // Vim's default 'iskeyword' contains ASCII letters, digits and '_', and
        // Latin-1 letters. Other Latin-1 characters are punctuation.
        if (value < 0x100)
            return Rune.IsLetterOrDigit(rune) || value == '_' ? Keyword : Punctuation;

        // Vim assigns distinct classes to these scripts, so a lowercase word
        // motion stops when Japanese script changes.
        if (value is >= 0x3040 and <= 0x309F) return Hiragana;
        if (value is >= 0x30A0 and <= 0x30FF) return Katakana;
        if (value is >= 0x3300 and <= 0x9FFF or >= 0xF900 and <= 0xFAFF or
            >= 0x20000 and <= 0x2B81F or >= 0x2F800 and <= 0x2FA1F) return Cjk;
        if (value is >= 0xAC00 and <= 0xD7A3) return Hangul;

        // Emoji are a separate Vim word class. These blocks cover the modern
        // emoji ranges used in ordinary text without treating CJK as symbols.
        if (value is >= 0x1F000 and <= 0x1FAFF or >= 0x2600 and <= 0x27BF)
            return Emoji;

        if (IsVimUnicodeWhitespace(value)) return Whitespace;
        if (IsVimUnicodePunctuation(value)) return Punctuation;
        if (value is >= 0x2070 and <= 0x207F) return 0x2070;
        if (value is >= 0x2080 and <= 0x2094) return 0x2080;
        if (value is >= 0x2800 and <= 0x28FF) return 0x2800;

        // Vim treats most remaining Unicode characters as word characters.
        return Keyword;
    }

    private static bool IsVimUnicodeWhitespace(int value) =>
        value == 0x1680 || value is >= 0x2000 and <= 0x200B ||
        value is >= 0x2028 and <= 0x2029 || value == 0x202F ||
        value == 0x205F || value == 0x3000;

    private static bool IsVimUnicodePunctuation(int value) => value switch
    {
        0x037E or 0x0387 or 0x0589 or 0x060C or 0x061B or 0x061F or 0x06D4 or
        0x0970 or 0x0DF4 or 0x0E4F or 0x10FB or 0x0F85 or 0x3030 or 0x303D => true,
        _ when value is >= 0x055A and <= 0x055F => true,
        _ when value is >= 0x066A and <= 0x066D => true,
        _ when value is >= 0x0700 and <= 0x070D => true,
        _ when value is >= 0x0964 and <= 0x0965 => true,
        _ when value is >= 0x0E5A and <= 0x0E5B => true,
        _ when value is >= 0x0F04 and <= 0x0F12 => true,
        _ when value is >= 0x0F3A and <= 0x0F3D => true,
        _ when value is >= 0x104A and <= 0x104F => true,
        _ when value is >= 0x1361 and <= 0x1368 => true,
        _ when value is >= 0x169B and <= 0x169C => true,
        _ when value is >= 0x16EB and <= 0x16ED => true,
        _ when value is >= 0x1735 and <= 0x1736 => true,
        _ when value is >= 0x17D4 and <= 0x17DC => true,
        _ when value is >= 0x1800 and <= 0x180A => true,
        _ when value is >= 0x200C and <= 0x2027 => true,
        _ when value is >= 0x202A and <= 0x202E => true,
        _ when value is >= 0x2030 and <= 0x206F => true,
        _ when value is >= 0x20A0 and <= 0x27FF => true,
        _ when value is >= 0x2900 and <= 0x2998 => true,
        _ when value is >= 0x29D8 and <= 0x29DB => true,
        _ when value is >= 0x29FC and <= 0x29FD => true,
        _ when value is >= 0x2E00 and <= 0x2E7F => true,
        _ when value is >= 0x3001 and <= 0x3020 => true,
        _ when value is >= 0xFD3E and <= 0xFD3F => true,
        _ when value is >= 0xFE30 and <= 0xFE6B => true,
        _ when value is >= 0xFF00 and <= 0xFF0F => true,
        _ when value is >= 0xFF1A and <= 0xFF20 => true,
        _ when value is >= 0xFF3B and <= 0xFF40 => true,
        _ when value is >= 0xFF5B and <= 0xFF65 => true,
        _ when value is >= 0x1D000 and <= 0x1D24F => true,
        _ when value is >= 0x1D400 and <= 0x1D7FF => true,
        _ => false
    };
}
