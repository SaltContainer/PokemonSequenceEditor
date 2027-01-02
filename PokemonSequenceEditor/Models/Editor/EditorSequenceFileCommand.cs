using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Models.SESD;
using PokemonSequenceEditor.Models.Unity;
using PokemonSequenceEditor.Utils;
using System.ComponentModel;
using System.Numerics;
using System.Reflection;

namespace PokemonSequenceEditor.Models.Editor
{
    public abstract class EditorSequenceFileCommand
    {
        public int StartFrame { get; set; }
        public int EndFrame { get; set; }
        public byte ColR { get; set; }
        public byte ColG { get; set; }
        public byte ColB { get; set; }
        public string Comment { get; set; }
        public int IsActive { get; set; }
        public UnityFileReference CamFile { get; set; }
        public EditorSequenceFileGroup Group { get; set; }
        public SequenceFileType OriginalType { get; set; }

        public abstract string Name { get; }
        public abstract string Color { get; }
        public abstract string Type { get; }
        public abstract string PreFunc { get; }

        public int FrameCount => EndFrame - StartFrame;

        public List<PropertyInfo> SubCommandProperties => [.. GetType().GetProperties().Where(p => !p.DeclaringType.Equals(typeof(EditorSequenceFileCommand)) && !Constants.CommandEditor.IgnoredCommonProperties.Contains(p.Name))];
        public EditorCommandMetadata Metadata => GetMetadataFromType(GetType(), OriginalType);

        private static List<Type> SubClasses => [.. typeof(EditorSequenceFileCommand).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(EditorSequenceFileCommand)))];

        public EditorSequenceFileCommand(int startFrame, int endFrame, byte colR, byte colG, byte colB, string comment, int isActive, long camFileFileID, long camFilePathID, Dictionary<string, ISequenceFileValue> values, SequenceFileType type)
        {
            StartFrame = startFrame;
            EndFrame = endFrame;
            ColR = colR;
            ColG = colG;
            ColB = colB;
            Comment = comment;
            IsActive = isActive;
            CamFile = new UnityFileReference()
            {
                FileID = camFileFileID,
                PathID = camFilePathID,
            };
            OriginalType = type;

            SetClassSpecificProperties(values, type);
        }

        private void SetClassSpecificProperties(Dictionary<string, ISequenceFileValue> values, SequenceFileType type)
        {
            var metadata = GetMetadataFromType(GetType(), type);

            foreach (var param in metadata.Parameters)
            {
                // Set default value first (Vector3 has to be parsed from a float array)
                if (param.Property.PropertyType.Equals(typeof(Vector3)))
                {
                    var floatArr = (float[])param.DefaultValue;
                    param.Property.SetValue(this, new Vector3(floatArr[0], floatArr[1], floatArr[2]));
                }
                else
                {
                    param.Property.SetValue(this, param.DefaultValue);
                }

                // If value is not in dict, ignore
                if (!values.TryGetValue(param.ParameterName, out var valObj))
                    continue;

                // If it's a supported type and can be parsed, set the actual value
                if (param.Property.PropertyType.Equals(typeof(string)))
                {
                    var val = valObj?.ParseString();
                    if (val != null) param.Property.SetValue(this, val);
                }
                else if (param.Property.PropertyType.Equals(typeof(int)))
                {
                    var val = valObj?.ParseInt();
                    if (val != null) param.Property.SetValue(this, val);
                }
                else if (param.Property.PropertyType.Equals(typeof(Vector3)))
                {
                    var val = valObj?.ParseVector3();
                    if (val != null) param.Property.SetValue(this, val);
                }
                else if (param.Property.PropertyType.Equals(typeof(float)))
                {
                    var val = valObj?.ParseFloat();
                    if (val != null) param.Property.SetValue(this, val);
                }
                else if (param.Property.PropertyType.Equals(typeof(bool)))
                {
                    var val = valObj?.ParseBool();
                    if (val != null) param.Property.SetValue(this, val);
                }
                else if (param.Property.PropertyType.Equals(typeof(bool[])))
                {
                    var val = valObj?.ParseBoolArray();
                    if (val != null) param.Property.SetValue(this, val);
                }
                else if (param.Property.PropertyType.IsEnum)
                {
                    var val = valObj?.ParseInt();
                    if (val != null) param.Property.SetValue(this, val);
                }
            }
        }

        private static List<PropertyInfo> GetClassSpecificProperties(Type klass)
        {
            return [.. klass.GetProperties().Where(p => !p.DeclaringType.Equals(typeof(EditorSequenceFileCommand)) && !Constants.CommandEditor.IgnoredCommonProperties.Contains(p.Name))];
        }

        private static Type GetClassFromID(SequenceFileType type, long id)
        {
            var validClasses = SubClasses.Where(c => c.GetCustomAttribute<ValidForFileTypeAttribute>().FileTypes.Contains(type));
            var foundClass = validClasses.Select(c => (c, c.GetCustomAttributes<CommandMetadataAttribute>().First(a => a.Type == type)))
                .FirstOrDefault(ca => ca.Item2.ID == id, (null, null));

            if (foundClass.c == null)
                return null;

            return foundClass.c;
        }

        public static EditorCommandMetadata GetMetadataFromID(SequenceFileType type, long id)
        {
            return GetMetadataFromType(GetClassFromID(type, id), type);
        }

        public static EditorCommandMetadata GetMetadataFromType(Type klass, SequenceFileType type)
        {
            if (klass.GetCustomAttribute<ValidForFileTypeAttribute>().FileTypes.Contains(type))
                return new EditorCommandMetadata()
                {
                    CommandID = klass.GetCustomAttributes<CommandMetadataAttribute>().FirstOrDefault(a => a.Type == type)?.ID ?? 0,
                    Type = type,
                    Parameters = [.. GetClassSpecificProperties(klass).Where(p => p.GetCustomAttribute<ValidForFileTypeAttribute>().FileTypes.Contains(type))
                        .OrderBy(p => p.GetCustomAttributes<CommandParameterOrderAttribute>().FirstOrDefault(a => a.Type == type)?.Order ?? 0)
                        .Select(p => new EditorParameterMetadata()
                        {
                            ParameterName = p.GetCustomAttribute<CommandValueNameAttribute>().Name,
                            Property = p,
                            ByteSize = p.GetCustomAttribute<CommandParameterByteSizeAttribute>()?.ByteSize ?? -1,
                            Order = p.GetCustomAttributes<CommandParameterOrderAttribute>().FirstOrDefault(a => a.Type == type)?.Order ?? 0,
                            DefaultValue = p.GetCustomAttribute<DefaultValueAttribute>()?.Value,
                        })],
                };
            else
                return null;
        }

        public static EditorSequenceFileCommand ConvertFromBDSPCommand(SequenceFileCommand c, SequenceFileType type)
        {
            var klass = GetClassFromID(type, (long)c.Macro.CommandNo);
            var obj = Activator.CreateInstance(klass, [c.StartFrame, c.EndFrame, c.ColR, c.ColG, c.ColB, c.Comment, c.IsActive, c.Macro.CamFile.FileID, c.Macro.CamFile.PathID, c.Macro.Values.ToDictionary(v => v.Name, v => v as ISequenceFileValue), type]);
            return obj as EditorSequenceFileCommand;
        }

        public static EditorSequenceFileCommand ConvertFromBDSPArrayCommand(ArraySequenceFileCommand c, SequenceFileType type)
        {
            var klass = GetClassFromID(type, (long)c.Macro.CommandNo);
            var obj = Activator.CreateInstance(klass, [c.StartFrame, c.EndFrame, c.ColR, c.ColG, c.ColB, c.Comment, c.IsActive, c.Macro.CamFile.FileID, c.Macro.CamFile.PathID, c.Macro.Values.Array.ToDictionary(v => v.Name, v => v as ISequenceFileValue), type]);
            return obj as EditorSequenceFileCommand;
        }

        public static EditorSequenceFileCommand ConvertFromSESDCommand(SESDSequenceFileCommand c, SequenceFileType type)
        {
            // TODO: Dict
            var klass = GetClassFromID(type, c.CommandNo);
            var obj = Activator.CreateInstance(klass, [c.StartFrame, c.EndFrame, (byte)255, (byte)255, (byte)255, string.Empty, 1, 0L, 0L, new Dictionary<string, ISequenceFileValue>(), type]);
            return obj as EditorSequenceFileCommand;
        }
    }
}
