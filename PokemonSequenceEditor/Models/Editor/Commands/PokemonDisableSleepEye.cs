using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonDisableSleepEye : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonDisableSleepEye;
        public override string Name => "PokemonDisableSleepEye";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("disable")]
		public bool Disable { get; set; }

        public PokemonDisableSleepEye(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Disable = bdspCommand.Macro.GetValue("disable")?.ParseBool() ?? true;
        }
    }
}
