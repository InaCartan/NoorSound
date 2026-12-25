// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

namespace NoorSound.Controls;

// A Label for names that can be in English or in Arabic (audio titles, playlist names, uploaders).
// When the text is Arabic it switches to the Amiri font, makes the letters a bit bigger
// (Amiri is a small font) and reads from right to left.
//
// Use TextSize instead of FontSize, and LatinFont / ArabicFont instead of FontFamily.
public class BilingualLabel : Label
{
    private double _textSize = 14;
    private string _latinFont = "OpenSansRegular";
    private string _arabicFont = "AmiriRegular";

    public double TextSize
    {
        get => _textSize;
        set { _textSize = value; ApplyFont(); }
    }

    public string LatinFont
    {
        get => _latinFont;
        set { _latinFont = value; ApplyFont(); }
    }

    public string ArabicFont
    {
        get => _arabicFont;
        set { _arabicFont = value; ApplyFont(); }
    }

    // True: the text stands in the middle (for titles under a centred cover)
    private bool _isCentered;

    public bool IsCentered
    {
        get => _isCentered;
        set { _isCentered = value; ApplyFont(); }
    }

    // MAUI calls this every time a property changes. Only a new text matters here.
    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);

        if (propertyName == nameof(Text))
        {
            ApplyFont();
        }
    }

    private void ApplyFont()
    {
        var isArabic = IsArabic(Text);

        FontFamily = isArabic ? _arabicFont : _latinFont;
        FontSize = isArabic ? _textSize * 1.25 : _textSize;
        FlowDirection = isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        // In right-to-left text "End" is the left side, so an Arabic title stays next to its cover
        HorizontalTextAlignment = _isCentered ? TextAlignment.Center
            : isArabic ? TextAlignment.End : TextAlignment.Start;
    }

    // Looks at the first letter: U+0600 to U+06FF is the Arabic block of Unicode
    private static bool IsArabic(string? text)
    {
        var first = text?.FirstOrDefault(char.IsLetter) ?? '\0';
        return first is >= '\u0600' and <= '\u06FF';
    }
}
