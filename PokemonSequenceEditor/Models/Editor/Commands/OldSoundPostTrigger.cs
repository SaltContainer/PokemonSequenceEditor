using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundPostTrigger : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundPostTrigger;
        public override string Name => "OldSoundPostTrigger";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trigger")]
		public string Trigger { get; set; }

        public OldSoundPostTrigger(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trigger = bdspCommand.Macro.GetValue("trigger")?.ParseString() ?? string.Empty;
        }
    }
}
