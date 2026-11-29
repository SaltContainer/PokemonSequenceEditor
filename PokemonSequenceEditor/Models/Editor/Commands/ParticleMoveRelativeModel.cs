using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleMoveRelativeModel : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleMoveRelativeModel;
        public override string Name => "ParticleMoveRelativeModel";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("grpNo")]
		public int GrpNo { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleMoveRelativeModel(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            GrpNo = values.GetValueOrDefault("grpNo")?.ParseInt() ?? -1;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
