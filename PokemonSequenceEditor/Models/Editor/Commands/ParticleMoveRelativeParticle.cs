using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleMoveRelativeParticle : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleMoveRelativeParticle;
        public override string Name => "ParticleMoveRelativeParticle";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public int Trg { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isRotPos")]
		public bool IsRotPos { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleMoveRelativeParticle(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 1;
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRotPos = bdspCommand.Macro.GetValue("isRotPos")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
