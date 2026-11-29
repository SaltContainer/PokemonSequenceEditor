using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFixParamSetVector : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFixParamSetVector;
        public override string Name => "EffFixParamSetVector";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("trgPoke")]
		public bool TrgPoke { get; set; }
		[CommandValueName("trgTra")]
		public bool TrgTra { get; set; }
		[CommandValueName("effName")]
		public string EffName { get; set; }
		[CommandValueName("startVec")]
		public Vector3 StartVec { get; set; }
		[CommandValueName("endVec")]
		public Vector3 EndVec { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("calc")]
		public SEQ_DEF_FIXPARAM_CALC Calc { get; set; }

        public EffFixParamSetVector(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgPoke = values.GetValueOrDefault("trgPoke")?.ParseBool() ?? true;
            TrgTra = values.GetValueOrDefault("trgTra")?.ParseBool() ?? false;
            EffName = values.GetValueOrDefault("name")?.ParseString() ?? string.Empty;
            StartVec = values.GetValueOrDefault("startParam")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            EndVec = values.GetValueOrDefault("endParam")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            Calc = (SEQ_DEF_FIXPARAM_CALC?)values.GetValueOrDefault("calc")?.ParseInt() ?? 0;
        }
    }
}
