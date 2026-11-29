using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundPostEvent : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundPostEvent;
        public override string Name => "Old3DSoundPostEvent";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("event")]
		public string Event { get; set; }

        public Old3DSoundPostEvent(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Event = bdspCommand.Macro.GetValue("event")?.ParseString() ?? string.Empty;
        }
    }
}
