using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class MessageHide : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.MessageHide;
        public override string Name => "MessageHide";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public MessageHide(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
