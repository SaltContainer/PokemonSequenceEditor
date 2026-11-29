using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispEffectDispBackGroundAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispEffectDispBackGroundAll;
        public override string Name => "DispEffectDispBackGroundAll";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isDisp")]
		public bool IsDisp { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_BACKGROUND_TRG Trg { get; set; }

        public DispEffectDispBackGroundAll(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsDisp = values.GetValueOrDefault("isDisp")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_BACKGROUND_TRG?)values.GetValueOrDefault("isDisp")?.ParseInt() ?? (SEQ_DEF_BACKGROUND_TRG)(-1);
        }
    }
}
