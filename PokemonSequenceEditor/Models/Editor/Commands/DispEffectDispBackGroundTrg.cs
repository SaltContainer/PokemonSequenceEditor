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

        public DispEffectDispBackGroundTrg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsDisp = bdspCommand.Macro.GetValue("isDisp")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_BACKGROUND_TRG?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? (SEQ_DEF_BACKGROUND_TRG)(-1);
            Index = bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
        }
    }
}
