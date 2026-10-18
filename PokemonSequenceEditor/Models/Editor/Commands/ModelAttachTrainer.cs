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

		public bool IsEnable { get; set; }
		public SEQ_DEF_TRAINER Trg { get; set; }
		public string Node { get; set; }
		public bool ChangeLight { get; set; }
		public bool IsAnimScl { get; set; }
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
