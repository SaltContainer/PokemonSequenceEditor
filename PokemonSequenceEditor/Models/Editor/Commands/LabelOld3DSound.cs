using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelOld3DSound : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelOld3DSound;
        public override string Name => "LabelOld3DSound";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelOld3DSound(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
