using System.Text.Json.Serialization;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class SequenceFile
    {
        [JsonPropertyName("_groupData")]
        public List<SequenceFileGroup> Groups { get; set; } = new List<SequenceFileGroup>();
    }
}
