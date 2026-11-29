using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonShaderCol : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonShaderCol;
        public override string Name => "PokemonShaderCol";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("start_col")]
		public Vector3 Start_col { get; set; }
		[CommandValueName("start_pow")]
		public float Start_pow { get; set; }
		[CommandValueName("end_col")]
		public Vector3 End_col { get; set; }
		[CommandValueName("end_pow")]
		public float End_pow { get; set; }

        public PokemonShaderCol(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Start_col = values.GetValueOrDefault("start_col")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Start_pow = values.GetValueOrDefault("start_pow")?.ParseFloat() ?? 0.0f;
            End_col = values.GetValueOrDefault("end_col")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            End_pow = values.GetValueOrDefault("end_pow")?.ParseFloat() ?? 0.0f;
        }
    }
}
