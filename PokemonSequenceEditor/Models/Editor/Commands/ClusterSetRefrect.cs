using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSetRefrect : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSetRefrect;
        public override string Name => "ClusterSetRefrect";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public float Pos { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("refDir")]
		public CLUSTER_POS_PLANE RefDir { get; set; }
		[CommandValueName("refAct")]
		public CLUSTER_REFRECT RefAct { get; set; }
		[CommandValueName("brake")]
		public float Brake { get; set; }

        public ClusterSetRefrect(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Pos = values.GetValueOrDefault("pos")?.ParseFloat() ?? 0.0f;
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            RefDir = (CLUSTER_POS_PLANE?)values.GetValueOrDefault("refDir")?.ParseInt() ?? 0;
            RefAct = (CLUSTER_REFRECT?)values.GetValueOrDefault("refAct")?.ParseInt() ?? 0;
            Brake = values.GetValueOrDefault("brake")?.ParseFloat() ?? 1.0f;
        }
    }
}
