using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestCloseMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestCloseMsg;
        public override string Name => "ContestCloseMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public ContestCloseMsg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
