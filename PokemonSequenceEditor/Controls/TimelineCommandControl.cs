using PokemonSequenceEditor.Forms;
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

        public TimelineCommandControl(EditorSequenceFileCommand command, int index, TimelineGroupControl parent)
        {
            InitializeComponent();

            SetStyle(ControlStyles.ResizeRedraw, true);

            InitializeNameLabel(command, index, parent);
            InitializeCommandFields(command, index, parent);

            Command = command;
        }

        private void InitializeNameLabel(EditorSequenceFileCommand command, int index, TimelineGroupControl parent)
        {
            SuspendLayout();
            lbName = new Label();
            lbName.Name = "lbName";
            lbName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lbName.AutoSize = true;
            lbName.Location = new Point(Constants.Layout.CommandNamePadding.Left, Constants.Layout.CommandNamePadding.Top);
            lbName.Text = command.Name;
            lbName.BackColor = Color.Transparent;
            lbName.MouseDoubleClick += TimelineCommandControl_MouseDoubleClick;
            Controls.Add(lbName);
            ResumeLayout(false);
        }

        private void InitializeCommandFields(EditorSequenceFileCommand command, int index, TimelineGroupControl parent)
        {
            SuspendLayout();
            Name = $"tlcmd{command.Name}";
            TabIndex = index;

            Location = new Point(Constants.Layout.GroupBorder.Left + Constants.Layout.GroupPadding.Left,
                                 Constants.Layout.GroupBorder.Top + Constants.Layout.GroupPadding.Top +
                                 index * Constants.Layout.CommandSize.Height);
            Size = new Size(parent.Width - Constants.Layout.CommandPadding.Left - Constants.Layout.CommandPadding.Right -
                            Constants.Layout.GroupBorder.Left - Constants.Layout.GroupPadding.Left -
                            Constants.Layout.GroupBorder.Right - Constants.Layout.GroupPadding.Right,
                            Constants.Layout.CommandSize.Height);

            Anchor = AnchorStyles.Left | AnchorStyles.Right;

            ResumeLayout(false);
        }

        private Rectangle CalculateCommandRect()
        {
            var commandLocation = new Point(_command.StartFrame * Constants.Layout.CommandFramePixelSize +
                                            Constants.Layout.CommandHeaderSize.Width + Constants.Layout.CommandHeaderGapPixelSize, 0);
            var commandSize = new Size(_command.FrameCount <= 0 ?
                                       Constants.Layout.CommandZeroFramePixelSize :
                                       _command.FrameCount * Constants.Layout.CommandFramePixelSize, Constants.Layout.CommandSize.Height);
            return new Rectangle(commandLocation.X, commandLocation.Y, commandSize.Width, commandSize.Height);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Rectangle commandRect = this.ClientRectangle;
            commandRect.Width -= 1;
            commandRect.Height -= 1;
            commandRect.Intersect(CalculateCommandRect());
            pe.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(Command.ColR, Command.ColG, Command.ColB)), commandRect);

            Rectangle headerRect = this.ClientRectangle;
            headerRect.Width -= 1;
            headerRect.Height -= 1;
            headerRect.Intersect(new Rectangle(0, 0, Constants.Layout.CommandHeaderSize.Width, Constants.Layout.CommandHeaderSize.Height));
            pe.Graphics.FillRectangle(new SolidBrush(SystemColors.ControlLightLight), headerRect);
        }

        private void TimelineCommandControl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var form = new FormCommandEditor(_command);
            if (form.ShowDialog() == DialogResult.OK)
                Invalidate();
        }
    }
}
