using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraMoveRelativeTrainer;
        public override string Name => "DprCameraMoveRelativeTrainer";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER TrgChara { get; set; }
		public SEQ_DEF_NODE_MODEL Node { get; set; }
		public Vector3 Pos { get; set; }
		public Vector3 Trg { get; set; }
		public float Fov { get; set; }
		public int Rate { get; set; }
		public bool IsFlip { get; set; }
		public bool IsRot { get; set; }
		public bool ForceUpdate { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool[] EnableElemPos { get; set; }
		public bool[] EnableElemTrg { get; set; }

        public DprCameraMoveRelativeTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgChara = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trgChara")?.ParseInt() ?? 0;
            Node = (SEQ_DEF_NODE_MODEL?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? (SEQ_DEF_NODE_MODEL)(-1);
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Fov = bdspCommand.Macro.GetValue("fov")?.ParseFloat() ?? 0.0f;
            Rate = bdspCommand.Macro.GetValue("rate")?.ParseInt() ?? 100;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElemPos = bdspCommand.Macro.GetValue("enableElemPos")?.ParseBoolArray() ?? [true, true, true];
            EnableElemTrg = bdspCommand.Macro.GetValue("enableElemTrg")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
