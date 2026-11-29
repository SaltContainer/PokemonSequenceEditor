using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestLaunchUserWaza : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestLaunchUserWaza;
        public override string Name => "ContestLaunchUserWaza";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public ContestLaunchUserWaza(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
