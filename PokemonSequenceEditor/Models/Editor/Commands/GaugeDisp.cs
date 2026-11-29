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

        public GaugeDisp(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Visible = values.GetValueOrDefault("visible")?.ParseBool() ?? true;
            IsUpdate = values.GetValueOrDefault("isUpdate")?.ParseBool() ?? false;
        }
    }
}
