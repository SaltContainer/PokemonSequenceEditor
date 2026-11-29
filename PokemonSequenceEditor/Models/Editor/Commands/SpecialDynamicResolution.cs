using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialDynamicResolution : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDynamicResolution;
        public override string Name => "SpecialDynamicResolution";
        public override string Color => "purple";
        public override string Type => string.Empty;
        public override string PreFunc => string.Empty;

        [CommandValueName("enable")]
		public bool Enable { get; set; }

        public SpecialDynamicResolution(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
        }
    }
}
