using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterAccelGravity : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterAccelGravity;
        public override string Name => "ClusterAccelGravity";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("clusterType")]
		public CLUSTER_POS ClusterType { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("power")]
		public float Power { get; set; }

        public ClusterAccelGravity(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            ClusterType = (CLUSTER_POS?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            Power = values.GetValueOrDefault("power")?.ParseFloat() ?? 0.0f;
        }
    }
}
