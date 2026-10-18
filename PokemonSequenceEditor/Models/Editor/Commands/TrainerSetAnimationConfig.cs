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

		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		public string Cfgfile { get; set; }
		public string Pakfile { get; set; }
		public bool IsPlayer { get; set; }

        public TrainerSetAnimationConfig(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Cfgfile = bdspCommand.Macro.GetValue("cfgfile")?.ParseString() ?? string.Empty;
            Pakfile = bdspCommand.Macro.GetValue("pakfile")?.ParseString() ?? string.Empty;
            IsPlayer = bdspCommand.Macro.GetValue("isPlayer")?.ParseBool() ?? false;
        }
    }
}
