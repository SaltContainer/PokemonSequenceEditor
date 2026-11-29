using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerMoveReset : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerMoveReset;
        public override string Name => "TrainerMoveReset";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("origin")]
		public bool Origin { get; set; }

        public TrainerMoveReset(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Origin = bdspCommand.Macro.GetValue("origin")?.ParseBool() ?? false;
        }
    }
}
