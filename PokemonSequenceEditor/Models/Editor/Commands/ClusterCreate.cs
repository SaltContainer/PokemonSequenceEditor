using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterCreate;
        public override string Name => "ClusterCreate";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

        [CommandValueName("file")]
		public string File { get; set; }
        [CommandValueName("fileAnm")]
		public string FileAnm { get; set; }
        [CommandValueName("useAnm")]
		public bool UseAnm { get; set; }
        [CommandValueName("drawType")]
		public SEQ_DEF_DRAWTYPE DrawType { get; set; }
        [CommandValueName("rotOrder")]
		public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }
        [CommandValueName("spawnMax")]
		public int SpawnMax { get; set; }
        [CommandValueName("spawnTime")]
		public int SpawnTime { get; set; }
        [CommandValueName("spawnInterval")]
		public int SpawnInterval { get; set; }
        [CommandValueName("spawnNum")]
		public int SpawnNum { get; set; }
        [CommandValueName("spawnRate")]
		public int SpawnRate { get; set; }
        [CommandValueName("spawnLife")]
		public int SpawnLife { get; set; }
        [CommandValueName("spawnType")]
		public CLUSTER_SPAWN SpawnType { get; set; }
        [CommandValueName("spawnAxis")]
		public CLUSTER_POS_AXIS SpawnAxis { get; set; }
        [CommandValueName("spawnSize")]
		public Vector3 SpawnSize { get; set; }
        [CommandValueName("spawnDegS")]
		public int SpawnDegS { get; set; }
        [CommandValueName("spawnDegE")]
		public int SpawnDegE { get; set; }
        [CommandValueName("spawnLen")]
		public int SpawnLen { get; set; }
        [CommandValueName("isMulti")]
		public bool IsMulti { get; set; }

        public ClusterCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            File = values.GetValueOrDefault("file")?.ParseString() ?? string.Empty;
            FileAnm = values.GetValueOrDefault("fileAnm")?.ParseString() ?? string.Empty;
            UseAnm = values.GetValueOrDefault("useAnm")?.ParseBool() ?? false;
            DrawType = (SEQ_DEF_DRAWTYPE?)values.GetValueOrDefault("drawType")?.ParseInt() ?? 0;
            RotOrder = (SEQ_DEF_ROTATE_ORDER?)values.GetValueOrDefault("rotOrder")?.ParseInt() ?? 0;
            SpawnMax = values.GetValueOrDefault("spawnMax")?.ParseInt() ?? 8;
            SpawnTime = values.GetValueOrDefault("spawnTime")?.ParseInt() ?? -1;
            SpawnInterval = values.GetValueOrDefault("spawnInterval")?.ParseInt() ?? 1;
            SpawnNum = values.GetValueOrDefault("spawnNum")?.ParseInt() ?? 1;
            SpawnRate = values.GetValueOrDefault("spawnRate")?.ParseInt() ?? 100;
            SpawnLife = values.GetValueOrDefault("spawnLife")?.ParseInt() ?? -1;
            SpawnType = (CLUSTER_SPAWN?)values.GetValueOrDefault("spawnType")?.ParseInt() ?? 0;
            SpawnAxis = (CLUSTER_POS_AXIS?)values.GetValueOrDefault("spawnAxis")?.ParseInt() ?? 0;
            SpawnSize = values.GetValueOrDefault("spawnSize")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            SpawnDegS = values.GetValueOrDefault("spawnDegS")?.ParseInt() ?? -1;
            SpawnDegE = values.GetValueOrDefault("spawnDegE")?.ParseInt() ?? 360;
            SpawnLen = values.GetValueOrDefault("spawnLen")?.ParseInt() ?? 0;
            IsMulti = values.GetValueOrDefault("isMulti")?.ParseBool() ?? false;
        }
    }
}
