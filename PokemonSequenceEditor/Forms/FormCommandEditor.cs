using PokemonSequenceEditor.Models.Editor;

namespace PokemonSequenceEditor.Forms
{
    public partial class FormCommandEditor : Form
    {
        private EditorSequenceFileCommand _command;
        private Color _color;

        public FormCommandEditor(EditorSequenceFileCommand command)
        {
            InitializeComponent();

            _command = command;

            InitializeFormFields(command);
            InitializeCommandFields(command);
        }

        private void InitializeFormFields(EditorSequenceFileCommand command)
        {
            Text = $"{command.Type} Command Editor";
            DialogResult = DialogResult.Cancel;
        }

        private void InitializeCommandFields(EditorSequenceFileCommand command)
        {
            numStartFrame.Value = command.StartFrame;
            numEndFrame.Value = command.EndFrame;
            _color = Color.FromArgb(command.ColR, command.ColG, command.ColB);
            txtComment.Text = command.Comment;
            numIsActive.Value = command.IsActive;
            numCamFileFileID.Value = command.CamFile.FileID;
            numCamFilePathID.Value = command.CamFile.PathID;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            var colorDialog = new ColorDialog();
            colorDialog.Color = _color;

            if (colorDialog.ShowDialog() == DialogResult.OK)
                _color = colorDialog.Color;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _command.StartFrame = (int)numStartFrame.Value;
            _command.EndFrame = (int)numEndFrame.Value;
            _command.ColR = _color.R;
            _command.ColG = _color.G;
            _command.ColB = _color.B;
            _command.Comment = txtComment.Text;
            _command.IsActive = (int)numIsActive.Value;
            _command.CamFile.FileID = (long)numCamFileFileID.Value;
            _command.CamFile.PathID = (long)numCamFilePathID.Value;

            DialogResult = DialogResult.OK;
        }
    }
}
