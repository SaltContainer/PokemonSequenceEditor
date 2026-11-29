using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerSetAnimationConfig : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerSetAnimationConfig;
        public override string Name => "TrainerSetAnimationConfig";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadTrainerAnimationConfig";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("cfgfile")]
		public string Cfgfile { get; set; }
		[CommandValueName("pakfile")]
		public string Pakfile { get; set; }
		[CommandValueName("isPlayer")]
		public bool IsPlayer { get; set; }

        public TrainerSetAnimationConfig(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Cfgfile = values.GetValueOrDefault("cfgfile")?.ParseString() ?? string.Empty;
            Pakfile = values.GetValueOrDefault("pakfile")?.ParseString() ?? string.Empty;
            IsPlayer = values.GetValueOrDefault("isPlayer")?.ParseBool() ?? false;
        }
    }
}
