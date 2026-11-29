using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundSetSwitch : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundSetSwitch;
        public override string Name => "SoundSetSwitch";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("soundGroup")]
		public string SoundGroup { get; set; }
		[CommandValueName("soundName")]
		public string SoundName { get; set; }

        public SoundSetSwitch(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            SoundGroup = bdspCommand.Macro.GetValue("group")?.ParseString() ?? string.Empty;
            SoundName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
        }
    }
}
