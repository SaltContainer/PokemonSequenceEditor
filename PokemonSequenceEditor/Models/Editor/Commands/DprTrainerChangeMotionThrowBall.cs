using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprTrainerChangeMotionThrowBall : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprTrainerChangeMotionThrowBall;
        public override string Name => "DprTrainerChangeMotionThrowBall";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		public float Duration { get; set; }
		public SEQ_DEF_TRAINER_MOTION_THROW_BALL BallThrowType { get; set; }

        public DprTrainerChangeMotionThrowBall(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Duration = bdspCommand.Macro.GetValue("duration")?.ParseFloat() ?? 0.0f;
            BallThrowType = (SEQ_DEF_TRAINER_MOTION_THROW_BALL?)bdspCommand.Macro.GetValue("ballThrowType")?.ParseInt() ?? (SEQ_DEF_TRAINER_MOTION_THROW_BALL)(-1);
        }
    }
}
