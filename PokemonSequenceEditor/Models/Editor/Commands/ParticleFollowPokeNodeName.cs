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

        public ParticleFollowPokeNodeName(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Pos = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("pos")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = bdspCommand.Macro.GetValue("node")?.ParseString() ?? string.Empty;
            PosOfs = bdspCommand.Macro.GetValue("posOfs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? false;
            IsAnimRot = bdspCommand.Macro.GetValue("isAnimRot")?.ParseBool() ?? false;
        }
    }
}
