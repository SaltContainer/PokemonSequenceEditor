using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffFogSet : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffFogSet;
        public override string Name => "EffFogSet";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("mode")]
		public SEQ_DEF_FOG_MODE Mode { get; set; }
		[CommandValueName("nearLen")]
		public float NearLen { get; set; }
		[CommandValueName("maxLen")]
		public float MaxLen { get; set; }
		[CommandValueName("strength")]
		public float Strength { get; set; }
		[CommandValueName("colorScale")]
		public Vector3 ColorScale { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("subCamera")]
		public bool SubCamera { get; set; }

        public EffFogSet(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Mode = (SEQ_DEF_FOG_MODE?)bdspCommand.Macro.GetValue("mode")?.ParseInt() ?? 0;
            NearLen = bdspCommand.Macro.GetValue("nearLen")?.ParseFloat() ?? 32.0f;
            MaxLen = bdspCommand.Macro.GetValue("maxLen")?.ParseFloat() ?? 6000.0f;
            Strength = bdspCommand.Macro.GetValue("strength")?.ParseFloat() ?? 1.0f;
            ColorScale = bdspCommand.Macro.GetValue("colorScale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
