using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Models.Unity;
using System.Text.Json;

namespace PokemonSequenceEditor.Engine
{
    public class SequenceEditorEngine
    {
        private SESDEngine sesdEngine;

        private JsonSerializerOptions serializerOptions;
        private JsonSerializerOptions SerializerOptions
        {
            get
            {
                serializerOptions ??= new JsonSerializerOptions()
                {
                    WriteIndented = true,
                };
                return serializerOptions;
            }
        }

        public SequenceEditorEngine()
        {
            sesdEngine = new SESDEngine();
        }

        public EditorSequenceFile ReadSequenceFileOfType(string path, SequenceFileType type)
        {
            return type switch
            {
                SequenceFileType.BDSP_WITH_ARRAY => ReadBDSPArraySequenceFileFromJSON(path, type),
                SequenceFileType.BDSP_NO_ARRAY => ReadBDSPSequenceFileFromJSON(path, type),
                SequenceFileType.SESD_XY => ReadSESDSequenceFileFromBinary(path, type),
                SequenceFileType.SESD_ORAS => ReadSESDSequenceFileFromBinary(path, type),
                SequenceFileType.SESD_SM => ReadSESDSequenceFileFromBinary(path, type),
                SequenceFileType.SESD_USUM => ReadSESDSequenceFileFromBinary(path, type),
                SequenceFileType.SESD_LGPE => ReadSESDSequenceFileFromBinary(path, type),
                SequenceFileType.SESD_SWSH => ReadSESDSequenceFileFromBinary(path, type),
                _ => throw new NotImplementedException("This loading method is not implemented yet."),
            };
        }

        public void SaveToSequenceFileOfType(EditorSequenceFile editorFile, string path, SequenceFileType type)
        {
            switch (type)
            {
                case SequenceFileType.BDSP_WITH_ARRAY: SaveToBDSPArraySequenceFile(editorFile, path, type); break;
                case SequenceFileType.BDSP_NO_ARRAY: SaveToBDSPSequenceFile(editorFile, path, type); break;
                case SequenceFileType.SESD_XY: SaveToSESDSequenceFile(editorFile, path, type); break;
                case SequenceFileType.SESD_ORAS: SaveToSESDSequenceFile(editorFile, path, type); break;
                case SequenceFileType.SESD_SM: SaveToSESDSequenceFile(editorFile, path, type); break;
                case SequenceFileType.SESD_USUM: SaveToSESDSequenceFile(editorFile, path, type); break;
                case SequenceFileType.SESD_LGPE: SaveToSESDSequenceFile(editorFile, path, type); break;
                case SequenceFileType.SESD_SWSH: SaveToSESDSequenceFile(editorFile, path, type); break;
                default: throw new NotImplementedException("This saving method is not implemented yet.");
            }
        }

        public EditorSequenceFile ReadBDSPSequenceFileFromJSON(string path, SequenceFileType type)
        {
            var text = File.ReadAllText(path);
            var bdspFile = JsonSerializer.Deserialize<SequenceFile>(text, SerializerOptions);
            return ConvertBDSPFileToEditorFile(bdspFile, type);
        }

        private EditorSequenceFile ConvertBDSPFileToEditorFile(SequenceFile bdspFile, SequenceFileType type)
        {
            var editorFile = new EditorSequenceFile();

            editorFile.BDSPHeader = new EditorBDSPHeader()
            {
                GameObject = new UnityFileReference()
                {
                    FileID = bdspFile.GameObject.FileID,
                    PathID = bdspFile.GameObject.PathID,
                },
                Enabled = bdspFile.Enabled,
                Script = new UnityFileReference()
                {
                    FileID = bdspFile.Script.FileID,
                    PathID = bdspFile.Script.PathID,
                },
                Name = bdspFile.Name,
            };

            foreach (var bdspGroup in bdspFile.Groups)
            {
                var editorGroup = new EditorSequenceFileGroup()
                {
                    Name = bdspGroup.Name,
                    GrpNo = bdspGroup.GrpNo,
                    IsOpen = bdspGroup.IsOpen,
                    GrpDebug = bdspGroup.GrpDebug,
                    BgColR = bdspGroup.BgColR,
                    BgColG = bdspGroup.BgColG,
                    BgColB = bdspGroup.BgColB,
                    ColR = bdspGroup.ColR,
                    ColG = bdspGroup.ColG,
                    ColB = bdspGroup.ColB,
                    GrpOption = bdspGroup.GrpOption,
                    GroupOption = [.. bdspGroup.GroupOption.Select(o =>
                        new EditorSequenceFileGroupOption()
                        {
                            Option = o.Option,
                            Value = o.Value,
                        }
                    )],
                };
                editorFile.Groups.Add(editorGroup);

                editorGroup.Commands = [.. bdspGroup.Commands.Select(c =>
                {
                    var editorCommand = EditorSequenceFileCommand.ConvertFromBDSPCommand(c, type);
                    editorCommand.Group = editorGroup;
                    return editorCommand;
                })];

                editorFile.Commands.AddRange(editorGroup.Commands);
            }

            return editorFile;
        }

        public EditorSequenceFile ReadBDSPArraySequenceFileFromJSON(string path, SequenceFileType type)
        {
            var text = File.ReadAllText(path);
            var bdspFile = JsonSerializer.Deserialize<ArraySequenceFile>(text, SerializerOptions);
            return ConvertBDSPArrayFileToEditorFile(bdspFile, type);
        }

        private EditorSequenceFile ConvertBDSPArrayFileToEditorFile(ArraySequenceFile bdspFile, SequenceFileType type)
        {
            var editorFile = new EditorSequenceFile();

            editorFile.BDSPHeader = new EditorBDSPHeader()
            {
                GameObject = new UnityFileReference()
                {
                    FileID = bdspFile.GameObject.FileID,
                    PathID = bdspFile.GameObject.PathID,
                },
                Enabled = bdspFile.Enabled,
                Script = new UnityFileReference()
                {
                    FileID = bdspFile.Script.FileID,
                    PathID = bdspFile.Script.PathID,
                },
                Name = bdspFile.Name,
            };

            foreach (var bdspGroup in bdspFile.Groups.Array)
            {
                var editorGroup = new EditorSequenceFileGroup()
                {
                    Name = bdspGroup.Name,
                    GrpNo = bdspGroup.GrpNo,
                    IsOpen = bdspGroup.IsOpen,
                    GrpDebug = bdspGroup.GrpDebug,
                    BgColR = bdspGroup.BgColR,
                    BgColG = bdspGroup.BgColG,
                    BgColB = bdspGroup.BgColB,
                    ColR = bdspGroup.ColR,
                    ColG = bdspGroup.ColG,
                    ColB = bdspGroup.ColB,
                    GrpOption = bdspGroup.GrpOption,
                    GroupOption = [.. bdspGroup.GroupOption.Array.Select(o =>
                        new EditorSequenceFileGroupOption()
                        {
                            Option = o.Option,
                            Value = o.Value,
                        }
                    )],
                };
                editorFile.Groups.Add(editorGroup);

                editorGroup.Commands = [.. bdspGroup.Commands.Array.Select(c =>
                {
                    var editorCommand = EditorSequenceFileCommand.ConvertFromBDSPArrayCommand(c, type);
                    editorCommand.Group = editorGroup;
                    return editorCommand;
                })];

                editorFile.Commands.AddRange(editorGroup.Commands);
            }

            return editorFile;
        }

        public EditorSequenceFile ReadSESDSequenceFileFromBinary(string path, SequenceFileType type)
        {
            return sesdEngine.ReadSESDFile(path, type);
        }

        public void SaveToBDSPSequenceFile(EditorSequenceFile editorFile, string path, SequenceFileType type)
        {
            using FileStream fs = File.OpenWrite(path);
            var bdspFile = ConvertEditorFileToBDSPFile(editorFile, type);
            JsonSerializer.Serialize(fs, bdspFile, SerializerOptions);
        }

        private SequenceFile ConvertEditorFileToBDSPFile(EditorSequenceFile editorFile, SequenceFileType type)
        {
            var bdspFile = new SequenceFile();

            if (editorFile.BDSPHeader != null)
            {
                bdspFile.GameObject = new UnityFileReference()
                {
                    FileID = editorFile.BDSPHeader.GameObject.FileID,
                    PathID = editorFile.BDSPHeader.GameObject.PathID,
                };
                bdspFile.Enabled = editorFile.BDSPHeader.Enabled;
                bdspFile.Script = new UnityFileReference()
                {
                    FileID = editorFile.BDSPHeader.Script.FileID,
                    PathID = editorFile.BDSPHeader.Script.PathID,
                };
                bdspFile.Name = editorFile.BDSPHeader.Name;
            }
            else
            {
                bdspFile.GameObject = new UnityFileReference()
                {
                    FileID = 0,
                    PathID = 0,
                };
                bdspFile.Enabled = 1;
                bdspFile.Script = new UnityFileReference()
                {
                    FileID = 0,
                    PathID = 0,
                };
                bdspFile.Name = string.Empty;
            }

            foreach (var editorGroup in editorFile.Groups)
            {
                var bdspGroup = new SequenceFileGroup()
                {
                    Name = editorGroup.Name,
                    GrpNo = editorGroup.GrpNo,
                    IsOpen = editorGroup.IsOpen,
                    GrpDebug = editorGroup.GrpDebug,
                    BgColR = editorGroup.BgColR,
                    BgColG = editorGroup.BgColG,
                    BgColB = editorGroup.BgColB,
                    ColR = editorGroup.ColR,
                    ColG = editorGroup.ColG,
                    ColB = editorGroup.ColB,
                    GrpOption = editorGroup.GrpOption,
                    GroupOption = [.. editorGroup.GroupOption.Select(o =>
                        new SequenceFileGroupOption()
                        {
                            Option = o.Option,
                            Value = o.Value,
                        }
                    )],
                };
                bdspFile.Groups.Add(bdspGroup);

                bdspGroup.Commands = [.. editorGroup.Commands.Select(c => new SequenceFileCommand(c))];
            }

            return bdspFile;
        }

        public void SaveToBDSPArraySequenceFile(EditorSequenceFile editorFile, string path, SequenceFileType type)
        {
            using FileStream fs = File.OpenWrite(path);
            var bdspFile = ConvertEditorFileToBDSPArrayFile(editorFile, type);
            JsonSerializer.Serialize(fs, bdspFile, SerializerOptions);
        }

        private ArraySequenceFile ConvertEditorFileToBDSPArrayFile(EditorSequenceFile editorFile, SequenceFileType type)
        {
            var bdspFile = new ArraySequenceFile();

            if (editorFile.BDSPHeader != null)
            {
                bdspFile.GameObject = new UnityFileReference()
                {
                    FileID = editorFile.BDSPHeader.GameObject.FileID,
                    PathID = editorFile.BDSPHeader.GameObject.PathID,
                };
                bdspFile.Enabled = editorFile.BDSPHeader.Enabled;
                bdspFile.Script = new UnityFileReference()
                {
                    FileID = editorFile.BDSPHeader.Script.FileID,
                    PathID = editorFile.BDSPHeader.Script.PathID,
                };
                bdspFile.Name = editorFile.BDSPHeader.Name;
            }
            else
            {
                bdspFile.GameObject = new UnityFileReference()
                {
                    FileID = 0,
                    PathID = 0,
                };
                bdspFile.Enabled = 1;
                bdspFile.Script = new UnityFileReference()
                {
                    FileID = 0,
                    PathID = 0,
                };
                bdspFile.Name = string.Empty;
            }

            bdspFile.Groups = new ArrayContainer<ArraySequenceFileGroup>() { Array = [] };
            foreach (var editorGroup in editorFile.Groups)
            {
                var bdspGroup = new ArraySequenceFileGroup()
                {
                    Name = editorGroup.Name,
                    GrpNo = editorGroup.GrpNo,
                    IsOpen = editorGroup.IsOpen,
                    GrpDebug = editorGroup.GrpDebug,
                    BgColR = editorGroup.BgColR,
                    BgColG = editorGroup.BgColG,
                    BgColB = editorGroup.BgColB,
                    ColR = editorGroup.ColR,
                    ColG = editorGroup.ColG,
                    ColB = editorGroup.ColB,
                    GrpOption = editorGroup.GrpOption,
                    GroupOption = new ArrayContainer<SequenceFileGroupOption>()
                    {
                        Array = [.. editorGroup.GroupOption.Select(o =>
                            new SequenceFileGroupOption()
                            {
                                Option = o.Option,
                                Value = o.Value,
                            }
                        )],
                    },
                };
                
                bdspFile.Groups.Array.Add(bdspGroup);

                bdspGroup.Commands = new ArrayContainer<ArraySequenceFileCommand>()
                {
                    Array = [.. editorGroup.Commands.Select(c => new ArraySequenceFileCommand(c))],
                };
            }

            return bdspFile;
        }

        public void SaveToSESDSequenceFile(EditorSequenceFile editorFile, string path, SequenceFileType type)
        {
            sesdEngine.SaveSESDFile(editorFile, path, type);
        }
    }
}
