using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprDispTrainerReflection : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprDispTrainerReflection;
        public override string Name => "DprDispTrainerReflection";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isDisp")]
		public bool IsDisp { get; set; }

        public DprDispTrainerReflection(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsDisp = bdspCommand.Macro.GetValue("isDisp")?.ParseBool() ?? false;
        }
    }
}
