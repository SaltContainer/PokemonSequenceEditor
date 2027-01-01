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
            return new EditorSequenceFile();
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
            return new SESDSequenceFile();
        }
    }
}
