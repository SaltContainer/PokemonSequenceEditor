using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraRotate;
        public override string Name => "DprCameraRotate";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 Rot { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool Relative { get; set; }
		public bool[] EnableElemRot { get; set; }

        public DprCameraRotate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            EnableElemRot = bdspCommand.Macro.GetValue("enableElemRot")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
