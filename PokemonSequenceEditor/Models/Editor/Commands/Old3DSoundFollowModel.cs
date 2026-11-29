using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("followType")]
		public SEQ_DEF_FOLLOW FollowType { get; set; }
		[CommandValueName("grpNo")]
		public int GrpNo { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("isPos")]
		public bool IsPos { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("isScl")]
		public bool IsScl { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("rot")]
		public Vector3 Rot { get; set; }

        public Old3DSoundFollowModel(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            FollowType = (SEQ_DEF_FOLLOW?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            GrpNo = values.GetValueOrDefault("grpNo")?.ParseInt() ?? -1;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            IsPos = values.GetValueOrDefault("isPos")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
            IsScl = values.GetValueOrDefault("isScl")?.ParseBool() ?? true;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = values.GetValueOrDefault("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
