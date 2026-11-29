using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialDeleteCamera : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialDeleteCamera;
        public override string Name => "SpecialDeleteCamera";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("envfile")]
		public string Envfile { get; set; }
		[CommandValueName("motfile")]
		public string Motfile { get; set; }

        public SpecialDeleteCamera(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Envfile = values.GetValueOrDefault("envfile")?.ParseString() ?? string.Empty;
            Motfile = values.GetValueOrDefault("motfile")?.ParseString() ?? string.Empty;
        }
    }
}
