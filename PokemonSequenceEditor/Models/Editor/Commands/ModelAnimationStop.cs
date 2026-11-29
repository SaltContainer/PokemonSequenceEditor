using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelAnimationStop : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelAnimationStop;
        public override string Name => "ModelAnimationStop";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("slot")]
		public int Slot { get; set; }

        public ModelAnimationStop(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Slot = values.GetValueOrDefault("slot")?.ParseInt() ?? 0;
        }
    }
}
