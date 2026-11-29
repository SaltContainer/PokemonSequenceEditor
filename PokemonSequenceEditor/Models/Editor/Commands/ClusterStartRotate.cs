using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterStartRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterStartRotate;
        public override string Name => "ClusterStartRotate";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("min")]
		public Vector3 Min { get; set; }
		[CommandValueName("max")]
		public Vector3 Max { get; set; }

        public ClusterStartRotate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Min = bdspCommand.Macro.GetValue("min")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Max = bdspCommand.Macro.GetValue("max")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
