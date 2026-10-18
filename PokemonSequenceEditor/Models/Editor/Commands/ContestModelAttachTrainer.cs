using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestModelAttachTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestModelAttachTrainer;
        public override string Name => "ContestModelAttachTrainer";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public bool IsEnable { get; set; }
		public SEQ_DEF_TRAINER Trg { get; set; }
		public SEQ_DEF_NODE_MODEL Node { get; set; }
		public bool IgnoreDominantHand { get; set; }
		public bool ChangeLight { get; set; }
		public bool IsAnimScl { get; set; }
		public bool IsLocalScl { get; set; }

        public ContestModelAttachTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = (SEQ_DEF_NODE_MODEL?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? (SEQ_DEF_NODE_MODEL)(-1);
            IgnoreDominantHand = bdspCommand.Macro.GetValue("ignoreDominantHand")?.ParseBool() ?? false;
            ChangeLight = bdspCommand.Macro.GetValue("changeLight")?.ParseBool() ?? false;
            IsAnimScl = bdspCommand.Macro.GetValue("isAnimScl")?.ParseBool() ?? false;
            IsLocalScl = bdspCommand.Macro.GetValue("isLocalScl")?.ParseBool() ?? false;
        }
    }
}
