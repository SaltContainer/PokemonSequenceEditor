using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterMovePosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterMovePosition;
        public override string Name => "ClusterMovePosition";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 Pos { get; set; }
		public bool Relative { get; set; }

        public ClusterMovePosition(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Pos = bdspCommand.Macro.GetValue("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
        }
    }
}
