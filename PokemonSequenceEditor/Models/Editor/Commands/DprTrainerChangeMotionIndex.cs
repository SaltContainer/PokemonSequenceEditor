using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprTrainerChangeMotionIndex : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprTrainerChangeMotionIndex;
        public override string Name => "DprTrainerChangeMotionIndex";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("index")]
		public SEQ_DEF_TRAINER_MOTION Index { get; set; }
		[CommandValueName("duration")]
		public float Duration { get; set; }
		[CommandValueName("startTime")]
		public float StartTime { get; set; }
		[CommandValueName("isLoop")]
		public bool IsLoop { get; set; }

        public DprTrainerChangeMotionIndex(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Index = (SEQ_DEF_TRAINER_MOTION?)values.GetValueOrDefault("index")?.ParseInt() ?? (SEQ_DEF_TRAINER_MOTION)(-1);
            Duration = values.GetValueOrDefault("duration")?.ParseFloat() ?? 0.0f;
            StartTime = values.GetValueOrDefault("startTime")?.ParseFloat() ?? 0.0f;
            IsLoop = values.GetValueOrDefault("isLoop")?.ParseBool() ?? false;
        }
    }
}
