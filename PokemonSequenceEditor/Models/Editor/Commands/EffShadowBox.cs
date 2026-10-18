using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffShadowBox : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffShadowBox;
        public override string Name => "EffShadowBox";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 MinVec { get; set; }
		public Vector3 MaxVec { get; set; }
		public bool Rerative { get; set; }

        public EffShadowBox(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MinVec = bdspCommand.Macro.GetValue("minVec")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            MaxVec = bdspCommand.Macro.GetValue("maxVec")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rerative = bdspCommand.Macro.GetValue("rerative")?.ParseBool() ?? true;
        }
    }
}
