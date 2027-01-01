using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Enums
{
    public enum SequenceFileType
    {
        [Description("BDSP JSON (With Array Fields)")]
        BDSP_WITH_ARRAY,
        [Description("BDSP JSON (Without Array Fields)")]
        BDSP_NO_ARRAY,
        [Description("SESD V2 (XY)")]
        SESD_XY,
        [Description("SESD V2 (ORAS)")]
        SESD_ORAS,
        [Description("SESD V3 (SuMo)")]
        SESD_SM,
        [Description("SESD V3 (USUM)")]
        SESD_USUM,
        [Description("SESD V3 (LGPE)")]
        SESD_LGPE,
        [Description("SESD V4 (SwSh)")]
        SESD_SWSH,
    }
}
