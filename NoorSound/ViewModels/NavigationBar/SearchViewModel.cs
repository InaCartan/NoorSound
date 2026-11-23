using CommunityToolkit.Mvvm.ComponentModel;
using NoorSound.Models.Audio;
using NoorSound.Services.Interfaces;
using System.Collections.ObjectModel;
using System.Reactive.Linq;

namespace NoorSound.ViewModels.NavigationBar
{
    public partial class SearchViewModel : ObservableObject
    {
        public ObservableCollection<Audio> Audios {get; set;} = new ObservableCollection<Audio>();

        public SearchViewModel()
        {
            
        }

        
    }
}