using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class MessageDispStd : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageDispStd;
        public override string Name => "MessageDispStd";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("msgId")]
		public int MsgId { get; set; }
		[CommandValueName("option")]
		public int Option { get; set; }
		[CommandValueName("autoHide")]
		public bool AutoHide { get; set; }

        public MessageDispStd(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MsgId = values.GetValueOrDefault("MsgId")?.ParseInt() ?? -1;
            Option = values.GetValueOrDefault("option")?.ParseInt() ?? -1;
            AutoHide = values.GetValueOrDefault("autoHide")?.ParseBool() ?? false;
        }
    }
}
