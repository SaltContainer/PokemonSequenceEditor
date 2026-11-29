using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestPoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestPoke;
        public override string Name => "LabelContestPoke";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestPoke(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
