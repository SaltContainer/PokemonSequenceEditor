using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonMoveRelativeTrainer : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonMoveRelativeTrainer;
        public override string Name => "PokemonMoveRelativeTrainer";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("moveTrg")]
		public SEQ_DEF_POS MoveTrg { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER Trg { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PokemonMoveRelativeTrainer(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MoveTrg = (SEQ_DEF_POS?)values.GetValueOrDefault("moveTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Trg = (SEQ_DEF_TRAINER?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? false;
            ForceUpdate = values.GetValueOrDefault("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
