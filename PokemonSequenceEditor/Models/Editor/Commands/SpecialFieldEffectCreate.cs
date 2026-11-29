using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class SpecialFieldEffectCreate : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.SpecialFieldEffectCreate;
        public override string Name => "SpecialFieldEffectCreate";
        public override string Color => "purple";
        public override string Type => "one_frame";
        public override string PreFunc => "PreloadGroundParticle";

		[CommandValueName("wazaType")]
		public SEQ_DEF_FWAZA_TYPE WazaType { get; set; }
		[CommandValueName("ofs")]
		public Vector3 Ofs { get; set; }

        public SpecialFieldEffectCreate(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            WazaType = (SEQ_DEF_FWAZA_TYPE?)bdspCommand.Macro.GetValue("type")?.ParseInt() ?? 0;
            Ofs = bdspCommand.Macro.GetValue("ofs")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
        }
    }
}
