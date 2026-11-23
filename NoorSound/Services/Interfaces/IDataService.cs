using NoorSound.Models.AudioPlayer;
using NoorSound.Models.Auth;

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-maccatalyst)', Before:
=======
using NoorSound.Models.Playlist;
using NoorSound.Models.Playlist.Playlist;
>>>>>>> After

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-windows10.0.19041.0)', Before:
=======
using NoorSound.Models.Playlist;
using NoorSound.Models.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist.Playlist;
>>>>>>> After

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-android)', Before:
=======
using NoorSound.Models.Playlist;
>>>>>>> After
using NoorSound.Models.Playlist;
using NoorSound.Models.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist.Playlist.Playlist;

namespace NoorSound.Services.Interfaces
{
    public interface IDataService
    {   
        // -- Audios --
        Task<long> AddAudio(AudioInsert audio);
        Task <IEnumerable<Audio>> GetAudios();
        Task UpdateAudio(Audio audio);
        Task DeleteAudio(long id);


        // -- Playlists --
        Task<long> AddPlaylist(PlaylistInsert playlist);
        Task <IEnumerable<Playlist>> GetPlaylists();
        Task DeletePlaylist(long id);
        Task<IEnumerable<Audio>> GetAudiosInPlaylist(long playlistId);


        // -- Playlists (junction table) --
        Task AddAudiosToPlaylist(IEnumerable<PlaylistAudioInsert> playlistAudio);
        Task<IEnumerable<PlaylistAudio>> GetPlaylistAudios();


        // -- Admin --
        Task<Admin?> GetAdmin(string id);
        Task<IEnumerable<Audio>> GetAudiosByAdmin(string adminid);
        


        // -- Storage --
        Task DeleteFileFromStorage(string bucket, string path);
        Task<(string Path, string PublicUrl)> UploadFile(Stream fileStream, string fileName, string bucket);

    }
}
