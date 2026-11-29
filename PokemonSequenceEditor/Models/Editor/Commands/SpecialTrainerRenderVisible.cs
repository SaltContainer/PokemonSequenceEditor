using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialTrainerRenderVisible : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialTrainerRenderVisible;
        public override string Name => "SpecialTrainerRenderVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trgRender")]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }
		[CommandValueName("trgTra")]
		public SEQ_DEF_TRAINER_ADD TrgTra { get; set; }
		[CommandValueName("model")]
		public bool Model { get; set; }
		[CommandValueName("shadow")]
		public bool Shadow { get; set; }

        public SpecialTrainerRenderVisible(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            TrgRender = (SEQ_DEF_RENDERER_TYPE?)values.GetValueOrDefault("trgRender")?.ParseInt() ?? 0;
            TrgTra = (SEQ_DEF_TRAINER_ADD?)values.GetValueOrDefault("trgTra")?.ParseInt() ?? 0;
            Model = values.GetValueOrDefault("model")?.ParseBool() ?? false;
            Shadow = values.GetValueOrDefault("shadow")?.ParseBool() ?? false;
        }
    }
}
