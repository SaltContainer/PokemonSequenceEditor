using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OtherModelMotionState : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OtherModelMotionState;
        public override string Name => "OtherModelMotionState";
        public override string Color => "violet";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }
		[CommandValueName("reset")]
		public bool Reset { get; set; }

        public OtherModelMotionState(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            State = bdspCommand.Macro.GetValue("state")?.ParseString() ?? string.Empty;
            Reset = bdspCommand.Macro.GetValue("reset")?.ParseBool() ?? false;
        }
    }
}
