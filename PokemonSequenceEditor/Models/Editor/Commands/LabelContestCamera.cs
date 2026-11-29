using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestCamera;
        public override string Name => "LabelContestCamera";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestCamera(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
