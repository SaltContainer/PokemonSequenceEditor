using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelSound3D : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelSound3D;
        public override string Name => "LabelSound3D";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelSound3D(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
