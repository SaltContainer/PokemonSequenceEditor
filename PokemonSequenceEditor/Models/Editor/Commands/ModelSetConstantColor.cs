using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ModelSetConstantColor : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ModelSetConstantColor;
        public override string Name => "ModelSetConstantColor";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("matName")]
		public string MatName { get; set; }
		[CommandValueName("colNo")]
		public int ColNo { get; set; }
		[CommandValueName("col")]
		public Vector3 Col { get; set; }
		[CommandValueName("alpha")]
		public float Alpha { get; set; }

        public ModelSetConstantColor(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            MatName = values.GetValueOrDefault("matName")?.ParseString() ?? string.Empty;
            ColNo = values.GetValueOrDefault("colNo")?.ParseInt() ?? -1;
            Col = values.GetValueOrDefault("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = values.GetValueOrDefault("alpha")?.ParseFloat() ?? 1.0f;
        }
    }
}
