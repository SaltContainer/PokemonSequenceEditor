using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ClusterAnimeRotate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ClusterAnimeRotate;
        public override string Name => "ClusterAnimeRotate";
        public override string Color => "orange";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		public int Frame1 { get; set; }
		public Vector3 Rotate1 { get; set; }
		public int Frame2 { get; set; }
		public Vector3 Rotate2 { get; set; }
		public int Frame3 { get; set; }
		public Vector3 Rotate3 { get; set; }
		public int Frame4 { get; set; }
		public Vector3 Rotate4 { get; set; }
		public int Frame5 { get; set; }
		public Vector3 Rotate5 { get; set; }

        public ClusterAnimeRotate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Frame1 = bdspCommand.Macro.GetValue("frame1")?.ParseInt() ?? -1;
            Rotate1 = bdspCommand.Macro.GetValue("rotate1")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame2 = bdspCommand.Macro.GetValue("frame2")?.ParseInt() ?? -1;
            Rotate2 = bdspCommand.Macro.GetValue("rotate2")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame3 = bdspCommand.Macro.GetValue("frame3")?.ParseInt() ?? -1;
            Rotate3 = bdspCommand.Macro.GetValue("rotate3")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame4 = bdspCommand.Macro.GetValue("frame4")?.ParseInt() ?? -1;
            Rotate4 = bdspCommand.Macro.GetValue("rotate4")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Frame5 = bdspCommand.Macro.GetValue("frame5")?.ParseInt() ?? -1;
            Rotate5 = bdspCommand.Macro.GetValue("rotate5")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
