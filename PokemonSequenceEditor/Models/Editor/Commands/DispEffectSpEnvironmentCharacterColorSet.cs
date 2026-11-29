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

        public DispEffectSpEnvironmentCharacterColorSet(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
            CharacterLightColor = values.GetValueOrDefault("characterLightColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            CharacterLightIntensity = values.GetValueOrDefault("characterLightIntensity")?.ParseFloat() ?? 1.2f;
            CharacterReflectorColor = values.GetValueOrDefault("characterReflectorColor")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
