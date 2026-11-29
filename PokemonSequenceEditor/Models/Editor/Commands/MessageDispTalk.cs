using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class MessageDispTalk : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageDispTalk;
        public override string Name => "MessageDispTalk";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("msgId")]
		public string MsgId { get; set; }
		[CommandValueName("isKeyWait")]
		public bool IsKeyWait { get; set; }
		[CommandValueName("windowType")]
		public SEQ_DEF_WINDOW_TYPE WindowType { get; set; }

        public MessageDispTalk(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MsgId = values.GetValueOrDefault("MsgId")?.ParseString() ?? string.Empty;
            IsKeyWait = values.GetValueOrDefault("isKeyWait")?.ParseBool() ?? false;
            WindowType = (SEQ_DEF_WINDOW_TYPE?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
        }
    }
}
