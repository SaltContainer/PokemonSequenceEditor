using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffBackGroundTrgChangeAnimState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffBackGroundTrgChangeAnimState;
        public override string Name => "EffBackGroundTrgChangeAnimState";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("target")]
		public string Target { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }

        public EffBackGroundTrgChangeAnimState(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Target = values.GetValueOrDefault("target")?.ParseString() ?? string.Empty;
            State = values.GetValueOrDefault("state")?.ParseString() ?? string.Empty;
        }
    }
}
