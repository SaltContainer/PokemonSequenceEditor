using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialChangeReferencePokemon : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialChangeReferencePokemon;
        public override string Name => "SpecialChangeReferencePokemon";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		public SEQ_DEF_POS Ref;
		[CommandValueName("noLoad")]
		public bool NoLoad { get; set; }

        public SpecialChangeReferencePokemon(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Ref = (SEQ_DEF_POS?)values.GetValueOrDefault("ref")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            NoLoad = values.GetValueOrDefault("noLoad")?.ParseBool() ?? false;
        }
    }
}
