using System.Text.Json.Serialization;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class SequenceFileValue : BaseSequenceFileValue
    {
        [JsonPropertyOrder(1)]
        public List<string> Values { get; set; }

        [JsonIgnore]
        public override List<string> ValueList { get => Values; set => Values = value; }
    }
}
