using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DMovePosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DMovePosition;
        public override string Name => "Sound3DMovePosition";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 Pos { get; set; }
		public bool Relative { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool[] EnableElem { get; set; }

        public Sound3DMovePosition(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
