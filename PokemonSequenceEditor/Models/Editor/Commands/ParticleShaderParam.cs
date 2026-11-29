using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleShaderParam : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleShaderParam;
        public override string Name => "ParticleShaderParam";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("reset")]
		public bool Reset { get; set; }
		[CommandValueName("col")]
		public Vector3 Col { get; set; }
		[CommandValueName("alpha")]
		public float Alpha { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public ParticleShaderParam(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Reset = values.GetValueOrDefault("reset")?.ParseBool() ?? false;
            Col = values.GetValueOrDefault("col")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Alpha = values.GetValueOrDefault("alpha")?.ParseFloat() ?? 1.0f;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
