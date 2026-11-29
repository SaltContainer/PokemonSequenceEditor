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

        public DispEffectDispBackGroundAll(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsDisp = bdspCommand.Macro.GetValue("isDisp")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_BACKGROUND_TRG?)bdspCommand.Macro.GetValue("isDisp")?.ParseInt() ?? (SEQ_DEF_BACKGROUND_TRG)(-1);
        }
    }
}
