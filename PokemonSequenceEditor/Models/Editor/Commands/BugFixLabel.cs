using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class BugFixLabel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.BugFixLabel;
        public override string Name => "BugFixLabel";
        public override string Color => "Black";
        public override string Type => "";
        public override string PreFunc => "";


        public BugFixLabel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
