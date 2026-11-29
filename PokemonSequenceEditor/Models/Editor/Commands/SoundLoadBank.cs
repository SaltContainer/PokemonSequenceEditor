using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundLoadBank : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundLoadBank;
        public override string Name => "SoundLoadBank";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadSoundBank";

		[CommandValueName("event")]
		public string Event { get; set; }

        public SoundLoadBank(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Event = bdspCommand.Macro.GetValue("event")?.ParseString() ?? string.Empty;
        }
    }
}
