using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class Sound3DFollowPoke : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.Sound3DFollowPoke;
        public override string Name => "Sound3DFollowPoke";
        public override string Color => "blue";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public bool IsEnable { get; set; }
		public SEQ_DEF_POS Pos { get; set; }
		public SEQ_DEF_NODE Node { get; set; }
		public Vector3 PosOfs { get; set; }
		public bool IsRot { get; set; }
		public bool IsScl { get; set; }

        public Sound3DFollowPoke(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsEnable = bdspCommand.Macro.GetValue("isEnable")?.ParseBool() ?? true;
            Pos = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("pos")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)bdspCommand.Macro.GetValue("node")?.ParseInt() ?? 0;
            PosOfs = bdspCommand.Macro.GetValue("posOfs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsRot = bdspCommand.Macro.GetValue("isRot")?.ParseBool() ?? false;
            IsScl = bdspCommand.Macro.GetValue("isScl")?.ParseBool() ?? false;
        }
    }
}
