using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Utils;

namespace PokemonSequenceEditor.Controls
{
    public partial class TimelineCommandControl : Control
    {
        private Label lbName;

        private EditorSequenceFileCommand _command;
        public EditorSequenceFileCommand Command
        {
            get => _command;
            set
            {
                _command = value;
                Invalidate();
            }
        }

        public TimelineCommandControl(EditorSequenceFileCommand command, int index)
        {
            InitializeComponent();

            SetStyle(ControlStyles.ResizeRedraw, true);

            InitializeNameLabel(command, index);
            InitializeCommandFields(command, index);

            Command = command;
        }

        private void InitializeNameLabel(EditorSequenceFileCommand command, int index)
        {
            SuspendLayout();
            lbName = new Label();
            lbName.Name = "lbName";
            lbName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lbName.AutoSize = true;
            lbName.Location = new Point(Constants.Layout.CommandNamePadding.Left, Constants.Layout.CommandNamePadding.Top);
            lbName.Text = command.Name;
            lbName.BackColor = Color.Transparent;
            Controls.Add(lbName);
            ResumeLayout(false);
        }

        private void InitializeCommandFields(EditorSequenceFileCommand command, int index)
        {
            SuspendLayout();
            Name = $"tlcmd{command.Name}";
            TabIndex = index;
            Location = new Point(Constants.Layout.GroupBorder.Left + Constants.Layout.GroupPadding.Left +
                                 command.StartFrame * Constants.Layout.CommandFramePixelSize,
                                 Constants.Layout.GroupBorder.Top + Constants.Layout.GroupPadding.Top +
                                 index * Constants.Layout.CommandSize.Height);
            Size = new Size(command.FrameCount <= 0 ?
                            Constants.Layout.CommandZeroFramePixelSize :
                            command.FrameCount * Constants.Layout.CommandFramePixelSize, Constants.Layout.CommandSize.Height);
            ResumeLayout(false);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Rectangle rect = this.ClientRectangle;

            rect.Width -= 1;
            rect.Height -= 1;

            pe.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(Command.ColR, Command.ColG, Command.ColB)), rect);
        }
    }
}
