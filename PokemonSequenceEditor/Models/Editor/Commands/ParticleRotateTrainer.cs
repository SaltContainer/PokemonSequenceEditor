using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleRotateTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleRotateTrainer;
        public override string Name => "ParticleRotateTrainer";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER Trg { get; set; }
		public string Node { get; set; }
		public float Ofs { get; set; }
		public bool Vertical { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleRotateTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseFloat() ?? 0.0f;
            Vertical = bdspCommand.Macro.GetValue("vertical")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
