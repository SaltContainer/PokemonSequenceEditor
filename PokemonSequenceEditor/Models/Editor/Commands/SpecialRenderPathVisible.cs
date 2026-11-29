using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialRenderPathVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialRenderPathVisible;
        public override string Name => "SpecialRenderPathVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("shadowPath")]
		public bool ShadowPath { get; set; }
		[CommandValueName("yedis")]
		public bool Yedis { get; set; }
		[CommandValueName("zprePath")]
		public bool ZprePath { get; set; }

        public SpecialRenderPathVisible(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)values.GetValueOrDefault("trgRender")?.ParseInt() ?? 0;
            ShadowPath = values.GetValueOrDefault("shadowPath")?.ParseBool() ?? false;
            Yedis = values.GetValueOrDefault("yedis")?.ParseBool() ?? false;
            ZprePath = values.GetValueOrDefault("zprePath")?.ParseBool() ?? false;
        }
    }
}
