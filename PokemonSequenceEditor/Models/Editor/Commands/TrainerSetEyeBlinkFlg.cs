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

        public TrainerSetEyeBlinkFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? true;
            Check = values.GetValueOrDefault("check")?.ParseBool() ?? false;
            LoseCheck = values.GetValueOrDefault("loseCheck")?.ParseBool() ?? false;
        }
    }
}
