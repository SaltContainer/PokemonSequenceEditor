using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffBackGroundLightColor : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffBackGroundLightColor;
        public override string Name => "EffBackGroundLightColor";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("reset")]
		public bool Reset { get; set; }
		[CommandValueName("col")]
		public Vector3 Col { get; set; }

        public EffBackGroundLightColor(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
            Reset = values.GetValueOrDefault("reset")?.ParseBool() ?? false;
            Col = values.GetValueOrDefault("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
