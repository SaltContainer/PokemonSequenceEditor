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

        public TrainerEdgeEnable(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Visible = values.GetValueOrDefault("visible")?.ParseBool() ?? false;
        }
    }
}
