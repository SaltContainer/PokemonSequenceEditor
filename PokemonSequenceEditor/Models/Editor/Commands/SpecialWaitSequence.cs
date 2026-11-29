using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialWaitSequence : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialWaitSequence;
        public override string Name => "SpecialWaitSequence";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("waitType")]
		public SEQ_DEF_WAIT WaitType { get; set; }

        public SpecialWaitSequence(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            WaitType = (SEQ_DEF_WAIT?)values.GetValueOrDefault("waitType")?.ParseInt() ?? 0;
        }
    }
}
