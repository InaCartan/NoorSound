using NoorSound.Models.Audio;
using Postgrest.Attributes;
using NoorSound.Models.Playlist;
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

        [Reference(typeof(Audio.Audio), includeInQuery: true)] // Foreign key to Audio
        public Audio.Audio? Audio { get; set; }

    }
}   
