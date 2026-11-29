using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraTwist : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraTwist;
        public override string Name => "SubCameraTwist";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("twist")]
		public float Twist { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("flipTrg")]
		public SEQ_DEF_POS FlipTrg { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public SubCameraTwist(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Twist = bdspCommand.Macro.GetValue("twist")?.ParseFloat() ?? 0.0f;
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            FlipTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
