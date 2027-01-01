using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Models.Unity;

namespace PokemonSequenceEditor.Models.BDSP
{
    public class ArraySequenceFileMacro
    {
        public BDSPCommandNo CommandNo { get; set; }
        public string Name { get; set; }
        public ArrayContainer<ArraySequenceFileValue> Values { get; set; }
        public UnityFileReference CamFile { get; set; }

        public ArraySequenceFileValue GetValue(string key)
        {
            return Values.Array.Find(x => x.Name == key);
        }
    }
}
