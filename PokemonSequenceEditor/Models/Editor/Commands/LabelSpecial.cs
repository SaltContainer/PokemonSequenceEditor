using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelSpecial : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelSpecial;
        public override string Name => "LabelSpecial";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelSpecial(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
