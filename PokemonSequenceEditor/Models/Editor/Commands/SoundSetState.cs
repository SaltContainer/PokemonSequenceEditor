using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundSetState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundSetState;
        public override string Name => "SoundSetState";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("soundGroup")]
		public string SoundGroup { get; set; }
		[CommandValueName("soundName")]
		public string SoundName { get; set; }

        public SoundSetState(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            SoundGroup = bdspCommand.Macro.GetValue("group")?.ParseString() ?? string.Empty;
            SoundName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
        }
    }
}
