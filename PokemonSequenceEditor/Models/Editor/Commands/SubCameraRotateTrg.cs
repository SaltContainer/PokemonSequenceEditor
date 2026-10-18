using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraRotateTrg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraRotateTrg;
        public override string Name => "SubCameraRotateTrg";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		public int Angle { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool IsFlip { get; set; }
		public SEQ_DEF_POS FlipTrg { get; set; }
		public SEQ_DEF_MOVETYPE MoveOpt { get; set; }

        public SubCameraRotateTrg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Angle = bdspCommand.Macro.GetValue("angle")?.ParseInt() ?? -1;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
