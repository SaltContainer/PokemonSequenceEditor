using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Models.Unity;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class SequenceFileMacro
    {
        public BDSPCommandNo CommandNo { get; set; }
        public string Name { get; set; }
        public List<SequenceFileValue> Values { get; set; }
        public UnityFileReference CamFile { get; set; }

        public SequenceFileValue GetValue(string key)
        {
            return Values.Find(x => x.Name == key);
        }
    }
}
