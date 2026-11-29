using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonMotionStateBool : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonMotionStateBool;
        public override string Name => "PokemonMotionStateBool";
        public override string Color => "red";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("state")]
		public string State { get; set; }
		[CommandValueName("flg")]
		public bool Flg { get; set; }

        public PokemonMotionStateBool(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            State = values.GetValueOrDefault("state")?.ParseString() ?? string.Empty;
            Flg = values.GetValueOrDefault("flg")?.ParseBool() ?? false;
        }
    }
}
