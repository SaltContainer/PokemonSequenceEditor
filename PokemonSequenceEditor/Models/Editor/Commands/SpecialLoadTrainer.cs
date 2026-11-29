using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialLoadTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialLoadTrainer;
        public override string Name => "SpecialLoadTrainer";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("traName")]
		public string TraName { get; set; }

        public SpecialLoadTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            TraName = bdspCommand.Macro.GetValue("traName")?.ParseString() ?? string.Empty;
        }
    }
}
