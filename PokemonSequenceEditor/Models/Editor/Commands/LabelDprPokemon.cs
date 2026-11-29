using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDprPokemon : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprPokemon;
        public override string Name => "LabelDprPokemon";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprPokemon(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
