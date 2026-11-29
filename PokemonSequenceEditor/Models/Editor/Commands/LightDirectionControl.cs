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

        public LightDirectionControl(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            LightType = (LIGHT_TYPE?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            TrgSide = (SEQ_DEF_LIGHT_TRG_SIDE?)values.GetValueOrDefault("trgSide")?.ParseInt() ?? 0;
            Poke = values.GetValueOrDefault("poke")?.ParseBool() ?? false;
            Gpoke = values.GetValueOrDefault("gpoke")?.ParseBool() ?? false;
            Trainer = values.GetValueOrDefault("trainer")?.ParseBool() ?? false;
            Background = values.GetValueOrDefault("background")?.ParseBool() ?? false;
            Shadow = values.GetValueOrDefault("shadow")?.ParseBool() ?? false;
            Dir = values.GetValueOrDefault("dir")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Flip = values.GetValueOrDefault("flip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)values.GetValueOrDefault("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
        }
    }
}
