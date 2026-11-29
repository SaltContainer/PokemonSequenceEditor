using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialObjectRenderVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialObjectRenderVisible;
        public override string Name => "SpecialObjectRenderVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("background")]
		public bool Background { get; set; }
		[CommandValueName("fieldEff")]
		public bool FieldEff { get; set; }
		[CommandValueName("groundEff")]
		public bool GroundEff { get; set; }

        public SpecialObjectRenderVisible(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)values.GetValueOrDefault("trgRender")?.ParseInt() ?? 0;
            Background = values.GetValueOrDefault("background")?.ParseBool() ?? false;
            FieldEff = values.GetValueOrDefault("fieldEff")?.ParseBool() ?? false;
            GroundEff = values.GetValueOrDefault("groundEff")?.ParseBool() ?? false;
        }
    }
}
