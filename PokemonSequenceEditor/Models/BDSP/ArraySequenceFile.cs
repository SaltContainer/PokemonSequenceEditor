using PokemonSequenceEditor.Models.Unity;
using System.Text.Json.Serialization;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class ArraySequenceFile
    {
        [JsonPropertyName("m_GameObject")]
        public UnityFileReference GameObject { get; set; }

        [JsonPropertyName("m_Enabled")]
        public int Enabled { get; set; }

        [JsonPropertyName("m_Script")]
        public UnityFileReference Script { get; set; }

        [JsonPropertyName("m_Name")]
        public string Name { get; set; }

        [JsonPropertyName("_groupData")]
        public ArrayContainer<ArraySequenceFileGroup> Groups { get; set; }
    }
}
