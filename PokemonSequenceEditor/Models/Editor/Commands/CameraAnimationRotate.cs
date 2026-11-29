using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraAnimationRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraAnimationRotate;
        public override string Name => "CameraAnimationRotate";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public float Pos { get; set; }

        public CameraAnimationRotate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseFloat() ?? 0.0f;
        }
    }
}
