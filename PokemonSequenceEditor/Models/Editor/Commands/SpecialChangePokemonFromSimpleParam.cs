using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialChangePokemonFromSimpleParam : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialChangePokemonFromSimpleParam;
        public override string Name => "SpecialChangePokemonFromSimpleParam";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_POS Trg { get; set; }
		public int Monsno { get; set; }
		public int Form { get; set; }
		public SEQ_DEF_POKE_G GType { get; set; }

        public SpecialChangePokemonFromSimpleParam(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Monsno = bdspCommand.Macro.GetValue("Monsno")?.ParseInt() ?? -1;
            Form = bdspCommand.Macro.GetValue("Form")?.ParseInt() ?? -1;
            GType = (SEQ_DEF_POKE_G?)bdspCommand.Macro.GetValue("gType")?.ParseInt() ?? 0;
        }
    }
}
