using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("index")]
		public int Index { get; set; }
		[CommandValueName("duration")]
		public float Duration { get; set; }
		[CommandValueName("startTime")]
		public float StartTime { get; set; }
		[CommandValueName("isLoop")]
		public bool IsLoop { get; set; }

        public ContestDprModelAnimationPlayIndex(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Index = values.GetValueOrDefault("index")?.ParseInt() ?? 0;
            Duration = values.GetValueOrDefault("duration")?.ParseFloat() ?? 0.0f;
            StartTime = values.GetValueOrDefault("startTime")?.ParseFloat() ?? 0.0f;
            IsLoop = values.GetValueOrDefault("isLoop")?.ParseBool() ?? false;
        }
    }
}
