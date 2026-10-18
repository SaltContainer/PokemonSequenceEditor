using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFixParamSetFloat : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFixParamSetFloat;
        public override string Name => "EffFixParamSetFloat";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public bool TrgPoke { get; set; }
		public bool TrgTra { get; set; }
		public string EffName { get; set; }
		public float StartParam { get; set; }
		public float EndParam { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public SEQ_DEF_FIXPARAM_CALC Calc { get; set; }

        public EffFixParamSetFloat(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgPoke = bdspCommand.Macro.GetValue("trgPoke")?.ParseBool() ?? true;
            TrgTra = bdspCommand.Macro.GetValue("trgTra")?.ParseBool() ?? false;
            EffName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
            StartParam = bdspCommand.Macro.GetValue("startParam")?.ParseFloat() ?? 0.0f;
            EndParam = bdspCommand.Macro.GetValue("endParam")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            Calc = (SEQ_DEF_FIXPARAM_CALC?)bdspCommand.Macro.GetValue("calc")?.ParseInt() ?? 0;
        }
    }
}
