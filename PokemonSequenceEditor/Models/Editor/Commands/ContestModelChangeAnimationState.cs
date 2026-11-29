using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestModelChangeAnimationState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestModelChangeAnimationState;
        public override string Name => "ContestModelChangeAnimationState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("state")]
		public string State { get; set; }

        public ContestModelChangeAnimationState(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            State = values.GetValueOrDefault("state")?.ParseString() ?? string.Empty;
        }
    }
}
