using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestDprModelAnimationPlayIndex : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestDprModelAnimationPlayIndex;
        public override string Name => "ContestDprModelAnimationPlayIndex";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		public int Index { get; set; }
		public float Duration { get; set; }
		public float StartTime { get; set; }
		public bool IsLoop { get; set; }

        public ContestDprModelAnimationPlayIndex(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Index = bdspCommand.Macro.GetValue("index")?.ParseInt() ?? 0;
            Duration = bdspCommand.Macro.GetValue("duration")?.ParseFloat() ?? 0.0f;
            StartTime = bdspCommand.Macro.GetValue("startTime")?.ParseFloat() ?? 0.0f;
            IsLoop = bdspCommand.Macro.GetValue("isLoop")?.ParseBool() ?? false;
        }
    }
}
