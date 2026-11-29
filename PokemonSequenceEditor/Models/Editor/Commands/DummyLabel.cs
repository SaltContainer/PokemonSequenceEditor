using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DummyLabel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DummyLabel;
        public override string Name => "DummyLabel";
        public override string Color => "white";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public DummyLabel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
