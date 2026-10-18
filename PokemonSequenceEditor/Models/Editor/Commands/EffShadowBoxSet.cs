using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffShadowBoxSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffShadowBoxSet;
        public override string Name => "EffShadowBoxSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public Vector3 MinVec { get; set; }
		public Vector3 MaxVec { get; set; }
		public bool SubCamera { get; set; }
		public bool IsReset { get; set; }
		public bool Rerative { get; set; }

        public EffShadowBoxSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            MinVec = bdspCommand.Macro.GetValue("minVec")?.ParseVector3() ?? new Vector3(-5000.0f, -1000.0f, -5000.0f);
            MaxVec = bdspCommand.Macro.GetValue("maxVec")?.ParseVector3() ?? new Vector3(5000.0f, 1000.0f, 5000.0f);
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
            Rerative = bdspCommand.Macro.GetValue("rerative")?.ParseBool() ?? false;
        }
    }
}
