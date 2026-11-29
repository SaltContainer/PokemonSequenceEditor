using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundPostEvent : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundPostEvent;
        public override string Name => "SoundPostEvent";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("event")]
		public string Event { get; set; }
		[CommandValueName("isAttrEffect")]
		public bool IsAttrEffect { get; set; }

        public SoundPostEvent(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Event = bdspCommand.Macro.GetValue("event")?.ParseString() ?? string.Empty;
            IsAttrEffect = bdspCommand.Macro.GetValue("isAttrEffect")?.ParseBool() ?? false;
        }
    }
}
