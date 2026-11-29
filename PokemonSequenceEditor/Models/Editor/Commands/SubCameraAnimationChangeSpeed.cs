using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationChangeSpeed : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationChangeSpeed;
        public override string Name => "SubCameraAnimationChangeSpeed";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("speed")]
		public float Speed { get; set; }

        public SubCameraAnimationChangeSpeed(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Speed = bdspCommand.Macro.GetValue("speed")?.ParseFloat() ?? 0.0f;
        }
    }
}
