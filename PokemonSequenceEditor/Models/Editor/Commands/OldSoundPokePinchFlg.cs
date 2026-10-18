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

		public bool IsRTPC { get; set; }
		public bool IsPlay { get; set; }

        public OldSoundPokePinchFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsRTPC = bdspCommand.Macro.GetValue("isRTPC")?.ParseBool() ?? true;
            IsPlay = bdspCommand.Macro.GetValue("isPlay")?.ParseBool() ?? true;
        }
    }
}
