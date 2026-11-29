using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerChangeMotionInt : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerChangeMotionInt;
        public override string Name => "TrainerChangeMotionInt";
        public override string Color => "lightyellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }
		[CommandValueName("number")]
		public int Number { get; set; }

        public TrainerChangeMotionInt(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            State = values.GetValueOrDefault("state")?.ParseString() ?? string.Empty;
            Number = values.GetValueOrDefault("number")?.ParseInt() ?? 0;
        }
    }
}
