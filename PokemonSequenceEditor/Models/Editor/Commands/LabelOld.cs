using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelOld : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelOld;
        public override string Name => "LabelOld";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelOld(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
