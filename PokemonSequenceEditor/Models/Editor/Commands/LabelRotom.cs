using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelRotom : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelRotom;
        public override string Name => "LabelRotom";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelRotom(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
