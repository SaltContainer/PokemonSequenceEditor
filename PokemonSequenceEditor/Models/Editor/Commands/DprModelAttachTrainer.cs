using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprModelAttachTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprModelAttachTrainer;
        public override string Name => "DprModelAttachTrainer";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE_MODEL Node { get; set; }
		[CommandValueName("ignoreDominantHand")]
		public bool IgnoreDominantHand { get; set; }
		[CommandValueName("enableDominantHoldBallHand")]
		public bool EnableDominantHoldBallHand { get; set; }
		[CommandValueName("changeLight")]
		public bool ChangeLight { get; set; }
		[CommandValueName("isAnimScl")]
		public bool IsAnimScl { get; set; }
		[CommandValueName("isLocalScl")]
		public bool IsLocalScl { get; set; }

        public DprModelAttachTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Node = (SEQ_DEF_NODE_MODEL?)values.GetValueOrDefault("node")?.ParseInt() ?? (SEQ_DEF_NODE_MODEL)(-1);
            IgnoreDominantHand = values.GetValueOrDefault("ignoreDominantHand")?.ParseBool() ?? false;
            EnableDominantHoldBallHand = values.GetValueOrDefault("enableDominantHoldBallHand")?.ParseBool() ?? false;
            ChangeLight = values.GetValueOrDefault("changeLight")?.ParseBool() ?? false;
            IsAnimScl = values.GetValueOrDefault("isAnimScl")?.ParseBool() ?? false;
            IsLocalScl = values.GetValueOrDefault("isLocalScl")?.ParseBool() ?? false;
        }
    }
}
