using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialAllReset : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialAllReset;
        public override string Name => "SpecialAllReset";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public SpecialAllReset(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
