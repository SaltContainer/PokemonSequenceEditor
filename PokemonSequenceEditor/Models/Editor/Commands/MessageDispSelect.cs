using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class MessageDispSelect : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageDispSelect;
        public override string Name => "MessageDispSelect";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("msgId1")]
		public string MsgId1 { get; set; }
		[CommandValueName("msgId2")]
		public string MsgId2 { get; set; }
		[CommandValueName("msgId3")]
		public string MsgId3 { get; set; }

        public MessageDispSelect(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MsgId1 = values.GetValueOrDefault("MsgId1")?.ParseString() ?? string.Empty;
            MsgId2 = values.GetValueOrDefault("MsgId2")?.ParseString() ?? string.Empty;
            MsgId3 = values.GetValueOrDefault("MsgId3")?.ParseString() ?? string.Empty;
        }
    }
}
