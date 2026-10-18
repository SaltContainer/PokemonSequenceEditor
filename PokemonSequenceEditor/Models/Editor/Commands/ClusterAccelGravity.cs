using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterAccelGravity : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterAccelGravity;
        public override string Name => "ClusterAccelGravity";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public CLUSTER_POS ClusterType { get; set; }
		public Vector3 Pos { get; set; }
		public bool Relative { get; set; }
		public float Power { get; set; }

        public ClusterAccelGravity(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            ClusterType = (CLUSTER_POS?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            Power = bdspCommand.Macro.GetValue("power")?.ParseFloat() ?? 0.0f;
        }
    }
}
