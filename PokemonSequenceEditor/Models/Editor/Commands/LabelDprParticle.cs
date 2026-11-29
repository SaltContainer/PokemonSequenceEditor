using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDprParticle : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprParticle;
        public override string Name => "LabelDprParticle";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprParticle(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
