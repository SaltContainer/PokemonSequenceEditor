using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDisp : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDisp;
        public override string Name => "LabelDisp";
        public override string Color => "lightblue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDisp(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
