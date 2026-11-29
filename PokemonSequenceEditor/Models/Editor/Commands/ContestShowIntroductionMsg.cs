using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestShowIntroductionMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestShowIntroductionMsg;
        public override string Name => "ContestShowIntroductionMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("label")]
		public string Label { get; set; }
		[CommandValueName("index")]
		public int Index { get; set; }

        public ContestShowIntroductionMsg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Label = values.GetValueOrDefault("label")?.ParseString() ?? string.Empty;
            Index = values.GetValueOrDefault("index")?.ParseInt() ?? 0;
        }
    }
}
