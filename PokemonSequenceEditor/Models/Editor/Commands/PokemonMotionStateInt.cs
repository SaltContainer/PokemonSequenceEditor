using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonMotionStateInt : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonMotionStateInt;
        public override string Name => "PokemonMotionStateInt";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }
		[CommandValueName("number")]
		public int Number { get; set; }

        public PokemonMotionStateInt(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
            Number = bdspCommand.Macro.GetValue("number")?.ParseInt() ?? 0;
        }
    }
}
