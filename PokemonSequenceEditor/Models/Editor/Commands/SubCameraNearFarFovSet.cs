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

        public SubCameraNearFarFovSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Near = bdspCommand.Macro.GetValue("near")?.ParseFloat() ?? 0.0f;
            Far = bdspCommand.Macro.GetValue("far")?.ParseFloat() ?? 0.0f;
            Fov = bdspCommand.Macro.GetValue("fov")?.ParseFloat() ?? 0.0f;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
        }
    }
}
