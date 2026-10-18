using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleFollowModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleFollowModel;
        public override string Name => "ParticleFollowModel";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public int GrpNo { get; set; }
		public string Node { get; set; }
		public bool IsPos { get; set; }
		public bool IsRot { get; set; }
		public bool IsScl { get; set; }
		public Vector3 Pos { get; set; }
		public Vector3 Rot { get; set; }
		public bool IsAnimScl { get; set; }

        public ParticleFollowModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            GrpNo = bdspCommand.Macro.GetValue("grpNo")?.ParseInt() ?? -1;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            IsPos = bdspCommand.Macro.GetValue("isPos")?.ParseBool() ?? true;
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? true;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? true;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsAnimScl = bdspCommand.Macro.GetValue("isAnimScl")?.ParseBool() ?? false;
        }
    }
}
