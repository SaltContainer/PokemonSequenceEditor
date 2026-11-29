using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SplitScreenEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SplitScreenEnable;
        public override string Name => "SplitScreenEnable";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "PreloadMaskTexture";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("maskPatt")]
		public SEQ_DEF_MASK_TEX_PATTERN MaskPatt { get; set; }

        public SplitScreenEnable(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? false;
            MaskPatt = (SEQ_DEF_MASK_TEX_PATTERN?)values.GetValueOrDefault("maskPatt")?.ParseInt() ?? 0;
        }
    }
}
