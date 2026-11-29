using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DDelete : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DDelete;
        public override string Name => "Sound3DDelete";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public Sound3DDelete(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
