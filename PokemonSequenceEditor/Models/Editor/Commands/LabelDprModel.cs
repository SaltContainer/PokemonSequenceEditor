using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDprModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprModel;
        public override string Name => "LabelDprModel";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
