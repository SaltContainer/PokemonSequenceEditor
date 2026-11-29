using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("duration")]
		public float Duration { get; set; }
		[CommandValueName("ballThrowType")]
		public SEQ_DEF_TRAINER_MOTION_THROW_BALL BallThrowType { get; set; }

        public DprTrainerChangeMotionThrowBall(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Duration = values.GetValueOrDefault("duration")?.ParseFloat() ?? 0.0f;
            BallThrowType = (SEQ_DEF_TRAINER_MOTION_THROW_BALL?)values.GetValueOrDefault("ballThrowType")?.ParseInt() ?? (SEQ_DEF_TRAINER_MOTION_THROW_BALL)(-1);
        }
    }
}
