using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ContestCaptureScene : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ContestCaptureScene;
        public override string Name => "ContestCaptureScene";
        public override string Color => "orange";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("capturePersent")]
		public int CapturePersent { get; set; }

        public ContestCaptureScene(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            CapturePersent = values.GetValueOrDefault("capturePersent")?.ParseInt() ?? 0;
        }
    }
}
