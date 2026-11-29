using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialPokemonRenderVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialPokemonRenderVisible;
        public override string Name => "SpecialPokemonRenderVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("trgPoke")]
		public SEQ_DEF_POS TrgPoke { get; set; }
		[CommandValueName("model")]
		public bool Model { get; set; }
		[CommandValueName("shadow")]
		public bool Shadow { get; set; }

        public SpecialPokemonRenderVisible(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)values.GetValueOrDefault("trgRender")?.ParseInt() ?? 0;
            TrgPoke = (SEQ_DEF_POS?)values.GetValueOrDefault("trgPoke")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Model = values.GetValueOrDefault("model")?.ParseBool() ?? false;
            Shadow = values.GetValueOrDefault("shadow")?.ParseBool() ?? false;
        }
    }
}
