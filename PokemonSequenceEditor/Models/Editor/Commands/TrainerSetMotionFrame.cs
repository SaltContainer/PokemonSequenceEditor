using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerSetMotionFrame : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerSetMotionFrame;
        public override string Name => "TrainerSetMotionFrame";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("frame")]
		public float Frame { get; set; }

        public TrainerSetMotionFrame(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Trg = (SEQ_DEF_TRAINER?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? 0;
            Frame = bdspCommand.Macro.GetValue("frame")?.ParseFloat() ?? 0.0f;
        }
    }
}
