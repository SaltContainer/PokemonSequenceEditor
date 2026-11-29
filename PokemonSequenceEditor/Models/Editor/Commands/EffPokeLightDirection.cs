using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffPokeLightDirection : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffPokeLightDirection;
        public override string Name => "EffPokeLightDirection";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("lightType")]
		public LIGHT_TYPE LightType { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("dir")]
		public Vector3 Dir { get; set; }

        public EffPokeLightDirection(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            LightType = (LIGHT_TYPE?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            Trg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Dir = bdspCommand.Macro.GetValue("dir")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
