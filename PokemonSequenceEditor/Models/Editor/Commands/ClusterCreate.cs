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

        public ClusterCreate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
            FileAnm = bdspCommand.Macro.GetValue("fileAnm")?.ParseString() ?? string.Empty;
            UseAnm = bdspCommand.Macro.GetValue("useAnm")?.ParseBool() ?? false;
            DrawType = (SEQ_DEF_DRAWTYPE?)bdspCommand.Macro.GetValue("drawType")?.ParseInt() ?? 0;
            RotOrder = (SEQ_DEF_ROTATE_ORDER?)bdspCommand.Macro.GetValue("rotOrder")?.ParseInt() ?? 0;
            SpawnMax = bdspCommand.Macro.GetValue("spawnMax")?.ParseInt() ?? 8;
            SpawnTime = bdspCommand.Macro.GetValue("spawnTime")?.ParseInt() ?? -1;
            SpawnInterval = bdspCommand.Macro.GetValue("spawnInterval")?.ParseInt() ?? 1;
            SpawnNum = bdspCommand.Macro.GetValue("spawnNum")?.ParseInt() ?? 1;
            SpawnRate = bdspCommand.Macro.GetValue("spawnRate")?.ParseInt() ?? 100;
            SpawnLife = bdspCommand.Macro.GetValue("spawnLife")?.ParseInt() ?? -1;
            SpawnType = (CLUSTER_SPAWN?)bdspCommand.Macro.GetValue("spawnType")?.ParseInt() ?? 0;
            SpawnAxis = (CLUSTER_POS_AXIS?)bdspCommand.Macro.GetValue("spawnAxis")?.ParseInt() ?? 0;
            SpawnSize = bdspCommand.Macro.GetValue("spawnSize")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            SpawnDegS = bdspCommand.Macro.GetValue("spawnDegS")?.ParseInt() ?? -1;
            SpawnDegE = bdspCommand.Macro.GetValue("spawnDegE")?.ParseInt() ?? 360;
            SpawnLen = bdspCommand.Macro.GetValue("spawnLen")?.ParseInt() ?? 0;
            IsMulti = bdspCommand.Macro.GetValue("isMulti")?.ParseBool() ?? false;
        }
    }
}
