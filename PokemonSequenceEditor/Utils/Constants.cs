namespace PokemonSequenceEditor.Utils
{
    public static class Constants
    {
        public static class Layout
        {
            public static Padding GroupPadding => new Padding(3, 3, 3, 3);
            public static Padding GroupBorder => new Padding(3, 20, 3, 3);

            public static Padding CommandPadding => new Padding(3, 3, 3, 3);
            public static Size CommandSize => new Size(-1, 25);
            public static Size CommandHeaderSize => new Size(200, 25);

            public static int CommandFramePixelSize => 5;
            public static int CommandZeroFramePixelSize => 3;
            public static int CommandHeaderGapPixelSize => 3;

            public static Padding GroupNamePadding => new Padding(3, 3, 3, 3);
            public static Padding CommandNamePadding => new Padding(3, 3, 3, 3);
        }
    }
}
