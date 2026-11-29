using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprMessageDispTrainerTalk : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprMessageDispTrainerTalk;
        public override string Name => "DprMessageDispTrainerTalk";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public DprMessageDispTrainerTalk(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
