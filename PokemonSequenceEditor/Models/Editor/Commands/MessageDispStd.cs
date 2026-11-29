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

        public MessageDispStd(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MsgId = bdspCommand.Macro.GetValue("MsgId")?.ParseInt() ?? -1;
            Option = bdspCommand.Macro.GetValue("option")?.ParseInt() ?? -1;
            AutoHide = bdspCommand.Macro.GetValue("autoHide")?.ParseBool() ?? false;
        }
    }
}
