using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelDprCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelDprCamera;
        public override string Name => "LabelDprCamera";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelDprCamera(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
