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

        public EffFixParamSaveVector(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgPoke = values.GetValueOrDefault("trgPoke")?.ParseBool() ?? true;
            TrgTra = values.GetValueOrDefault("trgTra")?.ParseBool() ?? false;
            EffName = values.GetValueOrDefault("name")?.ParseString() ?? string.Empty;
            Dataresto = values.GetValueOrDefault("dataresto")?.ParseBool() ?? false;
        }
    }
}
