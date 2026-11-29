using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleDelete : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleDelete;
        public override string Name => "ParticleDelete";
        public override string Color => "green";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("deleteType")]
		public SEQ_DEF_PARTICLE_DELETE DeleteType { get; set; }

        public ParticleDelete(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            DeleteType = (SEQ_DEF_PARTICLE_DELETE?)bdspCommand.Macro.GetValue("deleteType")?.ParseInt() ?? 0;
        }
    }
}
