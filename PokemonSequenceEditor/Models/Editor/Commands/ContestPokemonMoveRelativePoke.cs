using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestPokemonMoveRelativePoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestPokemonMoveRelativePoke;
        public override string Name => "ContestPokemonMoveRelativePoke";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("moveTrg")]
		public SEQ_DEF_POS MoveTrg { get; set; }
		[CommandValueName("posTrg")]
		public SEQ_DEF_POS PosTrg { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE Node { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }
		[CommandValueName("rate")]
		public int Rate { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("isRotPos")]
		public bool IsRotPos { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("enableElem")]
		public bool[] EnableElem { get; set; }

        public ContestPokemonMoveRelativePoke(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MoveTrg = (SEQ_DEF_POS?)values.GetValueOrDefault("moveTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            PosTrg = (SEQ_DEF_POS?)values.GetValueOrDefault("posTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)values.GetValueOrDefault("node")?.ParseInt() ?? 0;
            Ofs = values.GetValueOrDefault("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rate = values.GetValueOrDefault("rate")?.ParseInt() ?? 100;
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
            IsRotPos = values.GetValueOrDefault("isRotPos")?.ParseBool() ?? true;
            ForceUpdate = values.GetValueOrDefault("forceUpdate")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            EnableElem = values.GetValueOrDefault("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
