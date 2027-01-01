using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.PokemonDisableSleepEye)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.PokemonDisableSleepEye)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.PokemonDisableSleepEye)]
    public class PokemonDisableSleepEye : EditorSequenceFileCommand
    {
        public override BDSPCommandNo CommandNo => BDSPCommandNo.PokemonDisableSleepEye;
        public override string Name => "PokemonDisableSleepEye";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("trg")]
        [DefaultValue(SEQ_DEF_POS.SEQ_DEF_POS_DEF)]
		public SEQ_DEF_POS Trg { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("disable")]
        [DefaultValue(true)]
		public bool Disable { get; set; }

        public PokemonDisableSleepEye(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
