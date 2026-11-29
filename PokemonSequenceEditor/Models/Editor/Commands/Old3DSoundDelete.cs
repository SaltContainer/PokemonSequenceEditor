using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundDelete : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundDelete;
        public override string Name => "Old3DSoundDelete";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public Old3DSoundDelete(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
