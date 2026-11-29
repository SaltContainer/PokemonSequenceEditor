using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialSetTimeZone : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialSetTimeZone;
        public override string Name => "SpecialSetTimeZone";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("timeZone")]
		public SEQ_DEF_TIME_ZONE TimeZone { get; set; }

        public SpecialSetTimeZone(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TimeZone = (SEQ_DEF_TIME_ZONE?)values.GetValueOrDefault("timeZone")?.ParseInt() ?? 0;
        }
    }
}
