using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestCameraMoveRelativeStage : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestCameraMoveRelativeStage;
        public override string Name => "ContestCameraMoveRelativeStage";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("trg")]
		public Vector3 Trg { get; set; }
		[CommandValueName("fov")]
		public float Fov { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("enableElemPos")]
		public bool[] EnableElemPos { get; set; }
		[CommandValueName("enableElemTrg")]
		public bool[] EnableElemTrg { get; set; }

        public ContestCameraMoveRelativeStage(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Fov = bdspCommand.Macro.GetValue("fov")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            EnableElemPos = bdspCommand.Macro.GetValue("enableElemPos")?.ParseBoolArray() ?? [true, true, true];
            EnableElemTrg = bdspCommand.Macro.GetValue("enableElemTrg")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
