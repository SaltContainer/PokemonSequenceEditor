using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerEdgeEnable : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerEdgeEnable;
        public override string Name => "TrainerEdgeEnable";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("visible")]
		public bool Visible { get; set; }

        public TrainerEdgeEnable(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? false;
        }
    }
}
