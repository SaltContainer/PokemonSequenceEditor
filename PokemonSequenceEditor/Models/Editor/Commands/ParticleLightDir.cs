using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using System.Numerics;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleLightDir : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleLightDir;
        public override string Name => "ParticleLightDir";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("reset")]
		public bool Reset { get; set; }
		[CommandValueName("dir")]
		public Vector3 Dir { get; set; }
		[CommandValueName("flip")]
		public bool Flip { get; set; }
		[CommandValueName("flipTrg")]
		public SEQ_DEF_POS FlipTrg { get; set; }

        public ParticleLightDir(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            Reset = bdspCommand.Macro.GetValue("reset")?.ParseBool() ?? false;
            Dir = bdspCommand.Macro.GetValue("dir")?.ParseVector3() ?? new Vector3(0.0f, 0.0f, 0.0f);
            Flip = bdspCommand.Macro.GetValue("flip")?.ParseBool() ?? false;
            FlipTrg = (SEQ_DEF_POS?)bdspCommand.Macro.GetValue("flipTrg")?.ParseInt() ?? SEQ_DEF_POS.SEQ_DEF_POS_DEF;
        }
    }
}
