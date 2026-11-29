using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterScale;
        public override string Name => "ClusterScale";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("scale")]
		public Vector3 Scale { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }

        public ClusterScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Scale = bdspCommand.Macro.GetValue("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
        }
    }
}
