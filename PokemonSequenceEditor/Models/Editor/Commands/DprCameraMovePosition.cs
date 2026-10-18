using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraMovePosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraMovePosition;
        public override string Name => "DprCameraMovePosition";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 Pos { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool Relative { get; set; }
		public bool[] EnableElemPos { get; set; }

        public DprCameraMovePosition(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            EnableElemPos = bdspCommand.Macro.GetValue("enableElemPos")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
