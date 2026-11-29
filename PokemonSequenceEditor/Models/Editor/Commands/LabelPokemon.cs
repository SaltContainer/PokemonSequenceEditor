using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelPokemon : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelPokemon;
        public override string Name => "LabelPokemon";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelPokemon(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
