using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.SplitScreenEnable)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.SplitScreenEnable)]
    public class SplitScreenEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SplitScreenEnable;
        public override string Name => "SplitScreenEnable";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "PreloadMaskTexture";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("isEnable")]
        [DefaultValue(false)]
		public bool IsEnable { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("maskPatt")]
        [DefaultValue(0)]
		public SEQ_DEF_MASK_TEX_PATTERN MaskPatt { get; set; }

        public SplitScreenEnable(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
