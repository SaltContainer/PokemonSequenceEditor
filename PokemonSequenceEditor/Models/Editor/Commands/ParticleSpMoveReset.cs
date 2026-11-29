using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class ParticleSpMoveReset : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.ParticleSpMoveReset;
        public override string Name => "ParticleSpMoveReset";
        public override string Color => "green";
        public override string Type => "";
        public override string PreFunc => "";


        public ParticleSpMoveReset(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
