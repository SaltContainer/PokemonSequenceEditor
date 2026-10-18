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

		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		public SEQ_DEF_TRAINER_MOTION Index { get; set; }
		public float Duration { get; set; }
		public float StartTime { get; set; }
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
