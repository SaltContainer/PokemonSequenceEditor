using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonAttackMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonAttackMotion;
        public override string Name => "PokemonAttackMotion";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "CheckAttackMotionTimming";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("motion")]
		public SEQ_DEF_ATK_MOT Motion { get; set; }

        public PokemonAttackMotion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Motion = (SEQ_DEF_ATK_MOT?)bdspCommand.Macro.GetValue("motion")?.ParseInt() ?? 0;
        }
    }
}
