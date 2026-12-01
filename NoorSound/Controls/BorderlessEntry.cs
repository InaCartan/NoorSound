// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

using Microsoft.Maui.Handlers;

namespace NoorSound.Controls;

/// <summary>
/// An Entry with the platform's own border, underline and focus colours removed,
/// so it can sit inside a styled Border (e.g. the rounded fields on LoginPage).
/// </summary>
public class BorderlessEntry : Entry
{
    public static void Register()
    {
        EntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
        {
            if (view is not BorderlessEntry) return;

#if WINDOWS
            var box = handler.PlatformView;
            var none = new Microsoft.UI.Xaml.Thickness(0);

            // No border or teal focus underline
            box.BorderThickness = none;
            box.Resources["TextControlBorderThemeThicknessFocused"] = none;

            // Keep the background clear in every state so the rounded Border shows through
            foreach (var key in new[] { "TextControlBackground", "TextControlBackgroundPointerOver",
                                        "TextControlBackgroundFocused" })
                box.Resources[key] = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
#elif ANDROID
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif IOS || MACCATALYST
            handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#endif
        });
    }
}
