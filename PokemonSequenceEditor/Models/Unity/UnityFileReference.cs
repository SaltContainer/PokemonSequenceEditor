using System.Text.Json.Serialization;

namespace PokemonSequenceEditor.Models.Unity
{
    public class UnityFileReference
    {
        [JsonPropertyName("m_FileID")]
        public long FileID { get; set; }

        [JsonPropertyName("m_PathID")]
        public long PathID { get; set; }
    }
}
