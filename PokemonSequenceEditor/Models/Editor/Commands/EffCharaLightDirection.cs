using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffCharaLightDirection : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffCharaLightDirection;
        public override string Name => "EffCharaLightDirection";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public bool Reset { get; set; }
		public Vector3 Dir { get; set; }
		public bool Flip { get; set; }
		public SEQ_DEF_POS FlipTrg { get; set; }

        public EffCharaLightDirection(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Reset = bdspCommand.Macro.GetValue("reset")?.ParseBool() ?? false;
            Dir = bdspCommand.Macro.GetValue("dir")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Flip = bdspCommand.Macro.GetValue("flip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
        }
    }
}
