using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LightDirectionControl : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LightDirectionControl;
        public override string Name => "LightDirectionControl";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("lightType")]
		public LIGHT_TYPE LightType { get; set; }
		[CommandValueName("trgSide")]
		public SEQ_DEF_LIGHT_TRG_SIDE TrgSide { get; set; }
		[CommandValueName("poke")]
		public bool Poke { get; set; }
		[CommandValueName("gpoke")]
		public bool Gpoke { get; set; }
		[CommandValueName("trainer")]
		public bool Trainer { get; set; }
		[CommandValueName("background")]
		public bool Background { get; set; }
		[CommandValueName("shadow")]
		public bool Shadow { get; set; }
		[CommandValueName("dir")]
		public Vector3 Dir { get; set; }
		[CommandValueName("flip")]
		public bool Flip { get; set; }
		[CommandValueName("flipTrg")]
		public SEQ_DEF_POS FlipTrg { get; set; }

        public LightDirectionControl(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            LightType = (LIGHT_TYPE?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            TrgSide = (SEQ_DEF_LIGHT_TRG_SIDE?)bdspCommand.Macro.GetValue("trgSide")?.ParseInt() ?? 0;
            Poke = bdspCommand.Macro.GetValue("poke")?.ParseBool() ?? false;
            Gpoke = bdspCommand.Macro.GetValue("gpoke")?.ParseBool() ?? false;
            Trainer = bdspCommand.Macro.GetValue("trainer")?.ParseBool() ?? false;
            Background = bdspCommand.Macro.GetValue("background")?.ParseBool() ?? false;
            Shadow = bdspCommand.Macro.GetValue("shadow")?.ParseBool() ?? false;
            Dir = bdspCommand.Macro.GetValue("dir")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Flip = bdspCommand.Macro.GetValue("flip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
        }
    }
}
