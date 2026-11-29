using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleFollowTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleFollowTrainer;
        public override string Name => "DprParticleFollowTrainer";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("nodeIndex")]
		public int NodeIndex { get; set; }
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
		[CommandValueName("isAnimScl")]
		public bool IsAnimScl { get; set; }
		[CommandValueName("isLocalScl")]
		public bool IsLocalScl { get; set; }

        public DprParticleFollowTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            NodeIndex = values.GetValueOrDefault("nodeIndex")?.ParseInt() ?? 0;
            IsPos = values.GetValueOrDefault("isPos")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
            IsScl = values.GetValueOrDefault("isScl")?.ParseBool() ?? true;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rot = values.GetValueOrDefault("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsAnimScl = values.GetValueOrDefault("isAnimScl")?.ParseBool() ?? false;
            IsLocalScl = values.GetValueOrDefault("isLocalScl")?.ParseBool() ?? false;
        }
    }
}
