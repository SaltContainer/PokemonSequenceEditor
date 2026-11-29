using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprCameraAnimation : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprCameraAnimation;
        public override string Name => "DprCameraAnimation";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadCameraAnimation";

		[CommandValueName("camFileValue")]
		public string CamFileValue { get; set; }

        public DprCameraAnimation(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            CamFileValue = values.GetValueOrDefault("camFile")?.ParseString() ?? string.Empty;
        }
    }
}
