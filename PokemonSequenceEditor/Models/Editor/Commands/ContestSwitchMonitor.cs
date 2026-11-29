using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestSwitchMonitor : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestSwitchMonitor;
        public override string Name => "ContestSwitchMonitor";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";


        public ContestSwitchMonitor(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
