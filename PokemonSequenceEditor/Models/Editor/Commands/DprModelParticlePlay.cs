using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class DprModelParticlePlay : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.DprModelParticlePlay;
        public override string Name => "DprModelParticlePlay";
        public override string Color => "pink";
        public override string Type => "";
        public override string PreFunc => "";

		[CommandValueName("particleIndex")]
		public int ParticleIndex { get; set; }

        public DprModelParticlePlay(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
            ParticleIndex = bdspCommand.Macro.GetValue("particleIndex")?.ParseInt() ?? 0;
        }
    }
}
