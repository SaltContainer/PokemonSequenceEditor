using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundLoadBank : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundLoadBank;
        public override string Name => "OldSoundLoadBank";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadSoundBank";

		[CommandValueName("event")]
		public string Event { get; set; }

        public OldSoundLoadBank(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Event = bdspCommand.Macro.GetValue("event")?.ParseString() ?? string.Empty;
        }
    }
}
