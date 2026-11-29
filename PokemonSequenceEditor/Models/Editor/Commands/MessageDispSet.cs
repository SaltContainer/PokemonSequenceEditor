using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class MessageDispSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageDispSet;
        public override string Name => "MessageDispSet";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("msgId")]
		public int MsgId { get; set; }
		[CommandValueName("option")]
		public int Option { get; set; }

        public MessageDispSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MsgId = bdspCommand.Macro.GetValue("MsgId")?.ParseInt() ?? -1;
            Option = bdspCommand.Macro.GetValue("option")?.ParseInt() ?? -1;
        }
    }
}
