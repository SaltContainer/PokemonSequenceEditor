using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerChangeMotionInt : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerChangeMotionInt;
        public override string Name => "TrainerChangeMotionInt";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }
		[CommandValueName("number")]
		public int Number { get; set; }

        public TrainerChangeMotionInt(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
            Number = bdspCommand.Macro.GetValue("number")?.ParseInt() ?? 0;
        }
    }
}
