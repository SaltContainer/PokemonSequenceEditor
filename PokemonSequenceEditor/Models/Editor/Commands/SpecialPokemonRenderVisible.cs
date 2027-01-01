using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Enums;
using System.ComponentModel;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    [ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
    [CommandMetadata(SequenceFileType.BDSP_WITH_ARRAY, (long)BDSPCommandNo.SpecialPokemonRenderVisible)]
    [CommandMetadata(SequenceFileType.BDSP_NO_ARRAY, (long)BDSPCommandNo.SpecialPokemonRenderVisible)]
    [CommandMetadata(SequenceFileType.SESD_SWSH, (long)SwShCommandNo.SpecialPokemonRenderVisible)]
    public class SpecialPokemonRenderVisible : EditorSequenceFileCommand
    {
        public override BDSPCommandNo CommandNo => BDSPCommandNo.SpecialPokemonRenderVisible;
        public override string Name => "SpecialPokemonRenderVisible";
        public override string Color => "purple";
        public override string Type => "";
        public override string PreFunc => "";

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("trgRender")]
        [DefaultValue(0)]
		public SEQ_DEF_RENDERER_TYPE TrgRender { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("trgPoke")]
        [DefaultValue(SEQ_DEF_POS.SEQ_DEF_POS_DEF)]
		public SEQ_DEF_POS TrgPoke { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("model")]
        [DefaultValue(false)]
		public bool Model { get; set; }

		[ValidForFileType([SequenceFileType.BDSP_WITH_ARRAY, SequenceFileType.BDSP_NO_ARRAY, SequenceFileType.SESD_SWSH])]
        [CommandValueName("shadow")]
        [DefaultValue(false)]
		public bool Shadow { get; set; }

        public SpecialPokemonRenderVisible(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID, values, type) {}
    }
}
