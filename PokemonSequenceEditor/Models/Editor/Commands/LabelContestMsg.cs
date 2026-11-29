using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelContestMsg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelContestMsg;
        public override string Name => "LabelContestMsg";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelContestMsg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
