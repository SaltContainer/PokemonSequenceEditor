using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE_MODEL Node { get; set; }
		[CommandValueName("ignoreDominantHand")]
		public bool IgnoreDominantHand { get; set; }
		[CommandValueName("changeLight")]
		public bool ChangeLight { get; set; }
		[CommandValueName("isAnimScl")]
		public bool IsAnimScl { get; set; }
		[CommandValueName("isLocalScl")]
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
