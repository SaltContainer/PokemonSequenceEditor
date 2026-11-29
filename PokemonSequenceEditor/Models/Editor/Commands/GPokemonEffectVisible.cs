using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GPokemonEffectVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GPokemonEffectVisible;
        public override string Name => "GPokemonEffectVisible";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("obj")]
		public SEQ_DEF_MOVETYPE Obj { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }
		[CommandValueName("fade")]
		public bool Fade { get; set; }

        public GPokemonEffectVisible(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Obj = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("obj")?.ParseInt() ?? 0;
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? false;
            Fade = bdspCommand.Macro.GetValue("fade")?.ParseBool() ?? false;
        }
    }
}
