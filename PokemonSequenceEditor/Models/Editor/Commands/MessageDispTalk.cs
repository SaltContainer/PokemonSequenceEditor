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

        public MessageDispTalk(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MsgId = bdspCommand.Macro.GetValue("MsgId")?.ParseString() ?? string.Empty;
            IsKeyWait = bdspCommand.Macro.GetValue("isKeyWait")?.ParseBool() ?? false;
            WindowType = (SEQ_DEF_WINDOW_TYPE?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
        }
    }
}
