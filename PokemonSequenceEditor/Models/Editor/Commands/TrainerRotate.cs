using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerRotate;
        public override string Name => "TrainerRotate";
        public override string Color => "lightyellow";
        public override string Type => "";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		public Vector3 Rot { get; set; }
		public bool Relative { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public TrainerRotate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
