using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispEffectSpEnvironmentPokemonColorSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispEffectSpEnvironmentPokemonColorSet;
        public override string Name => "DispEffectSpEnvironmentPokemonColorSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isReset")]
		public bool IsReset { get; set; }
		[CommandValueName("pokeLightColor")]
		public Vector3 PokeLightColor { get; set; }
		[CommandValueName("pokeLightIntensity")]
		public float PokeLightIntensity { get; set; }
		[CommandValueName("pokeReflectorColor")]
		public Vector3 PokeReflectorColor { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DispEffectSpEnvironmentPokemonColorSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
            PokeLightColor = bdspCommand.Macro.GetValue("pokeLightColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            PokeLightIntensity = bdspCommand.Macro.GetValue("pokeLightIntensity")?.ParseFloat() ?? 1.2f;
            PokeReflectorColor = bdspCommand.Macro.GetValue("pokeReflectorColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
