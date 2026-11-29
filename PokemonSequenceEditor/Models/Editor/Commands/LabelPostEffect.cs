using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelPostEffect : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelPostEffect;
        public override string Name => "LabelPostEffect";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelPostEffect(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
