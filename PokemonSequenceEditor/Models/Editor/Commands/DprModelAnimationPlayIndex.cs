using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("index")]
		public int Index { get; set; }
		[CommandValueName("duration")]
		public float Duration { get; set; }
		[CommandValueName("startTime")]
		public float StartTime { get; set; }
		[CommandValueName("isLoop")]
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
