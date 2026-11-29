using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelSound : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelSound;
        public override string Name => "LabelSound";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelSound(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
