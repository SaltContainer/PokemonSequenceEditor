using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffSpFadeIn : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffSpFadeIn;
        public override string Name => "EffSpFadeIn";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("col")]
		public Vector3 Col { get; set; }
		[CommandValueName("alpha")]
		public float Alpha { get; set; }
		[CommandValueName("fadeType")]
		public FADE_TYPE FadeType { get; set; }

        public EffSpFadeIn(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Col = bdspCommand.Macro.GetValue("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = bdspCommand.Macro.GetValue("alpha")?.ParseFloat() ?? 255.0f;
            FadeType = (FADE_TYPE?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
        }
    }
}
