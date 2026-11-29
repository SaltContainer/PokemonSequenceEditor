using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelTrainer;
        public override string Name => "LabelTrainer";
        public override string Color => "lightyellow";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
