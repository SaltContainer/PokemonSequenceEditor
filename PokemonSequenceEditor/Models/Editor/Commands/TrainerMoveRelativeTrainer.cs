using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class TrainerMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.TrainerMoveRelativeTrainer;
        public override string Name => "TrainerMoveRelativeTrainer";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("moveTrg")]
		public SEQ_DEF_TRAINER MoveTrg { get; set; }
		[CommandValueName("moveNode")]
		public string MoveNode { get; set; }
		[CommandValueName("posTrg")]
		public SEQ_DEF_TRAINER PosTrg { get; set; }
		[CommandValueName("posNode")]
		public string PosNode { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public TrainerMoveRelativeTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MoveTrg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("moveTrg")?.ParseInt() ?? 0;
            MoveNode = values.GetValueOrDefault("moveNode")?.ParseString() ?? string.Empty;
            PosTrg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("posTrg")?.ParseInt() ?? 0;
            PosNode = values.GetValueOrDefault("posNode")?.ParseString() ?? string.Empty;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? false;
            ForceUpdate = values.GetValueOrDefault("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
