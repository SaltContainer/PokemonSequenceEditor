using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestShowOpeningMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestShowOpeningMsg;
        public override string Name => "ContestShowOpeningMsg";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public ContestShowOpeningMsg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
