using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraAnimationChangeSpeed : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraAnimationChangeSpeed;
        public override string Name => "CameraAnimationChangeSpeed";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("speed")]
		public float Speed { get; set; }

        public CameraAnimationChangeSpeed(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Speed = bdspCommand.Macro.GetValue("speed")?.ParseFloat() ?? 0.0f;
        }
    }
}
