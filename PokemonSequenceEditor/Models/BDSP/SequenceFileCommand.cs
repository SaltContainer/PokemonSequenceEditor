using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Models.Unity;
using System.Numerics;
using System.Reflection;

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

        public SequenceFileCommand() { }

        public SequenceFileCommand(EditorSequenceFileCommand editorCommand)
        {
            StartFrame = editorCommand.StartFrame;
            EndFrame = editorCommand.EndFrame;
            ColR = editorCommand.ColR;
            ColG = editorCommand.ColG;
            ColB = editorCommand.ColB;
            Comment = editorCommand.Comment;
            IsActive = editorCommand.IsActive;
            Macro = new SequenceFileMacro()
            {
                CommandNo = (BDSPCommandNo)editorCommand.Metadata.CommandID,
                Name = editorCommand.Name,
                CamFile = new UnityFileReference()
                {
                    FileID = editorCommand.CamFile.FileID,
                    PathID = editorCommand.CamFile.PathID,
                },
                Values = [.. editorCommand.SubCommandProperties.Select(p => ConvertPropertyToValue(editorCommand, p))],
            };
        }

        public static SequenceFileCommand ConvertToBDSPCommand(EditorSequenceFileCommand editorCommand)
        {
            return new SequenceFileCommand(editorCommand);
        }

        private static SequenceFileValue ConvertPropertyToValue(EditorSequenceFileCommand editorCommand, PropertyInfo property)
        {
            var bdspValue = new SequenceFileValue()
            {
                Name = property.GetCustomAttribute<CommandValueNameAttribute>().Name,
                Values = [],
            };

            var value = property.GetValue(editorCommand);

            if (property.PropertyType.Equals(typeof(string)))
                bdspValue.SetValuesFrom((string)value);
            else if (property.PropertyType.Equals(typeof(float)))
                bdspValue.SetValuesFrom((float)value);
            else if (property.PropertyType.Equals(typeof(int)))
                bdspValue.SetValuesFrom((int)value);
            else if (property.PropertyType.Equals(typeof(bool)))
                bdspValue.SetValuesFrom((bool)value);
            else if (property.PropertyType.Equals(typeof(bool[])))
                bdspValue.SetValuesFrom((bool[])value);
            else if (property.PropertyType.Equals(typeof(Vector3)))
                bdspValue.SetValuesFrom((Vector3)value);
            else if (property.PropertyType.IsEnum)
                bdspValue.SetValuesFrom((int)value);

            return bdspValue;
        }
    }
}
