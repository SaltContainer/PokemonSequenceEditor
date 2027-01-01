using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)CommandNo.ClusterCreate)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)CommandNo.ClusterCreate)]
    public class ClusterCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterCreate;
        public override string Name => "ClusterCreate";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("file")]
        [DefaultValue("")]
		public string File { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("fileAnm")]
        [DefaultValue("")]
		public string FileAnm { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("useAnm")]
        [DefaultValue(false)]
		public bool UseAnm { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("drawType")]
        [DefaultValue(0)]
		public SEQ_DEF_DRAWTYPE DrawType { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("rotOrder")]
        [DefaultValue(0)]
		public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnMax")]
        [DefaultValue(8)]
		public int SpawnMax { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnTime")]
        [DefaultValue(-1)]
		public int SpawnTime { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnInterval")]
        [DefaultValue(1)]
		public int SpawnInterval { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnNum")]
        [DefaultValue(1)]
		public int SpawnNum { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnRate")]
        [DefaultValue(100)]
		public int SpawnRate { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnLife")]
        [DefaultValue(-1)]
		public int SpawnLife { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnType")]
        [DefaultValue(0)]
		public CLUSTER_SPAWN SpawnType { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnAxis")]
        [DefaultValue(0)]
		public CLUSTER_POS_AXIS SpawnAxis { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnSize")]
        [DefaultValue(new float[] {1.0f, 1.0f, 1.0f})]
		public Vector3 SpawnSize { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnDegS")]
        [DefaultValue(-1)]
		public int SpawnDegS { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnDegE")]
        [DefaultValue(360)]
		public int SpawnDegE { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("spawnLen")]
        [DefaultValue(0)]
		public int SpawnLen { get; set; }

        [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY])]
        [CommandValueName("isMulti")]
        [DefaultValue(false)]
		public bool IsMulti { get; set; }

        public ClusterCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
