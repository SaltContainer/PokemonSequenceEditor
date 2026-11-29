using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffLightDirection : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffLightDirection;
        public override string Name => "EffLightDirection";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("dir")]
		public Vector3 Dir { get; set; }

        public EffLightDirection(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Dir = bdspCommand.Macro.GetValue("dir")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
