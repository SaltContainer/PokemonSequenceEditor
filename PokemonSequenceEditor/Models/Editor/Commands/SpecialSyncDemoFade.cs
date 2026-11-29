using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialSyncDemoFade : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialSyncDemoFade;
        public override string Name => "SpecialSyncDemoFade";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";


        public SpecialSyncDemoFade(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
