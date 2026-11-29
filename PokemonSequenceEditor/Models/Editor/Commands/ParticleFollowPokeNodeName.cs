using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleFollowPokeNodeName : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleFollowPokeNodeName;
        public override string Name => "ParticleFollowPokeNodeName";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isEnable")]
		public bool IsEnable { get; set; }
		[CommandValueName("pos")]
		public SEQ_DEF_POS Pos { get; set; }
		[CommandValueName("node")]
		public string Node { get; set; }
		[CommandValueName("posOfs")]
		public Vector3 PosOfs { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("isScl")]
		public bool IsScl { get; set; }
		[CommandValueName("isAnimRot")]
		public bool IsAnimRot { get; set; }

        public ParticleFollowPokeNodeName(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsEnable = values.GetValueOrDefault("isEnable")?.ParseBool() ?? true;
            Pos = (SEQ_DEF_POS?)values.GetValueOrDefault("pos")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = values.GetValueOrDefault("node")?.ParseString() ?? string.Empty;
            PosOfs = values.GetValueOrDefault("posOfs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? false;
            IsScl = values.GetValueOrDefault("isScl")?.ParseBool() ?? false;
            IsAnimRot = values.GetValueOrDefault("isAnimRot")?.ParseBool() ?? false;
        }
    }
}
