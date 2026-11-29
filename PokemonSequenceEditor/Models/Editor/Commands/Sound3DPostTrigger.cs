using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DPostTrigger : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DPostTrigger;
        public override string Name => "Sound3DPostTrigger";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trigger")]
		public string Trigger { get; set; }

        public Sound3DPostTrigger(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trigger = bdspCommand.Macro.GetValue("trigger")?.ParseString() ?? string.Empty;
        }
    }
}
