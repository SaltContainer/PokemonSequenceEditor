namespace PokemonSequenceEditor.Models.BDSP
{
    public class ArraySequenceFileGroup
    {
        public string Name { get; set; }
        public int GrpNo { get; set; }
        public int IsOpen { get; set; }
        public int GrpDebug { get; set; }
        public byte BgColR { get; set; }
        public byte BgColG { get; set; }
        public byte BgColB { get; set; }

        public byte ColR { get; set; }
        public byte ColG { get; set; }
        public byte ColB { get; set; }
        public string GrpOption { get; set; }

        public ArrayContainer<SequenceFileGroupOption> GroupOption { get; set; }
        public ArrayContainer<ArraySequenceFileCommand> Commands { get; set; }
    }
}
