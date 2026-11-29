using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprTrainerMoveReset : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprTrainerMoveReset;
        public override string Name => "DprTrainerMoveReset";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("place")]
		public SEQ_DEF_DEFAULT_PLACEMENT Place { get; set; }

        public DprTrainerMoveReset(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Place = (SEQ_DEF_DEFAULT_PLACEMENT?)bdspCommand.Macro.GetValue("place")?.ParseInt() ?? 0;
        }
    }
}
