using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class GPokemonSetLookAtPosition : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.GPokemonSetLookAtPosition;
        public override string Name => "GPokemonSetLookAtPosition";
        public override string Color => "red";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("enable")]
		public bool Enable { get; set; }
		[CommandValueName("trg")]
		public SEQ_DEF_POS Trg { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("relative")]
		public bool Relative { get; set; }
		[CommandValueName("isRotPos")]
		public bool IsRotPos { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("enableElem")]
		public bool[] EnableElem { get; set; }

        public GPokemonSetLookAtPosition(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Enable = values.GetValueOrDefault("enable")?.ParseBool() ?? false;
            Trg = (SEQ_DEF_POS?)values.GetValueOrDefault("trg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Relative = values.GetValueOrDefault("relative")?.ParseBool() ?? false;
            IsRotPos = values.GetValueOrDefault("isRotPos")?.ParseBool() ?? false;
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? false;
            EnableElem = values.GetValueOrDefault("enableElem")?.ParseBoolArray() ?? [true, true, true];
        }
    }
}
