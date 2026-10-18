using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundMovePosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundMovePosition;
        public override string Name => "Old3DSoundMovePosition";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 Pos { get; set; }
		public bool Relative { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool[] EnableElem { get; set; }

        public Old3DSoundMovePosition(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
