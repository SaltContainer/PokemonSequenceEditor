using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleMovePosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleMovePosition;
        public override string Name => "ParticleMovePosition";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 Pos { get; set; }
		public bool Relative { get; set; }
		public bool IsRotPos { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool[] EnableElem { get; set; }

        public ParticleMovePosition(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            IsRotPos = bdspCommand.Macro.GetValue("isRotPos")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
