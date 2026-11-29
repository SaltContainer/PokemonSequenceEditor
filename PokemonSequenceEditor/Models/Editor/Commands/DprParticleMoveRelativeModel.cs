using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprParticleMoveRelativeModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprParticleMoveRelativeModel;
        public override string Name => "DprParticleMoveRelativeModel";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("grpNo")]
		public int GrpNo { get; set; }
		[CommandValueName("nodeIndex")]
		public int NodeIndex { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprParticleMoveRelativeModel(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            GrpNo = values.GetValueOrDefault("grpNo")?.ParseInt() ?? -1;
            NodeIndex = values.GetValueOrDefault("nodeIndex")?.ParseInt() ?? 0;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
