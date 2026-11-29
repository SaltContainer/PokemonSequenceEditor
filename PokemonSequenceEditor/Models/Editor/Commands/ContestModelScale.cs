using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestModelScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestModelScale;
        public override string Name => "ContestModelScale";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("scale")]
		public Vector3 Scale { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ContestModelScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Scale = bdspCommand.Macro.GetValue("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
