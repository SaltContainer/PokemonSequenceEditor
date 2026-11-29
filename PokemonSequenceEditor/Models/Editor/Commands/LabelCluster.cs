using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelCluster : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelCluster;
        public override string Name => "LabelCluster";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelCluster(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
