using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TestLabel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TestLabel;
        public override string Name => "TestLabel";
        public override string Color => "Black";
        public override string Type => "";
        public override string PreFunc => "";


        public TestLabel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
