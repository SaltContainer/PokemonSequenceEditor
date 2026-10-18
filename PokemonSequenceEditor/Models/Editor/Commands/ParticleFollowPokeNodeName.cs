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

		public bool IsEnable { get; set; }
		public SEQ_DEF_POS Pos { get; set; }
		public string Node { get; set; }
		public Vector3 PosOfs { get; set; }
		public bool IsRot { get; set; }
		public bool IsScl { get; set; }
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
