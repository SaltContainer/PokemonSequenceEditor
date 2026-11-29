using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprModelParticleStop : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprModelParticleStop;
        public override string Name => "DprModelParticleStop";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("particleIndex")]
		public int ParticleIndex { get; set; }

        public DprModelParticleStop(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            ParticleIndex = values.GetValueOrDefault("particleIndex")?.ParseInt() ?? 0;
        }
    }
}
