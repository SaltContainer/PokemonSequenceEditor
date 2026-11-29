using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerChangeMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerChangeMotion;
        public override string Name => "TrainerChangeMotion";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }

        public TrainerChangeMotion(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
        }
    }
}
