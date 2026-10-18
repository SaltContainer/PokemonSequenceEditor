using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationPosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationPosition;
        public override string Name => "SubCameraAnimationPosition";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadCameraAnimation";

		public string CamFileValue { get; set; }
		public string AnmFile { get; set; }
		public Vector3 Pos { get; set; }
		public bool IsFlip { get; set; }

        public SubCameraAnimationPosition(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            CamFileValue = bdspCommand.Macro.GetValue("camFile")?.ParseString() ?? string.Empty;
            AnmFile = bdspCommand.Macro.GetValue("anmFile")?.ParseString() ?? string.Empty;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? false;
        }
    }
}
