using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundPostTrigger : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundPostTrigger;
        public override string Name => "Old3DSoundPostTrigger";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trigger")]
		public string Trigger { get; set; }

        public Old3DSoundPostTrigger(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trigger = bdspCommand.Macro.GetValue("trigger")?.ParseString() ?? string.Empty;
        }
    }
}
