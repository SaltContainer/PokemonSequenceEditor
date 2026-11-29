using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Old3DSoundSetSwitch : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Old3DSoundSetSwitch;
        public override string Name => "Old3DSoundSetSwitch";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("soundGroup")]
		public string SoundGroup { get; set; }
		[CommandValueName("soundName")]
		public string SoundName { get; set; }

        public Old3DSoundSetSwitch(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            SoundGroup = bdspCommand.Macro.GetValue("group")?.ParseString() ?? string.Empty;
            SoundName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
        }
    }
}
