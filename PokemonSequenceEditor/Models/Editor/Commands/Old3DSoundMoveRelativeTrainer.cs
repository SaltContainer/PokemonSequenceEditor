using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundMoveRelativeTrainer;
        public override string Name => "Old3DSoundMoveRelativeTrainer";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER Trg { get; set; }
		public string Node { get; set; }
		public Vector3 Pos { get; set; }
		public bool IsRot { get; set; }
		public bool ForceUpdate { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public Old3DSoundMoveRelativeTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            ForceUpdate = bdspCommand.Macro.GetValue("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
