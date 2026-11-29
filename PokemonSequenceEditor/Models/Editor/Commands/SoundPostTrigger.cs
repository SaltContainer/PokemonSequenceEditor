using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundPostTrigger : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundPostTrigger;
        public override string Name => "SoundPostTrigger";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trigger")]
		public string Trigger { get; set; }

        public SoundPostTrigger(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trigger = bdspCommand.Macro.GetValue("trigger")?.ParseString() ?? string.Empty;
        }
    }
}
