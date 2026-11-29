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

        public DprTrainerChangeMotionIndex(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Index = (SEQ_DEF_TRAINER_MOTION?)bdspCommand.Macro.GetValue("index")?.ParseInt() ?? (SEQ_DEF_TRAINER_MOTION)(-1);
            Duration = bdspCommand.Macro.GetValue("duration")?.ParseFloat() ?? 0.0f;
            StartTime = bdspCommand.Macro.GetValue("startTime")?.ParseFloat() ?? 0.0f;
            IsLoop = bdspCommand.Macro.GetValue("isLoop")?.ParseBool() ?? false;
        }
    }
}
