using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetAnimation : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetAnimation;
        public override string Name => "ModelSetAnimation";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("file")]
		public string File { get; set; }
		[CommandValueName("loop")]
		public bool Loop { get; set; }
		[CommandValueName("slot")]
		public int Slot { get; set; }

        public ModelSetAnimation(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            File = values.GetValueOrDefault("file")?.ParseString() ?? string.Empty;
            Loop = values.GetValueOrDefault("loop")?.ParseBool() ?? false;
            Slot = values.GetValueOrDefault("slot")?.ParseInt() ?? 0;
        }
    }
}
