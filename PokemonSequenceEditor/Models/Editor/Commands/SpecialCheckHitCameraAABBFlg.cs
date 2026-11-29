using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialCheckHitCameraAABBFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialCheckHitCameraAABBFlg;
        public override string Name => "SpecialCheckHitCameraAABBFlg";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("poke")]
		public bool Poke { get; set; }
		[CommandValueName("tra")]
		public bool Tra { get; set; }

        public SpecialCheckHitCameraAABBFlg(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Poke = values.GetValueOrDefault("poke")?.ParseBool() ?? true;
            Tra = values.GetValueOrDefault("tra")?.ParseBool() ?? true;
        }
    }
}
