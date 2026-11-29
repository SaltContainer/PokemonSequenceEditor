using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelOldSound : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelOldSound;
        public override string Name => "LabelOldSound";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelOldSound(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
