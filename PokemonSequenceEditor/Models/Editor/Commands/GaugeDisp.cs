using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GaugeDisp : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GaugeDisp;
        public override string Name => "GaugeDisp";
        public override string Color => "lightblue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }
		[CommandValueName("isUpdate")]
		public bool IsUpdate { get; set; }

        public GaugeDisp(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? true;
            IsUpdate = bdspCommand.Macro.GetValue("isUpdate")?.ParseBool() ?? false;
        }
    }
}
