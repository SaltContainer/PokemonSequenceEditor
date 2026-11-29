using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprSetDOFSensorScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprSetDOFSensorScale;
        public override string Name => "DprSetDOFSensorScale";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("scale")]
		public float Scale { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprSetDOFSensorScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Scale = bdspCommand.Macro.GetValue("scale")?.ParseFloat() ?? 1.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
