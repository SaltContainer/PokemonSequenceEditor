using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraRotationFreeze : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraRotationFreeze;
        public override string Name => "DprCameraRotationFreeze";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("isUpdateRot")]
		public bool IsUpdateRot { get; set; }
		[CommandValueName("rot")]
		public Vector3 Rot { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }

        public DprCameraRotationFreeze(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? false;
            IsUpdateRot = bdspCommand.Macro.GetValue("isUpdateRot")?.ParseBool() ?? false;
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
        }
    }
}
