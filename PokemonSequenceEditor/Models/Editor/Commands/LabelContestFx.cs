using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestFx : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestFx;
        public override string Name => "LabelContestFx";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestFx(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
