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

        public DispEffectSpEnvironmentPokemonColorSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
            PokeLightColor = values.GetValueOrDefault("pokeLightColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            PokeLightIntensity = values.GetValueOrDefault("pokeLightIntensity")?.ParseFloat() ?? 1.2f;
            PokeReflectorColor = values.GetValueOrDefault("pokeReflectorColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
