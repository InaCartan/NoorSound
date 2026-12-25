// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

using System.Globalization;
using NoorSound.Models.Audio;
using NoorSound.Models.Playlist;

namespace NoorSound.Controls;

// Gives a playlist, or an audio without an image, one of the 4 star covers
// (Resources/Images/cover_star_1.svg to cover_star_4.svg).
// The choice comes from the Id, so the same item always keeps the same cover.
public class StarCoverConverter : IValueConverter
{
    private const int CoverCount = 4;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        long id = value switch
        {
            Audio audio => audio.Id,
            Playlist playlist => playlist.Id,
            long number => number,   // only the Id is known (PlaylistPage)
            _ => 0   // nothing loaded yet: the gold 8-point star
        };

        return $"cover_star_{Math.Abs(id % CoverCount) + 1}.png";
    }

    // Not needed: the cover is only shown, never sent back
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
