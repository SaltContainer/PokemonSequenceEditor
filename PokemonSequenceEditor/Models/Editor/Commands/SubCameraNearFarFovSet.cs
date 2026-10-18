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

		public float Near { get; set; }
		public float Far { get; set; }
		public float Fov { get; set; }
		public bool[] EnableElem { get; set; }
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
