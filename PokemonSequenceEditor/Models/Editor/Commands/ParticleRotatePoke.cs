using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleRotatePoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleRotatePoke;
        public override string Name => "ParticleRotatePoke";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("dirPoke")]
		public SEQ_DEF_POS DirPoke { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE Node { get; set; }
		[CommandValueName("ofs")]
		public float Ofs { get; set; }
		[CommandValueName("vertical")]
		public bool Vertical { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleRotatePoke(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            DirPoke = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("dirPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? 0;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseFloat() ?? 0.0f;
            Vertical = bdspCommand.Macro.GetValue("vertical")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
