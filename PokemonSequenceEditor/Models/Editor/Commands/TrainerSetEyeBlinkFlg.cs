using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerSetEyeBlinkFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerSetEyeBlinkFlg;
        public override string Name => "TrainerSetEyeBlinkFlg";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("enable")]
		public bool Enable { get; set; }
		[CommandValueName("check")]
		public bool Check { get; set; }
		[CommandValueName("loseCheck")]
		public bool LoseCheck { get; set; }

        public TrainerSetEyeBlinkFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? true;
            Check = bdspCommand.Macro.GetValue("check")?.ParseBool() ?? false;
            LoseCheck = bdspCommand.Macro.GetValue("loseCheck")?.ParseBool() ?? false;
        }
    }
}
