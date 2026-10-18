using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraMoveRelativeModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraMoveRelativeModel;
        public override string Name => "DprCameraMoveRelativeModel";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		public int GrpNo { get; set; }
		public int NodeIndex { get; set; }
		public Vector3 Pos { get; set; }
		public Vector3 Trg { get; set; }
		public float Fov { get; set; }
		public int Rate { get; set; }
		public SEQ_DEF_POS DirPoke { get; set; }
		public bool IsFlip { get; set; }
		public bool IsRot { get; set; }
		public bool ForceUpdate { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool[] EnableElemPos { get; set; }
		public bool[] EnableElemTrg { get; set; }

        public DprCameraMoveRelativeModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            GrpNo = bdspCommand.Macro.GetValue("grpNo")?.ParseInt() ?? -1;
            NodeIndex = bdspCommand.Macro.GetValue("nodeIndex")?.ParseInt() ?? 0;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Fov = bdspCommand.Macro.GetValue("fov")?.ParseFloat() ?? 0.0f;
            Rate = bdspCommand.Macro.GetValue("rate")?.ParseInt() ?? 100;
            DirPoke = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("dirPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElemPos = bdspCommand.Macro.GetValue("enableElemPos")?.ParseBoolArray() ?? [true, true, true];
            EnableElemTrg = bdspCommand.Macro.GetValue("enableElemTrg")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
