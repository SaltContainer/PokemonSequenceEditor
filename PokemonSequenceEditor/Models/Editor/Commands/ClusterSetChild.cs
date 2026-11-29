using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSetChild : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSetChild;
        public override string Name => "ClusterSetChild";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("parent")]
		public int Parent { get; set; }
		[CommandValueName("clusterType")]
		public CLUSTER_CHILD ClusterType { get; set; }
		[CommandValueName("follow")]
		public bool Follow { get; set; }

        public ClusterSetChild(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Parent = values.GetValueOrDefault("parent")?.ParseInt() ?? -1;
            ClusterType = (CLUSTER_CHILD?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            Follow = values.GetValueOrDefault("follow")?.ParseBool() ?? false;
        }
    }
}
