using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDprTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprTrainer;
        public override string Name => "LabelDprTrainer";
        public override string Color => "lightyellow";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
