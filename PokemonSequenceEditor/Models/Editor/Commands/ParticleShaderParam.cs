using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleShaderParam : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleShaderParam;
        public override string Name => "ParticleShaderParam";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public bool Reset { get; set; }
		public Vector3 Col { get; set; }
		public float Alpha { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleShaderParam(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Reset = bdspCommand.Macro.GetValue("reset")?.ParseBool() ?? false;
            Col = bdspCommand.Macro.GetValue("col")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Alpha = bdspCommand.Macro.GetValue("alpha")?.ParseFloat() ?? 1.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
