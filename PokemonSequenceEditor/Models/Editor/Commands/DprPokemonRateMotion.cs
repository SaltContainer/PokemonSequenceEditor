using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonRateMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonRateMotion;
        public override string Name => "DprPokemonRateMotion";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("index")]
		public int Index { get; set; }
		[CommandValueName("duration")]
		public float Duration { get; set; }
		[CommandValueName("startTime")]
		public float StartTime { get; set; }

        public DprPokemonRateMotion(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Index = values.GetValueOrDefault("index")?.ParseInt() ?? 0;
            Duration = values.GetValueOrDefault("duration")?.ParseFloat() ?? 0.0f;
            StartTime = values.GetValueOrDefault("startTime")?.ParseFloat() ?? 0.0f;
        }
    }
}
