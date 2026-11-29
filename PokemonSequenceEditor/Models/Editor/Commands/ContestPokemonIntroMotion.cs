using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonIntroMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonIntroMotion;
        public override string Name => "ContestPokemonIntroMotion";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("height")]
		public float Height { get; set; }
		[CommandValueName("place")]
		public SEQ_DEF_DEFAULT_PLACEMENT Place { get; set; }

        public ContestPokemonIntroMotion(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Height = values.GetValueOrDefault("height")?.ParseFloat() ?? 100.0f;
            Place = (SEQ_DEF_DEFAULT_PLACEMENT?)values.GetValueOrDefault("place")?.ParseInt() ?? 0;
        }
    }
}
