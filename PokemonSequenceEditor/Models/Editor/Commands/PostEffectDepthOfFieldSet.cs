using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PostEffectDepthOfFieldSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PostEffectDepthOfFieldSet;
        public override string Name => "PostEffectDepthOfFieldSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public float FarDepth { get; set; }
		public float FocalLength { get; set; }
		public float Distance { get; set; }
		public float Blurry { get; set; }
		public SEQ_DEF_MOVETYPE Move { get; set; }
		public bool IsReset { get; set; }

        public PostEffectDepthOfFieldSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            FarDepth = bdspCommand.Macro.GetValue("farDepth")?.ParseFloat() ?? 30.0f;
            FocalLength = bdspCommand.Macro.GetValue("focalLength")?.ParseFloat() ?? 5.0f;
            Distance = bdspCommand.Macro.GetValue("distance")?.ParseFloat() ?? 0.0f;
            Blurry = bdspCommand.Macro.GetValue("blurry")?.ParseFloat() ?? 0.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
        }
    }
}
