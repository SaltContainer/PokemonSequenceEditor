using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleCreateSeal : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleCreateSeal;
        public override string Name => "DprParticleCreateSeal";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "PreloadParticle";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("index")]
		public int Index { get; set; }
		[CommandValueName("grpNo")]
		public int GrpNo { get; set; }
		[CommandValueName("deleteType")]
		public SEQ_DEF_PARTICLE_DELETE DeleteType { get; set; }

        public DprParticleCreateSeal(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Index = values.GetValueOrDefault("index")?.ParseInt() ?? -1;
            GrpNo = values.GetValueOrDefault("grpNo")?.ParseInt() ?? -1;
            DeleteType = (SEQ_DEF_PARTICLE_DELETE?)values.GetValueOrDefault("deleteType")?.ParseInt() ?? 0;
        }
    }
}
