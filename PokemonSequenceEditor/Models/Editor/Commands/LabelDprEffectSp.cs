using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDprEffectSp : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprEffectSp;
        public override string Name => "LabelDprEffectSp";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprEffectSp(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
