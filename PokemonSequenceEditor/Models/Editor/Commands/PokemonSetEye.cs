using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PokemonSetEye : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PokemonSetEye;
        public override string Name => "PokemonSetEye";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("effectType")]
		public SEQ_DEF_GPOKE_EFFECT EffectType { get; set; }
		[CommandValueName("pokeGroup")]
		public bool PokeGroup { get; set; }

        public PokemonSetEye(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            EffectType = (SEQ_DEF_GPOKE_EFFECT?)values.GetValueOrDefault("type")?.ParseInt() ?? 0;
            PokeGroup = values.GetValueOrDefault("pokeGroup")?.ParseBool() ?? false;
        }
    }
}
