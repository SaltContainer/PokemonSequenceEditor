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

        public OtherModelCreate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Monsno = values.GetValueOrDefault("Monsno")?.ParseInt() ?? -1;
            Form = values.GetValueOrDefault("Form")?.ParseInt() ?? -1;
            Sex = (SEQ_DEF_MONS_SEX?)values.GetValueOrDefault("Sex")?.ParseInt() ?? 0;
            IsRare = values.GetValueOrDefault("IsRare")?.ParseBool() ?? false;
            IsEgg = values.GetValueOrDefault("IsEgg")?.ParseBool() ?? false;
            GType = (SEQ_DEF_POKE_G?)values.GetValueOrDefault("gType")?.ParseInt() ?? 0;
        }
    }
}
