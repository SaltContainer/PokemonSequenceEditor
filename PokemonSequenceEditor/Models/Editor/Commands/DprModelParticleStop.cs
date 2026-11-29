using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprModelParticleStop : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprModelParticleStop;
        public override string Name => "DprModelParticleStop";
        public override string Color => "pink";
        public override string Type => "one_frame";
        public override string PreFunc => "";

		[CommandValueName("particleIndex")]
		public int ParticleIndex { get; set; }

        public DprModelParticleStop(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            ParticleIndex = bdspCommand.Macro.GetValue("particleIndex")?.ParseInt() ?? 0;
        }
    }
}
