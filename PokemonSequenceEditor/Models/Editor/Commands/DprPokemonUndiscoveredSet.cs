using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprPokemonUndiscoveredSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprPokemonUndiscoveredSet;
        public override string Name => "DprPokemonUndiscoveredSet";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("startColor")]
		public Vector3 StartColor { get; set; }
		[CommandValueName("endColor")]
		public Vector3 EndColor { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("isForce")]
		public bool IsForce { get; set; }

        public DprPokemonUndiscoveredSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            StartColor = values.GetValueOrDefault("startColor")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            StartColor = values.GetValueOrDefault("endColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            IsForce = values.GetValueOrDefault("isForce")?.ParseBool() ?? false;
        }
    }
}
