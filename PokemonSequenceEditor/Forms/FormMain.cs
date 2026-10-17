using PokemonSequenceEditor.Engine;
using PokemonSequenceEditor.Models.Editor;

namespace PokemonSequenceEditor.Forms
{
    public partial class FormMain : Form
    {
        private SequenceEditorEngine engine;

        private EditorSequenceFile loadedFile;

        public FormMain()
        {
            InitializeComponent();

            engine = new SequenceEditorEngine();
        }

        private void ReadFile(string path)
        {
            loadedFile = engine.ReadBDSPSequenceFileFromJSON(path);
            label1.Text = $"{loadedFile.Commands.Count} commands total, in {loadedFile.Groups.Count} groups";
        }

        private void button1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void button1_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files.Length > 1)
                MessageBox.Show("Multiple files were dragged into the tool. You can only load one sequence file at a time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                ReadFile(files[0]);
        }
    }
}
