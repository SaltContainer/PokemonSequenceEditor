using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class EffSpBackColFlg : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.EffSpBackColFlg;
        public override string Name => "EffSpBackColFlg";
        public override string Color => "lightgreen";
        public override string Type => "";
        public override string PreFunc => "";

		public bool Visible { get; set; }
		public Vector3 Col { get; set; }
		public float Alpha { get; set; }
		public bool SubCamera { get; set; }

        public EffSpBackColFlg(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Visible = bdspCommand.Macro.GetValue("visible")?.ParseBool() ?? true;
            Col = bdspCommand.Macro.GetValue("col")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Alpha = bdspCommand.Macro.GetValue("alpha")?.ParseFloat() ?? 0.0f;
            SubCamera = bdspCommand.Macro.GetValue("subCamera")?.ParseBool() ?? false;
        }
    }
}
