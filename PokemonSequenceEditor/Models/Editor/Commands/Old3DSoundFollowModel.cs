using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundFollowModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundFollowModel;
        public override string Name => "Old3DSoundFollowModel";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_FOLLOW FollowType { get; set; }
		public int GrpNo { get; set; }
		public string Node { get; set; }
		public bool IsPos { get; set; }
		public bool IsRot { get; set; }
		public bool IsScl { get; set; }
		public Vector3 Pos { get; set; }
		public Vector3 Rot { get; set; }

        public Old3DSoundFollowModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            FollowType = (SEQ_DEF_FOLLOW?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            GrpNo = bdspCommand.Macro.GetValue("grpNo")?.ParseInt() ?? -1;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            IsPos = bdspCommand.Macro.GetValue("isPos")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? true;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
