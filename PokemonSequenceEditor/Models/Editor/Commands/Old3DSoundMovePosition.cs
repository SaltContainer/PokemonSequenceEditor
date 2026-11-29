using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("enableElem")]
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
