// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

using System.Globalization;
using NoorSound.Models.Audio;

namespace NoorSound.Controls;

// Compares two audios by Id: the one in the list and the one in the player.
// True means "this is the audio in the player", so the list can mark it in gold.
public class IsSameAudioConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        return values is [Audio inList, Audio inPlayer] && inList.Id == inPlayer.Id;
    }

    // Not needed: the result is only shown, never sent back
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
