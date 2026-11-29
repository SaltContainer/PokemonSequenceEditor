using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprDispTrainerReflection : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprDispTrainerReflection;
        public override string Name => "DprDispTrainerReflection";
        public override string Color => "lightgreen";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("isDisp")]
		public bool IsDisp { get; set; }

        public DprDispTrainerReflection(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsDisp = values.GetValueOrDefault("isDisp")?.ParseBool() ?? false;
        }
    }
}
