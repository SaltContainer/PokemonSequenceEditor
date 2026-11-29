using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GPokemonIntroMotion : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GPokemonIntroMotion;
        public override string Name => "GPokemonIntroMotion";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadGPokemonIntro";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("landSpeed")]
		public int LandSpeed { get; set; }
		[CommandValueName("roraEffCnt")]
		public int RoraEffCnt { get; set; }

        public GPokemonIntroMotion(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            LandSpeed = values.GetValueOrDefault("landSpeed")?.ParseInt() ?? 5;
            RoraEffCnt = values.GetValueOrDefault("roraEffCnt")?.ParseInt() ?? 36;
        }
    }
}
