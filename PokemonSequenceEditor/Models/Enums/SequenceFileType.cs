using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Enums
{
    public enum SequenceFileType
    {
        [Description("BDSP JSON (With Array Fields)")]
        BDSP_WITH_ARRAY,
        [Description("BDSP JSON (Without Array Fields)")]
        BDSP_NO_ARRAY,
    }
}
