using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;

namespace PokemonSequenceEditor.Models.Editor.Commands
{
    public class LabelPokemon : EditorSequenceFileCommand
    {
        public override CommandNo CommandNo => CommandNo.LabelPokemon;
        public override string Name => "LabelPokemon";
        public override string Color => "";
        public override string Type => "";
        public override string PreFunc => "";


        public LabelPokemon(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, CommandNo commandNo, Dictionary<string, BaseSequenceFileValue> values) : base(startFrame, endFrame, colR, colG, colB, comment, isActive, camFileFileID, camFilePathID)
        {
        }
    }
}
