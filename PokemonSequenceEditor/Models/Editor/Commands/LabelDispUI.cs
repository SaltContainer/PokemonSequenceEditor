using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDispUI : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDispUI;
        public override string Name => "LabelDispUI";
        public override string Color => "lightblue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDispUI(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
