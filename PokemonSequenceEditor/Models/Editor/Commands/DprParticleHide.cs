using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleHide : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleHide;
        public override string Name => "DprParticleHide";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public DprParticleHide(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
