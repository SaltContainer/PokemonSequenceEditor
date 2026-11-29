using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationEnd : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationEnd;
        public override string Name => "SubCameraAnimationEnd";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isHoldPos")]
		public bool IsHoldPos { get; set; }

        public SubCameraAnimationEnd(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsHoldPos = bdspCommand.Macro.GetValue("isHoldPos")?.ParseBool() ?? true;
        }
    }
}
