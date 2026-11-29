using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleCreateCutSceneTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleCreateCutSceneTrainer;
        public override string Name => "DprParticleCreateCutSceneTrainer";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "PreloadParticle";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("deleteType")]
		public SEQ_DEF_PARTICLE_DELETE DeleteType { get; set; }

        public DprParticleCreateCutSceneTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            DeleteType = (SEQ_DEF_PARTICLE_DELETE?)values.GetValueOrDefault("deleteType")?.ParseInt() ?? 0;
        }
    }
}
