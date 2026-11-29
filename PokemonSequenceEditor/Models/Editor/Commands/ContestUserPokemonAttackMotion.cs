using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestUserPokemonAttackMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestUserPokemonAttackMotion;
        public override string Name => "ContestUserPokemonAttackMotion";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "CheckAttackMotionTimming";

		[CommandValueName("motion")]
		public SEQ_DEF_ATK_MOT Motion { get; set; }

        public ContestUserPokemonAttackMotion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Motion = (SEQ_DEF_ATK_MOT?)bdspCommand.Macro.GetValue("motion")?.ParseInt() ?? 0;
        }
    }
}
