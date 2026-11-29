using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DispEffectSpBackgroundTranslate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DispEffectSpBackgroundTranslate;
        public override string Name => "DispEffectSpBackgroundTranslate";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("isReset")]
		public bool IsReset { get; set; }
		[CommandValueName("position")]
		public Vector3 Position { get; set; }
		[CommandValueName("rotation")]
		public Vector3 Rotation { get; set; }
		[CommandValueName("scale")]
		public Vector3 Scale { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DispEffectSpBackgroundTranslate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            IsReset = bdspCommand.Macro.GetValue("isReset")?.ParseBool() ?? false;
            Position = bdspCommand.Macro.GetValue("position")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rotation = bdspCommand.Macro.GetValue("rotation")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Scale = bdspCommand.Macro.GetValue("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)bdspCommand.Macro.GetValue("move")?.ParseInt() ?? 0;
        }
    }
}
