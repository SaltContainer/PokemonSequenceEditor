using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelBelugaSound : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelBelugaSound;
        public override string Name => "LabelBelugaSound";
        public override string Color => "blue";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelBelugaSound(SequenceFileCommand bdspCommand) : base(bdspCommand)
        {
        }
    }
}
