using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialFesTrainerSetup : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialFesTrainerSetup;
        public override string Name => "SpecialFesTrainerSetup";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isDisp")]
		public bool IsDisp { get; set; }

        public SpecialFesTrainerSetup(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsDisp = bdspCommand.Macro.GetValue("isDisp")?.ParseBool() ?? true;
        }
    }
}
