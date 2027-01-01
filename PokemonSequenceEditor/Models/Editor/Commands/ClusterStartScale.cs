using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.ClusterStartScale)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.ClusterStartScale)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.ClusterStartScale)]
    public class ClusterStartScale : EditorSequenceFileCommand
    {
        public override BDSPCommandNo CommandNo => BDSPCommandNo.ClusterStartScale;
        public override string Name => "ClusterStartScale";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("min")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Min { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("max")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Max { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("sync")]
        [DefaultValue(true)]
		public bool Sync { get; set; }

        public ClusterStartScale(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
