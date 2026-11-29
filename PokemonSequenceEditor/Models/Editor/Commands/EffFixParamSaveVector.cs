using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFixParamSaveVector : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFixParamSaveVector;
        public override string Name => "EffFixParamSaveVector";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("trgPoke")]
		public bool TrgPoke { get; set; }
		[CommandValueName("trgTra")]
		public bool TrgTra { get; set; }
		[CommandValueName("effName")]
		public string EffName { get; set; }
		[CommandValueName("dataresto")]
		public bool Dataresto { get; set; }

        public EffFixParamSaveVector(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgPoke = bdspCommand.Macro.GetValue("trgPoke")?.ParseBool() ?? true;
            TrgTra = bdspCommand.Macro.GetValue("trgTra")?.ParseBool() ?? false;
            EffName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
            Dataresto = bdspCommand.Macro.GetValue("dataresto")?.ParseBool() ?? false;
        }
    }
}
