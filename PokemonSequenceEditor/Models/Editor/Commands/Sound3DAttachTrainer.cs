using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DAttachTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DAttachTrainer;
        public override string Name => "Sound3DAttachTrainer";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("isAnimScl")]
		public bool IsAnimScl { get; set; }
		[CommandValueName("isLocalScl")]
		public bool IsLocalScl { get; set; }

        public Sound3DAttachTrainer(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            IsAnimScl = bdspCommand.Macro.GetValue("isAnimScl")?.ParseBool() ?? false;
            IsLocalScl = bdspCommand.Macro.GetValue("isLocalScl")?.ParseBool() ?? false;
        }
    }
}
