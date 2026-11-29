using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelCamera;
        public override string Name => "LabelCamera";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelCamera(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
