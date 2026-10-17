namespace PokemonSequenceEditor.Models.BDSP
{
    public class SequenceFileCommand
    {
        public int StartFrame { get; set; }
        public int EndFrame { get; set; }
        public byte ColR { get; set; }
        public byte ColG { get; set; }
        public byte ColB { get; set; }
        public string Comment { get; set; }
        public int IsActive { get; set; }
        public SequenceFileMacro Macro { get; set; }
    }
}
