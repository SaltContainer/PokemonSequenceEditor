using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundFinishCheckInvalid : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundFinishCheckInvalid;
        public override string Name => "OldSoundFinishCheckInvalid";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("enable")]
		public bool Enable { get; set; }

        public OldSoundFinishCheckInvalid(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
        }
    }
}
