namespace PokemonSequenceEditor.Utils
{
    public static class Constants
    {
        public static class CommandEditor
        {
            public static string[] IgnoredCommonProperties => ["CommandNo", "Name", "Color", "Type", "PreFunc"];

            public static Point PropertiesValueLocation => new Point(109, 227);
            public static Point PropertiesNameLocation => new Point(12, 229);

            public static Size PropertiesFullSize => new Size(263, 29);
            public static Size PropertiesNameSize => new Size(91, 15);

            public static Size PropertiesTextBoxSize => new Size(263, 23);
            public static Size PropertiesNumFieldSize => new Size(155, 23);
            public static Size PropertiesCheckBoxSize => new Size(13, 23);

            public static Point PropertiesVector3NumFieldYLocation => new Point(198, 227);
            public static Point PropertiesVector3NumFieldZLocation => new Point(288, 227);
            public static Size PropertiesVector3NumFieldXSize => new Size(84, 23);
            public static Size PropertiesVector3NumFieldYSize => new Size(85, 23);
            public static Size PropertiesVector3NumFieldZSize => new Size(84, 23);

            public static Point PropertiesBoolArrayCheck2Location => new Point(159, 227);
            public static Point PropertiesBoolArrayCheck3Location => new Point(209, 227);

            public static Size PropertiesEnumComboBoxSize => new Size(155, 23);
            public static Point PropertiesEnumNumFieldLocation => new Point(270, 227);
            public static Size PropertiesEnumNumFieldSize => new Size(102, 23);
        }

        public static class GroupEditor
        {
            public static Size OptionFullSize => new Size(530, 29);
        }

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

        public static class SESD
        {
            public static int HeaderMagicNumber = 0x53455344; // "SESD"
            public static uint FooterMagicNumber = 0xFFFFFFFF;

            public static int MinimumSize = 0x10; // Minimum is actually higher, but this is a good start
            public static int FooterSize = 0x4;

            public static int MagicNumberOffset = 0x0;
            public static int VersionOffset = 0x4;
            public static int NumberOfFramesOffset = 0xC;
            public static int CommandStartOffset = 0x10;

            public static class Gen6
            {
                public static int CommandStartFrameOffset = 0x0;
                public static int CommandEndFrameOffset = 0x4;
                public static int CommandGrpNoOffset = 0x8;
                public static int CommandOption1Offset = 0xA;
                public static int CommandIDOffset = 0xC;

                public static int CommandSize = 0xE;
            }

            public static class Gen7
            {
                public static int CommandStartFrameOffset = 0x0;
                public static int CommandEndFrameOffset = 0x4;
                public static int CommandGrpNoOffset = 0x8;
                public static int CommandOption1Offset = 0xA;
                public static int CommandOption2Offset = 0xC;
                public static int CommandIDOffset = 0xE;

                public static int CommandSize = 0x10;
            }

            public static class Gen8
            {
                public static int FileCommandParamsOffset = 0x10;
                public static int FileCommandCountOffset = 0x14;
                public static int FileCommandParamHeaderSize = 0x8;
                public static int FileCommandParamSize = 0xC;

                public static int CommandStartFrameOffset = 0x0;
                public static int CommandEndFrameOffset = 0x4;
                public static int CommandGrpNoOffset = 0x8;
                public static int CommandOptionStartOffset = 0xC;

                public static int CommandHeaderSize = 0xC;

                public static int CommandOptionUnknown1Offset = 0x0;
                public static int CommandOptionUnknown2Offset = 0x4;
                public static int CommandOptionValueOffset = 0x8;
                public static int CommandOptionSize = 0xC;

                public static int CommandIDSize = 0x8;
            }
        }
    }
}
