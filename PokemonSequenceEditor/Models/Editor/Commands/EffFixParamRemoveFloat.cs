using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFixParamRemoveFloat : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFixParamRemoveFloat;
        public override string Name => "EffFixParamRemoveFloat";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public bool TrgPoke { get; set; }
		public bool TrgTra { get; set; }
		public string EffName { get; set; }

        public EffFixParamRemoveFloat(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgPoke = bdspCommand.Macro.GetValue("trgPoke")?.ParseBool() ?? true;
            TrgTra = bdspCommand.Macro.GetValue("trgTra")?.ParseBool() ?? false;
            EffName = bdspCommand.Macro.GetValue("name")?.ParseString() ?? string.Empty;
        }
    }
}
