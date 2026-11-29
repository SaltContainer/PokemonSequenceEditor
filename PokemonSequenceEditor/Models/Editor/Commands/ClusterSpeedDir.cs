using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSpeedDir : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSpeedDir;
        public override string Name => "ClusterSpeedDir";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("rot")]
		public Vector3 Rot { get; set; }
		[CommandValueName("rotRand")]
		public int RotRand { get; set; }
		[CommandValueName("spd")]
		public float Spd { get; set; }
		[CommandValueName("acc")]
		public float Acc { get; set; }

        public ClusterSpeedDir(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Rot = values.GetValueOrDefault("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            RotRand = values.GetValueOrDefault("rotRand")?.ParseInt() ?? -1;
            Spd = values.GetValueOrDefault("spd")?.ParseFloat() ?? 0.0f;
            Acc = values.GetValueOrDefault("acc")?.ParseFloat() ?? 1.0f;
        }
    }
}
