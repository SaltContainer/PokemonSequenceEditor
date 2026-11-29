using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraRotatePos : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraRotatePos;
        public override string Name => "CameraRotatePos";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("angle")]
		public int Angle { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("flipTrg")]
		public SEQ_DEF_POS FlipTrg { get; set; }
		[CommandValueName("moveOpt")]
		public SEQ_DEF_MOVETYPE MoveOpt { get; set; }
		[CommandValueName("targetDist")]
		public float TargetDist { get; set; }

        public CameraRotatePos(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Angle = bdspCommand.Macro.GetValue("angle")?.ParseInt() ?? -1;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            MoveOpt = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("moveOpt")?.ParseInt() ?? 0;
            TargetDist = bdspCommand.Macro.GetValue("targetDist")?.ParseFloat() ?? 0.0f;
        }
    }
}
