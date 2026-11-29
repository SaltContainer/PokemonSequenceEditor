using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class MessageDispSFes : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageDispSFes;
        public override string Name => "MessageDispSFes";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("option")]
		public int Option { get; set; }

        public MessageDispSFes(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Option = bdspCommand.Macro.GetValue("option")?.ParseInt() ?? -1;
        }
    }
}
