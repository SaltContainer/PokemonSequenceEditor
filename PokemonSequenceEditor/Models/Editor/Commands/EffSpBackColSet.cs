using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffSpBackColSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffSpBackColSet;
        public override string Name => "EffSpBackColSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("col")]
		public Vector3 Col { get; set; }
		[CommandValueName("alpha")]
		public float Alpha { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffSpBackColSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Col = bdspCommand.Macro.GetValue("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = bdspCommand.Macro.GetValue("alpha")?.ParseFloat() ?? 0.0f;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
