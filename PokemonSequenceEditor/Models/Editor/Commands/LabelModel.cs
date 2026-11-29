using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelModel;
        public override string Name => "LabelModel";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
