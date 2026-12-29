using PokemonSequenceEditor.Controls;
using PokemonSequenceEditor.Engine;
using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Models.Enums;
using PokemonSequenceEditor.Utils;

namespace PokemonSequenceEditor.Forms
{
    public partial class FormMain : Form
    {
        private SequenceEditorEngine engine;

        private EditorSequenceFile loadedFile;

        private TimelineControl timelineControl;

        private SequenceFileType[] fileTypes = (SequenceFileType[])Enum.GetValues(typeof(SequenceFileType));

        private SequenceFileType FileType => fileTypes[comboFileType.SelectedIndex];

        public FormMain()
        {
            InitializeComponent();

            engine = new SequenceEditorEngine();

            comboFileType.DataSource = fileTypes.Select(x => x.GetDescription()).ToList();

            CreateTimeline();
        }

        private void CreateTimeline()
        {
            timelineControl = new TimelineControl();
            timelineControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            timelineControl.BackColor = SystemColors.ControlLight;
            timelineControl.Location = new Point(12, 73);
            timelineControl.Name = "timelineControl";
            timelineControl.Size = new Size(776, 365);
            timelineControl.TabIndex = 2;

            Controls.Add(timelineControl);
        }

        private void ReadFile(string path)
        {
            try
            {
                loadedFile = engine.ReadSequenceFileOfType(path, FileType);
                timelineControl.SequenceFile = loadedFile;
                lbTotal.Text = $"{loadedFile.Commands.Count} commands total, in {loadedFile.Groups.Count} groups";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"There was an error while reading the sequence file. Full Exception: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateEnabledButtons();
        }

        private void UpdateEnabledButtons()
        {
            btnLoad.Enabled = loadedFile == null;
            btnSave.Enabled = loadedFile != null;
        }

        private void btnLoad_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void btnLoad_DragDrop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files.Length > 1)
                MessageBox.Show("Multiple files were dragged into the tool. You can only load one sequence file at a time.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                ReadFile(files[0]);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog();

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ReadFile(openFileDialog.FileName);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (loadedFile == null)
                return;

            using SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    engine.SaveToSequenceFileOfType(loadedFile, saveFileDialog.FileName, FileType);
                    MessageBox.Show("Successfully saved the sequence file!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"There was an error while saving the sequence file. Full exception: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
