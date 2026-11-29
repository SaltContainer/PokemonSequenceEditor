using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprTrainerScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprTrainerScale;
        public override string Name => "DprTrainerScale";
        public override string Color => "lightyellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("scale")]
		public Vector3 Scale { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprTrainerScale(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Scale = bdspCommand.Macro.GetValue("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
