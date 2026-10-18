using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GPokemonSetLookAtPosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GPokemonSetLookAtPosition;
        public override string Name => "GPokemonSetLookAtPosition";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		public bool Enable { get; set; }
		public SEQ_DEF_POS Trg { get; set; }
		public Vector3 Pos { get; set; }
		public bool Relative { get; set; }
		public bool IsRotPos { get; set; }
		public bool IsFlip { get; set; }
		public bool[] EnableElem { get; set; }

        public GPokemonSetLookAtPosition(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            IsRotPos = bdspCommand.Macro.GetValue("isRotPos")?.ParseBool() ?? false;
            IsFlip = bdspCommand.Macro.GetValue("isFlip")?.ParseBool() ?? false;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
