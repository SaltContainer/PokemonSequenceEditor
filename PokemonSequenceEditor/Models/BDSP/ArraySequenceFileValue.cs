using System.Text.Json.Serialization;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class ArraySequenceFileValue : BaseSequenceFileValue
    {
        [JsonPropertyOrder(1)]
        public ArrayContainer<string> Values { get; set; }

        [JsonIgnore]
        public override List<string> ValueList { get => Values.Array; set => Values.Array = value; }
    }
}
