using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispEffectDispBackGroundTrg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispEffectDispBackGroundTrg;
        public override string Name => "DispEffectDispBackGroundTrg";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isDisp")]
		public bool IsDisp { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_BACKGROUND_TRG Trg { get; set; }
		[CommandValueName("index")]
		public int Index { get; set; }

        public DispEffectDispBackGroundTrg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsDisp = values.GetValueOrDefault("isDisp")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_BACKGROUND_TRG?)values.GetValueOrDefault("trg")?.ParseInt() ?? (SEQ_DEF_BACKGROUND_TRG)(-1);
            Index = values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
        }
    }
}
