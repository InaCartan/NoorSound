using NoorSound.Models.AudioPlayer;

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-maccatalyst)', Before:
using Postgrest.Attributes;
=======
using NoorSound.Models.Playlist;
using NoorSound.Models.Playlist.Playlist;
using Postgrest.Attributes;
>>>>>>> After

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-windows10.0.19041.0)', Before:
using Postgrest.Attributes;
=======
using NoorSound.Models.Playlist;
using NoorSound.Models.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist.Playlist;
using Postgrest.Attributes;
>>>>>>> After

<<<<<<< TODO: Unmerged change from project 'NoorSound (net10.0-android)', Before:
using Postgrest.Attributes;
=======
using NoorSound.Models.Playlist;
using Postgrest.Attributes;
>>>>>>> After
using NoorSound.Models.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist.Playlist;
using NoorSound.Models.Playlist.Playlist.Playlist.Playlist;
using Postgrest.Attributes;
using Postgrest.Models;

namespace NoorSound.Models.Playlist
{
    [Table("playlist_audio")]
    public class PlaylistAudioInsert : BaseModel
    {
        // ** Foreign keys & ID's**

        [Column("playlist_id")]
        public long PlaylistId { get; set; } 

        [Reference(typeof(Playlist), includeInQuery: true)] // Foreign key to Playlist
        public Playlist? Playlist { get; set; }


        [Column("audio_id")]
        public long AudioId { get; set; } // ID

        [Reference(typeof(Audio), includeInQuery: true)] // Foreign key to Audio
        public Audio? Audio { get; set; }

    }
}   
