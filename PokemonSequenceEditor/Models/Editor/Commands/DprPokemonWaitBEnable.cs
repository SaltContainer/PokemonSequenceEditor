using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonWaitBEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonWaitBEnable;
        public override string Name => "DprPokemonWaitBEnable";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public bool Enable { get; set; }

        public DprPokemonWaitBEnable(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Enable = bdspCommand.Macro.GetValue("enable")?.ParseBool() ?? false;
        }
    }
}
