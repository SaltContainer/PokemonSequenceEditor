using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.EffLightGhostSet)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.EffLightGhostSet)]
    public class EffLightGhostSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLightGhostSet;
        public override string Name => "EffLightGhostSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("lumFactor")]
        [DefaultValue(0)]
		public SEQ_DEF_LG_LUM LumFactor { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("lightGhostShape")]
        [DefaultValue(0)]
		public SEQ_DEF_LG_SHAPE LightGhostShape { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("srcPos")]
        [DefaultValue(new float[] {0.0f, 0.0f, 0.0f})]
		public Vector3 SrcPos { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("lgColor")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 LgColor { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("intensity")]
        [DefaultValue(1.0f)]
		public float Intensity { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("sizeScale")]
        [DefaultValue(1.0f)]
		public float SizeScale { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("distScale")]
        [DefaultValue(1.0f)]
		public float DistScale { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("vignette")]
        [DefaultValue(1.0f)]
		public float Vignette { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("distortion")]
        [DefaultValue(0.0f)]
		public float Distortion { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("move")]
        [DefaultValue(0)]
		public SEQ_DEF_MOVETYPE Move { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("subCamera")]
        [DefaultValue(false)]
		public bool SubCamera { get; set; }

        public EffLightGhostSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
