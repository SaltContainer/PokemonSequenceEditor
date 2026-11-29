using PokemonSequenceEditor.Models.Attributes;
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

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("monsno")]
		public int Monsno { get; set; }
		[CommandValueName("form")]
		public int Form { get; set; }
		[CommandValueName("gType")]
		public SEQ_DEF_POKE_G GType { get; set; }

        public SpecialChangePokemonFromSimpleParam(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Monsno = values.GetValueOrDefault("Monsno")?.ParseInt() ?? -1;
            Form = values.GetValueOrDefault("Form")?.ParseInt() ?? -1;
            GType = (SEQ_DEF_POKE_G?)values.GetValueOrDefault("gType")?.ParseInt() ?? 0;
        }
    }
}
