using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprDummyLabel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprDummyLabel;
        public override string Name => "DprDummyLabel";
        public override string Color => "white";
        public override string Type => "";
        public override string PreFunc => "";


        public DprDummyLabel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
