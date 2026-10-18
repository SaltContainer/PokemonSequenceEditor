using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerChangeMotionKisekae : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerChangeMotionKisekae;
        public override string Name => "TrainerChangeMotionKisekae";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public SEQ_DEF_TRAINER Trg { get; set; }
		public string File { get; set; }
		public bool Loop { get; set; }

        public TrainerChangeMotionKisekae(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            File = bdspCommand.Macro.GetValue("file")?.ParseString() ?? string.Empty;
            Loop = bdspCommand.Macro.GetValue("loop")?.ParseBool() ?? false;
        }
    }
}
