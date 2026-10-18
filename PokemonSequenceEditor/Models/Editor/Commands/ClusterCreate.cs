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

        public string File { get; set; }
        public string FileAnm { get; set; }
        public bool UseAnm { get; set; }
        public SEQ_DEF_DRAWTYPE DrawType { get; set; }
        public SEQ_DEF_ROTATE_ORDER RotOrder { get; set; }
        public int SpawnMax { get; set; }
        public int SpawnTime { get; set; }
        public int SpawnInterval { get; set; }
        public int SpawnNum { get; set; }
        public int SpawnRate { get; set; }
        public int SpawnLife { get; set; }
        public CLUSTER_SPAWN SpawnType { get; set; }
        public CLUSTER_POS_AXIS SpawnAxis { get; set; }
        public Vector3 SpawnSize { get; set; }
        public int SpawnDegS { get; set; }
        public int SpawnDegE { get; set; }
        public int SpawnLen { get; set; }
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
