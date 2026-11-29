using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraReset : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraReset;
        public override string Name => "CameraReset";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public CameraReset(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
