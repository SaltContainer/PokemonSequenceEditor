using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelAttachTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelAttachTrainer;
        public override string Name => "ModelAttachTrainer";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("changeLight")]
		public bool ChangeLight { get; set; }
		[CommandValueName("isAnimScl")]
		public bool IsAnimScl { get; set; }
		[CommandValueName("isLocalScl")]
		public bool IsLocalScl { get; set; }

        public ModelAttachTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            ChangeLight = bdspCommand.Macro.GetValue("changeLight")?.ParseBool() ?? false;
            IsAnimScl = bdspCommand.Macro.GetValue("isAnimScl")?.ParseBool() ?? false;
            IsLocalScl = bdspCommand.Macro.GetValue("isLocalScl")?.ParseBool() ?? false;
        }
    }
}
