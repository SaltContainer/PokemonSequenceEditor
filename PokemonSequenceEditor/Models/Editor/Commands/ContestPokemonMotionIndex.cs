using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonMotionIndex : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonMotionIndex;
        public override string Name => "ContestPokemonMotionIndex";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public SEQ_DEF_POKE_MOTION Index { get; set; }
		public float Duration { get; set; }
		public float StartTime { get; set; }
		public bool IsLoop { get; set; }

        public ContestPokemonMotionIndex(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Index = (SEQ_DEF_POKE_MOTION?)bdspCommand.Macro.GetValue("index")?.ParseInt() ?? (SEQ_DEF_POKE_MOTION)(-1);
            Duration = bdspCommand.Macro.GetValue("duration")?.ParseFloat() ?? 0.0f;
            StartTime = bdspCommand.Macro.GetValue("startTime")?.ParseFloat() ?? 0.0f;
            IsLoop = bdspCommand.Macro.GetValue("isLoop")?.ParseBool() ?? false;
        }
    }
}
