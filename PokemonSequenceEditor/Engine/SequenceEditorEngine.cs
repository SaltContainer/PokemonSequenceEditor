using PokemonSequenceEditor.Models.BDSP;
using PokemonSequenceEditor.Models.Editor;
using System.Text.Json;

namespace PokemonSequenceEditor.Engine
{
    public class SequenceEditorEngine
    {
        public EditorSequenceFile ReadBDSPSequenceFileFromJSON(string path)
        {
            var text = File.ReadAllText(path);
            var bdspFile = JsonSerializer.Deserialize<SequenceFile>(text);
            return ConvertBDSPFileToEditorFile(bdspFile);
        }

        public EditorSequenceFile ConvertBDSPFileToEditorFile(SequenceFile bdspFile)
        {
            var editorFile = new EditorSequenceFile();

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
                    var editorCommand = EditorSequenceFileCommand.ConvertFromBDSPCommand(c);
                    editorCommand.Group = editorGroup;
                    return editorCommand;
                })];

                editorFile.Commands.AddRange(editorGroup.Commands);
            }

            return editorFile;
        }
    }
}
