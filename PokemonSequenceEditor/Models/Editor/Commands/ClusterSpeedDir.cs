using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterSpeedDir : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterSpeedDir;
        public override string Name => "ClusterSpeedDir";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("rot")]
		public Vector3 Rot { get; set; }
		[CommandValueName("rotRand")]
		public int RotRand { get; set; }
		[CommandValueName("spd")]
		public float Spd { get; set; }
		[CommandValueName("acc")]
		public float Acc { get; set; }

        public ClusterSpeedDir(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Rot = bdspCommand.Macro.GetValue("rot")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            RotRand = bdspCommand.Macro.GetValue("rotRand")?.ParseInt() ?? -1;
            Spd = bdspCommand.Macro.GetValue("spd")?.ParseFloat() ?? 0.0f;
            Acc = bdspCommand.Macro.GetValue("acc")?.ParseFloat() ?? 1.0f;
        }
    }
}
