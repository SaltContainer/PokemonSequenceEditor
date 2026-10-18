using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleMultiplyColorSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleMultiplyColorSet;
        public override string Name => "DprParticleMultiplyColorSet";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		public bool Reset { get; set; }
		public Vector3 Col { get; set; }
		public float Alpha { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprParticleMultiplyColorSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Reset = bdspCommand.Macro.GetValue("reset")?.ParseBool() ?? false;
            Col = bdspCommand.Macro.GetValue("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = bdspCommand.Macro.GetValue("alpha")?.ParseFloat() ?? 1.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
