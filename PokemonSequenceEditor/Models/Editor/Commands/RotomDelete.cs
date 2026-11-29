using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class RotomDelete : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.RotomDelete;
        public override string Name => "RotomDelete";
        public override string Color => "darkred";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public RotomDelete(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
