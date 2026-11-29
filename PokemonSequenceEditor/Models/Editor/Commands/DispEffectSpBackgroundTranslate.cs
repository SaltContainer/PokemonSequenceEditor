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

        public DispEffectSpBackgroundTranslate(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            IsReset = values.GetValueOrDefault("isReset")?.ParseBool() ?? false;
            Position = values.GetValueOrDefault("position")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Rotation = values.GetValueOrDefault("rotation")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Scale = values.GetValueOrDefault("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
