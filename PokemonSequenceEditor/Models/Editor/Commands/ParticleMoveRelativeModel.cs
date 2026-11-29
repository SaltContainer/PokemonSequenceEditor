using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleMoveRelativeModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleMoveRelativeModel;
        public override string Name => "ParticleMoveRelativeModel";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("grpNo")]
		public int GrpNo { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleMoveRelativeModel(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            GrpNo = bdspCommand.Macro.GetValue("grpNo")?.ParseInt() ?? -1;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
