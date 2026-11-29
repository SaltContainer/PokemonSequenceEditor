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

        public ClusterSetSpawnTime(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            SpawnTime = bdspCommand.Macro.GetValue("spawnTime")?.ParseInt() ?? -1;
        }
    }
}
