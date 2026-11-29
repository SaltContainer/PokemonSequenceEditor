using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraAnimationScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraAnimationScale;
        public override string Name => "CameraAnimationScale";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadCameraAnimation";

        [CommandValueName("pos")]
		public Vector3 Pos { get; set; }

        public CameraAnimationScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
        }
    }
}
