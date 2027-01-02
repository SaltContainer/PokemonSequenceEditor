using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Models.SESD;

namespace PokemonSequenceEditor.Engine
{
    public class SESDEngine
    {
        public EditorSequenceFile ReadSESDFile(string path, SequenceFileType type)
        {
            var bytes = File.ReadAllBytes(path);
            var sesdFile = new SESDSequenceFile();
            sesdFile.FromBytes(bytes, type);
            return ConvertSESDFileToEditorFile(sesdFile, type);
        }

        private EditorSequenceFile ConvertSESDFileToEditorFile(SESDSequenceFile sesdFile, SequenceFileType type)
        {
            // TODO
            var editorFile = new EditorSequenceFile();

            editorFile.SESDHeader = new EditorSESDHeader()
            {
                Version = sesdFile.Version,
                NumberOfFrames = sesdFile.NumberOfFrames,
            };

            foreach (var sesdCommand in sesdFile.Commands)
            {
                var editorCommand = EditorSequenceFileCommand.ConvertFromSESDCommand(sesdCommand, type);
                editorFile.Commands.Add(editorCommand);
            }

            return editorFile;
        }

        public void SaveSESDFile(EditorSequenceFile editorFile, string path, SequenceFileType type)
        {
            using FileStream fs = File.OpenWrite(path);
            var sesdFile = ConvertEditorFileToSESDFile(editorFile, type);
            var bytes = sesdFile.ToBytes();
            fs.Write(bytes, 0, bytes.Length);
        }

        private SESDSequenceFile ConvertEditorFileToSESDFile(EditorSequenceFile editorFile, SequenceFileType type)
        {
            // TODO
            var sesdFile = new SESDSequenceFile();

            if (editorFile.SESDHeader != null)
            {
                sesdFile.Version = editorFile.SESDHeader.Version;
                sesdFile.NumberOfFrames = editorFile.SESDHeader.NumberOfFrames;
            }
            else
            {
                sesdFile.Version = SESDVersion.GEN8;
                sesdFile.NumberOfFrames = 1000;
            }

            sesdFile.Commands = [];
            foreach (var editorCommand in editorFile.Commands)
            {
                sesdFile.Commands.Add(new SESDSequenceFileCommand(editorCommand));
            }

            return sesdFile;
        }
    }
}
