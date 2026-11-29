using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelUniQualitySettings : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelUniQualitySettings;
        public override string Name => "LabelUniQualitySettings";
        public override string Color => "violet";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelUniQualitySettings(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
