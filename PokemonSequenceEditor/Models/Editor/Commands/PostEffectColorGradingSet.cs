using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class PostEffectColorGradingSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.PostEffectColorGradingSet;
        public override string Name => "PostEffectColorGradingSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("texture")]
		public string Texture { get; set; }
		[CommandValueName("influence")]
		public float Influence { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public PostEffectColorGradingSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Texture = bdspCommand.Macro.GetValue("texture")?.ParseString() ?? string.Empty;
            Influence = bdspCommand.Macro.GetValue("influence")?.ParseFloat() ?? 1.0f;
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
