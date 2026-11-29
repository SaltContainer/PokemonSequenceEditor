using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFixParamSetVector : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFixParamSetVector;
        public override string Name => "EffFixParamSetVector";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("trgPoke")]
		public bool TrgPoke { get; set; }
		[CommandValueName("trgTra")]
		public bool TrgTra { get; set; }
		[CommandValueName("effName")]
		public string EffName { get; set; }
		[CommandValueName("startVec")]
		public Vector3 StartVec { get; set; }
		[CommandValueName("endVec")]
		public Vector3 EndVec { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("calc")]
		public SEQ_DEF_FIXPARAM_CALC Calc { get; set; }

        public EffFixParamSetVector(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgPoke = bdspCommand.Macro.GetValue("trgPoke")?.ParseBool() ?? true;
            TrgTra = bdspCommand.Macro.GetValue("trgTra")?.ParseBool() ?? false;
            EffName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
            StartVec = bdspCommand.Macro.GetValue("startParam")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            EndVec = bdspCommand.Macro.GetValue("endParam")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            Calc = (SEQ_DEF_FIXPARAM_CALC?)bdspCommand.Macro.GetValue("calc")?.ParseInt() ?? 0;
        }
    }
}
