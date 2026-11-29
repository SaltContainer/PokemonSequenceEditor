using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispEffectSpEnvironmentCharacterColorSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispEffectSpEnvironmentCharacterColorSet;
        public override string Name => "DispEffectSpEnvironmentCharacterColorSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isReset")]
		public bool IsReset { get; set; }
		[CommandValueName("characterLightColor")]
		public Vector3 CharacterLightColor { get; set; }
		[CommandValueName("characterLightIntensity")]
		public float CharacterLightIntensity { get; set; }
		[CommandValueName("characterReflectorColor")]
		public Vector3 CharacterReflectorColor { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DispEffectSpEnvironmentCharacterColorSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
            CharacterLightColor = bdspCommand.Macro.GetValue("characterLightColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            CharacterLightIntensity = bdspCommand.Macro.GetValue("characterLightIntensity")?.ParseFloat() ?? 1.2f;
            CharacterReflectorColor = bdspCommand.Macro.GetValue("characterReflectorColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
