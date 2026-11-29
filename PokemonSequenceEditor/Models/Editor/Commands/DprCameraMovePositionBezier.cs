using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraMovePositionBezier : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraMovePositionBezier;
        public override string Name => "DprCameraMovePositionBezier";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("p0")]
		public Vector3 P0 { get; set; }
		[CommandValueName("p1")]
		public Vector3 P1 { get; set; }
		[CommandValueName("p2")]
		public Vector3 P2 { get; set; }
		[CommandValueName("p3")]
		public Vector3 P3 { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("enableElem")]
		public bool[] EnableElem { get; set; }

        public DprCameraMovePositionBezier(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            P0 = bdspCommand.Macro.GetValue("p0")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            P1 = bdspCommand.Macro.GetValue("p1")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            P2 = bdspCommand.Macro.GetValue("p2")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            P3 = bdspCommand.Macro.GetValue("p3")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
