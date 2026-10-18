using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprModelAnimationPlayIndex : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprModelAnimationPlayIndex;
        public override string Name => "DprModelAnimationPlayIndex";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		public int Index { get; set; }
		public float Duration { get; set; }
		public float StartTime { get; set; }
		public bool IsLoop { get; set; }

        public DprModelAnimationPlayIndex(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Index = bdspCommand.Macro.GetValue("index")?.ParseInt() ?? 0;
            Duration = bdspCommand.Macro.GetValue("duration")?.ParseFloat() ?? 0.0f;
            StartTime = bdspCommand.Macro.GetValue("startTime")?.ParseFloat() ?? 0.0f;
            IsLoop = bdspCommand.Macro.GetValue("isLoop")?.ParseBool() ?? false;
        }
    }
}
