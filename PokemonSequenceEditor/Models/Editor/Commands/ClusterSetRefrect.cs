using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSetRefrect : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSetRefrect;
        public override string Name => "ClusterSetRefrect";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public float Pos { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("refDir")]
		public CLUSTER_POS_PLANE RefDir { get; set; }
		[CommandValueName("refAct")]
		public CLUSTER_REFRECT RefAct { get; set; }
		[CommandValueName("brake")]
		public float Brake { get; set; }

        public ClusterSetRefrect(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseFloat() ?? 0.0f;
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            RefDir = (CLUSTER_POS_PLANE?)bdspCommand.Macro.GetValue("refDir")?.ParseInt() ?? 0;
            RefAct = (CLUSTER_REFRECT?)bdspCommand.Macro.GetValue("refAct")?.ParseInt() ?? 0;
            Brake = bdspCommand.Macro.GetValue("brake")?.ParseFloat() ?? 1.0f;
        }
    }
}
