using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestSpEffect : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestSpEffect;
        public override string Name => "LabelContestSpEffect";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestSpEffect(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
