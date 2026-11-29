using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestSound : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestSound;
        public override string Name => "LabelContestSound";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestSound(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
