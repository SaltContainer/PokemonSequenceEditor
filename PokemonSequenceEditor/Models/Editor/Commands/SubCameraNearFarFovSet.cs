using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraNearFarFovSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraNearFarFovSet;
        public override string Name => "SubCameraNearFarFovSet";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("near")]
		public float Near { get; set; }
		[CommandValueName("far")]
		public float Far { get; set; }
		[CommandValueName("fov")]
		public float Fov { get; set; }
		[CommandValueName("enableElem")]
		public bool[] EnableElem { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }

        public SubCameraNearFarFovSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Near = values.GetValueOrDefault("near")?.ParseFloat() ?? 0.0f;
            Far = values.GetValueOrDefault("far")?.ParseFloat() ?? 0.0f;
            Fov = values.GetValueOrDefault("fov")?.ParseFloat() ?? 0.0f;
            EnableElem = values.GetValueOrDefault("enableElem")?.ParseBoolArray() ?? [true, true, true];
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
        }
    }
}
