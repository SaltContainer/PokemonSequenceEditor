using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OldSoundPokePinchFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OldSoundPokePinchFlg;
        public override string Name => "OldSoundPokePinchFlg";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isRTPC")]
		public bool IsRTPC { get; set; }
		[CommandValueName("isPlay")]
		public bool IsPlay { get; set; }

        public OldSoundPokePinchFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsRTPC = bdspCommand.Macro.GetValue("isRTPC")?.ParseBool() ?? true;
            IsPlay = bdspCommand.Macro.GetValue("isPlay")?.ParseBool() ?? true;
        }
    }
}
