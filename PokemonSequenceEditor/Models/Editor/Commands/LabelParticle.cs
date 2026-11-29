using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelParticle : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelParticle;
        public override string Name => "LabelParticle";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelParticle(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
