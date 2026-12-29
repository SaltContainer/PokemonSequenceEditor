namespace PokemonSequenceEditor.Controls
{
    partial class GroupOptionControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbName = new Label();
            numValue = new NumericUpDown();
            comboValue = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numValue).BeginInit();
            SuspendLayout();
            // 
            // lbName
            // 
            lbName.Location = new Point(3, 6);
            lbName.Name = "lbName";
            lbName.Size = new Size(180, 15);
            lbName.TabIndex = 0;
            lbName.Text = "GRP_NAME:";
            lbName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numValue
            // 
            numValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numValue.Location = new Point(425, 3);
            numValue.Name = "numValue";
            numValue.Size = new Size(102, 23);
            numValue.TabIndex = 2;
            // 
            // comboValue
            // 
            comboValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboValue.FormattingEnabled = true;
            comboValue.Location = new Point(189, 3);
            comboValue.Name = "comboValue";
            comboValue.Size = new Size(230, 23);
            comboValue.TabIndex = 1;
            comboValue.SelectedIndexChanged += comboValue_SelectedIndexChanged;
            // 
            // GroupOptionControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(comboValue);
            Controls.Add(numValue);
            Controls.Add(lbName);
            Name = "GroupOptionControl";
            Size = new Size(530, 29);
            ((System.ComponentModel.ISupportInitialize)numValue).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lbName;
        private NumericUpDown numValue;
        private ComboBox comboValue;
    }
}
