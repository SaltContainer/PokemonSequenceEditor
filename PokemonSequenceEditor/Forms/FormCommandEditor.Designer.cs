namespace PokemonSequenceEditor.Forms
{
    partial class FormCommandEditor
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            numStartFrame = new NumericUpDown();
            numEndFrame = new NumericUpDown();
            lbStartFrame = new Label();
            lbEndFrame = new Label();
            lbColor = new Label();
            btnColor = new Button();
            txtComment = new TextBox();
            lbComment = new Label();
            numIsActive = new NumericUpDown();
            lbIsActive = new Label();
            lbCamFileFileID = new Label();
            numCamFileFileID = new NumericUpDown();
            numCamFilePathID = new NumericUpDown();
            lbCamFilePathID = new Label();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numStartFrame).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEndFrame).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numIsActive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCamFileFileID).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCamFilePathID).BeginInit();
            SuspendLayout();
            // 
            // numStartFrame
            // 
            numStartFrame.Location = new Point(109, 24);
            numStartFrame.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numStartFrame.Name = "numStartFrame";
            numStartFrame.Size = new Size(77, 23);
            numStartFrame.TabIndex = 1;
            // 
            // numEndFrame
            // 
            numEndFrame.Location = new Point(109, 53);
            numEndFrame.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numEndFrame.Name = "numEndFrame";
            numEndFrame.Size = new Size(77, 23);
            numEndFrame.TabIndex = 3;
            // 
            // lbStartFrame
            // 
            lbStartFrame.AutoSize = true;
            lbStartFrame.Location = new Point(33, 26);
            lbStartFrame.Name = "lbStartFrame";
            lbStartFrame.Size = new Size(70, 15);
            lbStartFrame.TabIndex = 0;
            lbStartFrame.Text = "Start Frame:";
            // 
            // lbEndFrame
            // 
            lbEndFrame.AutoSize = true;
            lbEndFrame.Location = new Point(37, 55);
            lbEndFrame.Name = "lbEndFrame";
            lbEndFrame.Size = new Size(66, 15);
            lbEndFrame.TabIndex = 2;
            lbEndFrame.Text = "End Frame:";
            // 
            // lbColor
            // 
            lbColor.AutoSize = true;
            lbColor.Location = new Point(64, 85);
            lbColor.Name = "lbColor";
            lbColor.Size = new Size(39, 15);
            lbColor.TabIndex = 4;
            lbColor.Text = "Color:";
            // 
            // btnColor
            // 
            btnColor.Location = new Point(109, 82);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(77, 23);
            btnColor.TabIndex = 5;
            btnColor.Text = "Select...";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // txtComment
            // 
            txtComment.Location = new Point(109, 111);
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(263, 23);
            txtComment.TabIndex = 7;
            // 
            // lbComment
            // 
            lbComment.AutoSize = true;
            lbComment.Location = new Point(39, 114);
            lbComment.Name = "lbComment";
            lbComment.Size = new Size(64, 15);
            lbComment.TabIndex = 6;
            lbComment.Text = "Comment:";
            // 
            // numIsActive
            // 
            numIsActive.Location = new Point(109, 140);
            numIsActive.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numIsActive.Name = "numIsActive";
            numIsActive.Size = new Size(77, 23);
            numIsActive.TabIndex = 9;
            // 
            // lbIsActive
            // 
            lbIsActive.AutoSize = true;
            lbIsActive.Location = new Point(49, 142);
            lbIsActive.Name = "lbIsActive";
            lbIsActive.Size = new Size(54, 15);
            lbIsActive.TabIndex = 8;
            lbIsActive.Text = "Is Active:";
            // 
            // lbCamFileFileID
            // 
            lbCamFileFileID.AutoSize = true;
            lbCamFileFileID.Location = new Point(15, 171);
            lbCamFileFileID.Name = "lbCamFileFileID";
            lbCamFileFileID.Size = new Size(88, 15);
            lbCamFileFileID.TabIndex = 10;
            lbCamFileFileID.Text = "Cam File FileID:";
            // 
            // numCamFileFileID
            // 
            numCamFileFileID.Location = new Point(109, 169);
            numCamFileFileID.Maximum = new decimal(new int[] { -1, int.MaxValue, 0, 0 });
            numCamFileFileID.Name = "numCamFileFileID";
            numCamFileFileID.Size = new Size(155, 23);
            numCamFileFileID.TabIndex = 11;
            // 
            // numCamFilePathID
            // 
            numCamFilePathID.Location = new Point(109, 198);
            numCamFilePathID.Maximum = new decimal(new int[] { -1, int.MaxValue, 0, 0 });
            numCamFilePathID.Name = "numCamFilePathID";
            numCamFilePathID.Size = new Size(155, 23);
            numCamFilePathID.TabIndex = 13;
            // 
            // lbCamFilePathID
            // 
            lbCamFilePathID.AutoSize = true;
            lbCamFilePathID.Location = new Point(9, 200);
            lbCamFilePathID.Name = "lbCamFilePathID";
            lbCamFilePathID.Size = new Size(94, 15);
            lbCamFilePathID.TabIndex = 12;
            lbCamFilePathID.Text = "Cam File PathID:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 404);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(360, 34);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // FormCommandEditor
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 450);
            Controls.Add(btnSave);
            Controls.Add(numCamFilePathID);
            Controls.Add(lbCamFilePathID);
            Controls.Add(numCamFileFileID);
            Controls.Add(lbCamFileFileID);
            Controls.Add(numIsActive);
            Controls.Add(lbIsActive);
            Controls.Add(txtComment);
            Controls.Add(lbComment);
            Controls.Add(btnColor);
            Controls.Add(lbColor);
            Controls.Add(numEndFrame);
            Controls.Add(lbEndFrame);
            Controls.Add(numStartFrame);
            Controls.Add(lbStartFrame);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MaximumSize = new Size(400, 489);
            MinimumSize = new Size(400, 489);
            Name = "FormCommandEditor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Command Editor";
            ((System.ComponentModel.ISupportInitialize)numStartFrame).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEndFrame).EndInit();
            ((System.ComponentModel.ISupportInitialize)numIsActive).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCamFileFileID).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCamFilePathID).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numStartFrame;
        private NumericUpDown numEndFrame;
        private Label lbStartFrame;
        private Label lbEndFrame;
        private Label lbColor;
        private Button btnColor;
        private TextBox txtComment;
        private Label lbComment;
        private NumericUpDown numIsActive;
        private Label lbIsActive;
        private Label lbCamFileFileID;
        private NumericUpDown numCamFileFileID;
        private NumericUpDown numCamFilePathID;
        private Label lbCamFilePathID;
        private Button btnSave;
    }
}