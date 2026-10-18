using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprModelFollowModelMove : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprModelFollowModelMove;
        public override string Name => "DprModelFollowModelMove";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		public int GrpNo { get; set; }
		public int NodeIndex { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprModelFollowModelMove(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            GrpNo = bdspCommand.Macro.GetValue("grpNo")?.ParseInt() ?? -1;
            NodeIndex = bdspCommand.Macro.GetValue("nodeIndex")?.ParseInt() ?? 0;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
