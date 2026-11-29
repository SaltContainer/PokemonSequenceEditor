using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonSetEnableFloat : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonSetEnableFloat;
        public override string Name => "PokemonSetEnableFloat";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("enable")]
		public bool Enable { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public PokemonSetEnableFloat(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? true;
            Visible = values.GetValueOrDefault("visible")?.ParseBool() ?? false;
        }
    }
}
