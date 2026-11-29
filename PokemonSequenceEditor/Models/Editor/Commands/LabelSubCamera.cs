using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelSubCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelSubCamera;
        public override string Name => "LabelSubCamera";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelSubCamera(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
