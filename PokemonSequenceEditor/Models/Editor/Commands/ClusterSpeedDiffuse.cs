using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSpeedDiffuse : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSpeedDiffuse;
        public override string Name => "ClusterSpeedDiffuse";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("center")]
		public CLUSTER_POS Center { get; set; }
		[CommandValueName("offset")]
		public Vector3 Offset { get; set; }
		[CommandValueName("spd")]
		public float Spd { get; set; }
		[CommandValueName("acc")]
		public float Acc { get; set; }

        public ClusterSpeedDiffuse(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Center = (CLUSTER_POS?)bdspCommand.Macro.GetValue("center")?.ParseInt() ?? 0;
            Offset = bdspCommand.Macro.GetValue("offset")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Spd = bdspCommand.Macro.GetValue("spd")?.ParseFloat() ?? 0.0f;
            Acc = bdspCommand.Macro.GetValue("acc")?.ParseFloat() ?? 1.0f;
        }
    }
}
