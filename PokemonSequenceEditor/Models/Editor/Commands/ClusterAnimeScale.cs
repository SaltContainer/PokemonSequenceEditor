using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.ClusterAnimeScale)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.ClusterAnimeScale)]
    public class ClusterAnimeScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterAnimeScale;
        public override string Name => "ClusterAnimeScale";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("frame1")]
        [DefaultValue(-1)]
		public int Frame1 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("scale1")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Scale1 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("frame2")]
        [DefaultValue(-1)]
		public int Frame2 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("scale2")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Scale2 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("frame3")]
        [DefaultValue(-1)]
		public int Frame3 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("scale3")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Scale3 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("frame4")]
        [DefaultValue(-1)]
		public int Frame4 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("scale4")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Scale4 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("frame5")]
        [DefaultValue(-1)]
		public int Frame5 { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("scale5")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 Scale5 { get; set; }

        public ClusterAnimeScale(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
