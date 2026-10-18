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

		public int MsgId { get; set; }
		public int Option { get; set; }
		public bool AutoHide { get; set; }

        public MessageDispStd(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MsgId = bdspCommand.Macro.GetValue("MsgId")?.ParseInt() ?? -1;
            Option = bdspCommand.Macro.GetValue("option")?.ParseInt() ?? -1;
            AutoHide = bdspCommand.Macro.GetValue("autoHide")?.ParseBool() ?? false;
        }
    }
}
