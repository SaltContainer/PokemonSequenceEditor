using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundAttachTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundAttachTrainer;
        public override string Name => "Old3DSoundAttachTrainer";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("isAnimScl")]
		public bool IsAnimScl { get; set; }
		[CommandValueName("isLocalScl")]
		public bool IsLocalScl { get; set; }

        public Old3DSoundAttachTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            IsAnimScl = values.GetValueOrDefault("isAnimScl")?.ParseBool() ?? false;
            IsLocalScl = values.GetValueOrDefault("isLocalScl")?.ParseBool() ?? false;
        }
    }
}
