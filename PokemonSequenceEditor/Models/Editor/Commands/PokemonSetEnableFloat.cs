using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonSetEnableFloat : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonSetEnableFloat;
        public override string Name => "PokemonSetEnableFloat";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("enable")]
		public bool Enable { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public PokemonSetEnableFloat(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? false;
        }
    }
}
