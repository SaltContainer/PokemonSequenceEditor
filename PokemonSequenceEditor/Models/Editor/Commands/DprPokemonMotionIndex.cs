using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonMotionIndex : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonMotionIndex;
        public override string Name => "DprPokemonMotionIndex";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("index")]
		public SEQ_DEF_POKE_MOTION Index { get; set; }
		[CommandValueName("duration")]
		public float Duration { get; set; }
		[CommandValueName("startTime")]
		public float StartTime { get; set; }

        public DprPokemonMotionIndex(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Index = (SEQ_DEF_POKE_MOTION?)bdspCommand.Macro.GetValue("index")?.ParseInt() ?? (SEQ_DEF_POKE_MOTION)(-1);
            Duration = bdspCommand.Macro.GetValue("duration")?.ParseFloat() ?? 0.0f;
            StartTime = bdspCommand.Macro.GetValue("startTime")?.ParseFloat() ?? 0.0f;
        }
    }
}
