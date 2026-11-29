using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestHideDanceUI : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestHideDanceUI;
        public override string Name => "ContestHideDanceUI";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public ContestHideDanceUI(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
