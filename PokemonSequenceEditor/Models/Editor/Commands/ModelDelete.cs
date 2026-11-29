using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelDelete : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelDelete;
        public override string Name => "ModelDelete";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";


        public ModelDelete(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
