using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialAutoPilotTrigger : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialAutoPilotTrigger;
        public override string Name => "SpecialAutoPilotTrigger";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("button")]
		public SEQ_DEF_INPUT Button { get; set; }

        public SpecialAutoPilotTrigger(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Button = (SEQ_DEF_INPUT?)values.GetValueOrDefault("button")?.ParseInt() ?? 0;
        }
    }
}
