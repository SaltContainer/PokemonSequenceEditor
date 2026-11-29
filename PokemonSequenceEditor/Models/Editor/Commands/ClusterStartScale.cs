using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterStartScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterStartScale;
        public override string Name => "ClusterStartScale";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("min")]
		public Vector3 Min { get; set; }
		[CommandValueName("max")]
		public Vector3 Max { get; set; }
		[CommandValueName("sync")]
		public bool Sync { get; set; }

        public ClusterStartScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Min = bdspCommand.Macro.GetValue("min")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Max = bdspCommand.Macro.GetValue("max")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Sync = bdspCommand.Macro.GetValue("sync")?.ParseBool() ?? true;
        }
    }
}
