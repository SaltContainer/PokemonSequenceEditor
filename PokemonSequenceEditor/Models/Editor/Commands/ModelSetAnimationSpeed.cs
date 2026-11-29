using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetAnimationSpeed : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetAnimationSpeed;
        public override string Name => "ModelSetAnimationSpeed";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("speed")]
		public float Speed { get; set; }
		[CommandValueName("slot")]
		public int Slot { get; set; }

        public ModelSetAnimationSpeed(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Speed = values.GetValueOrDefault("speed")?.ParseFloat() ?? 0.0f;
            Slot = values.GetValueOrDefault("slot")?.ParseInt() ?? 0;
        }
    }
}
