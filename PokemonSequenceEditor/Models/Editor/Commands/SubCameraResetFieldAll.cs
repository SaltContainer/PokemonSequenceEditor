using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraResetFieldAll : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraResetFieldAll;
        public override string Name => "SubCameraResetFieldAll";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public SubCameraResetFieldAll(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
