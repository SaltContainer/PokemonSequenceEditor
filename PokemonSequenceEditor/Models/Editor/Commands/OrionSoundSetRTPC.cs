using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.OldSoundSetRTPC)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.OldSoundSetRTPC)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.OrionSoundSetRTPC)]
    public class OrionSoundSetRTPC : EditorSequenceFileCommand
    {
        public override string Name => "OrionSoundSetRTPC";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("rtpc")]
        [DefaultValue("")]
        [CommandParameterByteSize(128)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 0)]
        public string Rtpc { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("value")]
        [DefaultValue(0.0f)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 1)]
        public float Value { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("intr")]
        [DefaultValue(0)]
        [CommandParameterByteSize(4)]
        [CommandParameterOrder(SequenceFileType.SESD_SWSH, 2)]
        public int Intr { get; set; }

        public OrionSoundSetRTPC(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
