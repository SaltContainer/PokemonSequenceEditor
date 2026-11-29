using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestModel;
        public override string Name => "LabelContestModel";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
