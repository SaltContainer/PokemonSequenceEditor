using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSetChild : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSetChild;
        public override string Name => "ClusterSetChild";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("parent")]
		public int Parent { get; set; }
		[CommandValueName("clusterType")]
		public CLUSTER_CHILD ClusterType { get; set; }
		[CommandValueName("follow")]
		public bool Follow { get; set; }

        public ClusterSetChild(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Parent = bdspCommand.Macro.GetValue("parent")?.ParseInt() ?? -1;
            ClusterType = (CLUSTER_CHILD?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            Follow = bdspCommand.Macro.GetValue("follow")?.ParseBool() ?? false;
        }
    }
}
