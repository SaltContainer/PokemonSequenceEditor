using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleMovePosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleMovePosition;
        public override string Name => "ParticleMovePosition";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("isRotPos")]
		public bool IsRotPos { get; set; }
		[CommandValueName("move")]
		public SEQ_DEF_MOVETYPE Move { get; set; }
		[CommandValueName("enableElem")]
		public bool[] EnableElem { get; set; }

        public ParticleMovePosition(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            IsRotPos = values.GetValueOrDefault("isRotPos")?.ParseBool() ?? false;
            Move = (SEQ_DEF_MOVETYPE?)values.GetValueOrDefault("move")?.ParseInt() ?? 0;
            EnableElem = values.GetValueOrDefault("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
