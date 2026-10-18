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

		public string Event { get; set; }
		public bool IsAttrEffect { get; set; }

        public SoundPostEvent(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Event = bdspCommand.Macro.GetValue("event")?.ParseString() ?? string.Empty;
            IsAttrEffect = bdspCommand.Macro.GetValue("isAttrEffect")?.ParseBool() ?? false;
        }
    }
}
