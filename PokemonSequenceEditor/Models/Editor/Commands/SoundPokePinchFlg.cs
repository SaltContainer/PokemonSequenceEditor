using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SoundPokePinchFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SoundPokePinchFlg;
        public override string Name => "SoundPokePinchFlg";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isRTPC")]
		public bool IsRTPC { get; set; }
		[CommandValueName("isPlay")]
		public bool IsPlay { get; set; }

        public SoundPokePinchFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsRTPC = bdspCommand.Macro.GetValue("isRTPC")?.ParseBool() ?? true;
            IsPlay = bdspCommand.Macro.GetValue("isPlay")?.ParseBool() ?? true;
        }
    }
}
