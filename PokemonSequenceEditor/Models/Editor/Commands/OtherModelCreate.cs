using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class OtherModelCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.OtherModelCreate;
        public override string Name => "OtherModelCreate";
        public override string Color => "violet";
        public override string Type => "";
        public override string PreFunc => "PreloadOtherModel";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("monsno")]
		public int Monsno { get; set; }
		[CommandValueName("form")]
		public int Form { get; set; }
		[CommandValueName("sex")]
		public SEQ_DEF_MONS_SEX Sex { get; set; }
		[CommandValueName("isRare")]
		public bool IsRare { get; set; }
		[CommandValueName("isEgg")]
		public bool IsEgg { get; set; }
		[CommandValueName("gType")]
		public SEQ_DEF_POKE_G GType { get; set; }

        public OtherModelCreate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Monsno = bdspCommand.Macro.GetValue("Monsno")?.ParseInt() ?? -1;
            Form = bdspCommand.Macro.GetValue("Form")?.ParseInt() ?? -1;
            Sex = (SEQ_DEF_MONS_SEX?)bdspCommand.Macro.GetValue("Sex")?.ParseInt() ?? 0;
            IsRare = bdspCommand.Macro.GetValue("IsRare")?.ParseBool() ?? false;
            IsEgg = bdspCommand.Macro.GetValue("IsEgg")?.ParseBool() ?? false;
            GType = (SEQ_DEF_POKE_G?)bdspCommand.Macro.GetValue("gType")?.ParseInt() ?? 0;
        }
    }
}
