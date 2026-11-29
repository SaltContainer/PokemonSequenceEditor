using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraLookAtTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraLookAtTrainer;
        public override string Name => "DprCameraLookAtTrainer";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE_MODEL Node { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprCameraLookAtTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = (SEQ_DEF_NODE_MODEL?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? (SEQ_DEF_NODE_MODEL)(-1);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
