using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SubCameraAnimationDoubleIntro : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SubCameraAnimationDoubleIntro;
        public override string Name => "SubCameraAnimationDoubleIntro";
        public override string Color => "yellow";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("envfile")]
		public string Envfile { get; set; }
		[CommandValueName("motfileA")]
		public string MotfileA { get; set; }
		[CommandValueName("motfileB")]
		public string MotfileB { get; set; }
		[CommandValueName("motfileC")]
		public string MotfileC { get; set; }
		[CommandValueName("trgA")]
		public SEQ_DEF_POS TrgA { get; set; }
		[CommandValueName("trgB")]
		public SEQ_DEF_POS TrgB { get; set; }
		[CommandValueName("node")]
		public SEQ_DEF_NODE Node { get; set; }
		[CommandValueName("pos")]
		public Vector3 Pos { get; set; }
		[CommandValueName("isFlip")]
		public bool IsFlip { get; set; }
		[CommandValueName("isRot")]
		public bool IsRot { get; set; }
		[CommandValueName("forceUpdate")]
		public bool ForceUpdate { get; set; }

        public SubCameraAnimationDoubleIntro(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Envfile = values.GetValueOrDefault("envfile")?.ParseString() ?? string.Empty;
            MotfileA = values.GetValueOrDefault("motfileA")?.ParseString() ?? string.Empty;
            MotfileB = values.GetValueOrDefault("motfileB")?.ParseString() ?? string.Empty;
            MotfileC = values.GetValueOrDefault("motfileC")?.ParseString() ?? string.Empty;
            TrgA = (SEQ_DEF_POS?)values.GetValueOrDefault("trgA")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            TrgB = (SEQ_DEF_POS?)values.GetValueOrDefault("trgB")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
            Node = (SEQ_DEF_NODE?)values.GetValueOrDefault("node")?.ParseInt() ?? 0;
            Pos = values.GetValueOrDefault("pos")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            IsFlip = values.GetValueOrDefault("isFlip")?.ParseBool() ?? true;
            IsRot = values.GetValueOrDefault("isRot")?.ParseBool() ?? true;
            ForceUpdate = values.GetValueOrDefault("forceUpdate")?.ParseBool() ?? false;
        }
    }
}
