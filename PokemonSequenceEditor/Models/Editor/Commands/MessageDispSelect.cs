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

        public MessageDispSelect(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MsgId1 = bdspCommand.Macro.GetValue("MsgId1")?.ParseString() ?? string.Empty;
            MsgId2 = bdspCommand.Macro.GetValue("MsgId2")?.ParseString() ?? string.Empty;
            MsgId3 = bdspCommand.Macro.GetValue("MsgId3")?.ParseString() ?? string.Empty;
        }
    }
}
