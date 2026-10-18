using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class CameraNearFarFovSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.CameraNearFarFovSet;
        public override string Name => "CameraNearFarFovSet";
        public override string Color => "yellow";
        public override string Type => "";
        public override string PreFunc => "";

		public float Near { get; set; }
		public float Far { get; set; }
		public float Fov { get; set; }
		public bool[] EnableElem { get; set; }
		public bool Relative { get; set; }

        public CameraNearFarFovSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Near = bdspCommand.Macro.GetValue("near")?.ParseFloat() ?? 0.0f;
            Far = bdspCommand.Macro.GetValue("far")?.ParseFloat() ?? 0.0f;
            Fov = bdspCommand.Macro.GetValue("fov")?.ParseFloat() ?? 0.0f;
            EnableElem = bdspCommand.Macro.GetValue("enableElem")?.ParseBoolArray() ?? [true, true, true];
            Relative = bdspCommand.Macro.GetValue("relative")?.ParseBool() ?? false;
        }
    }
}
