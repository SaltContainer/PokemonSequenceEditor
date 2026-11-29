using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonRotatePoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonRotatePoke;
        public override string Name => "PokemonRotatePoke";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgPoke")]
		public SEQ_DEF_POS TrgPoke { get; set; }
		[CommandValueName("dirPoke")]
		public SEQ_DEF_POS DirPoke { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE Node { get; set; }
		[CommandValueName("ofs")]
		public float Ofs { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PokemonRotatePoke(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            TrgPoke = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trgPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            DirPoke = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("dirPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? 0;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
