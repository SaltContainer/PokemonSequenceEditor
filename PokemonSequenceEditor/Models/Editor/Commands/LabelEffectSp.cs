using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelEffectSp : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelEffectSp;
        public override string Name => "LabelEffectSp";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelEffectSp(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
