using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonSetMotionSpeed : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonSetMotionSpeed;
        public override string Name => "ContestPokemonSetMotionSpeed";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("flg")]
		public bool Flg { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("speed")]
		public float Speed { get; set; }

        public ContestPokemonSetMotionSpeed(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Flg = values.GetValueOrDefault("flg")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Speed = values.GetValueOrDefault("speed")?.ParseFloat() ?? 0.0f;
        }
    }
}
