using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSetSpawnTime : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSetSpawnTime;
        public override string Name => "ClusterSetSpawnTime";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("spawnTime")]
		public int SpawnTime { get; set; }

        public ClusterSetSpawnTime(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            SpawnTime = values.GetValueOrDefault("spawnTime")?.ParseInt() ?? -1;
        }
    }
}
