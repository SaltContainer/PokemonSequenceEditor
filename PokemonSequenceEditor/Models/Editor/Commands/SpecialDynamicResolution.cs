using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialDynamicResolution : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDynamicResolution;
        public override string Name => "SpecialDynamicResolution";
        public override string Color => "purple";
        public override string Type => string.Empty;
        public override string PreFunc => string.Empty;

        [CommandValueName("enable")]
		public bool Enable { get; set; }

        public SpecialDynamicResolution(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? true;
        }
    }
}
