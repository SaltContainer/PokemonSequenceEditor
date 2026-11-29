using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprTrainerScale : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprTrainerScale;
        public override string Name => "DprTrainerScale";
        public override string Color => "lightyellow";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("trg")]
		public SEQ_DEF_TRAINER_ADD Trg { get; set; }
		[CommandValueName("scale")]
		public Vector3 Scale { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }

        public DprTrainerScale(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Trg = (SEQ_DEF_TRAINER_ADD?)values.GetValueOrDefault("trg")?.ParseInt() ?? 0;
            Scale = values.GetValueOrDefault("scale")?.ParseVector3() ?? new Vector3(1.0f, 1.0f, 1.0f);
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
        }
    }
}
