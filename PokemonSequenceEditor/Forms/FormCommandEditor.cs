using PokemonSequenceEditor.Models.Attributes;
using PokemonSequenceEditor.Models.Editor;
using PokemonSequenceEditor.Utils;
using System.Numerics;
using System.Reflection;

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
            InitializeSubCommandFields(command);
        }

        private void InitializeFormFields(EditorSequenceFileCommand command)
        {
            Text = $"{command.Name} Command Editor";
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

        private void InitializeSubCommandFields(EditorSequenceFileCommand command)
        {
            SuspendLayout();
            var properties = command.Metadata.Parameters.Select(p => p.Property).ToList();

            int addedProperties = 0;

            for (int i=0; i<properties.Count; i++)
            {
                var property = properties[i];

                if (property.PropertyType.Equals(typeof(string)))
                    InitializeStringFields(command, property, addedProperties);
                else if (property.PropertyType.Equals(typeof(float)))
                    InitializeFloatFields(command, property, addedProperties);
                else if (property.PropertyType.Equals(typeof(int)))
                    InitializeIntFields(command, property, addedProperties);
                else if (property.PropertyType.Equals(typeof(bool)))
                    InitializeBoolFields(command, property, addedProperties);
                else if (property.PropertyType.Equals(typeof(Vector3)))
                    InitializeVector3Fields(command, property, addedProperties);
                else if (property.PropertyType.Equals(typeof(bool[])))
                    InitializeBoolArrayFields(command, property, addedProperties);
                else if (property.PropertyType.IsEnum)
                    InitializeEnumFields(command, property, addedProperties);
                else
                {
                    MessageBox.Show($"No handling exists for type {property.PropertyType}. Property {property.Name} ignored.", "Properties", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    continue;
                }

                addedProperties++;
            }

            // Adjust Save button and form to fit new controls
            btnSave.TabIndex += Controls.Count;
            btnSave.Location = new Point(btnSave.Location.X,
                                         btnSave.Location.Y + (addedProperties * Constants.CommandEditor.PropertiesFullSize.Height));
            this.MinimumSize = new Size(this.MinimumSize.Width,
                                        this.MinimumSize.Height + (addedProperties * Constants.CommandEditor.PropertiesFullSize.Height));
            this.MaximumSize = this.MinimumSize;
            this.Size = this.MinimumSize;

            ResumeLayout(false);
        }

        private void InitializeLabelOfField(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            var label = new Label();
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleRight;
            label.Name = $"lb{property.Name}";
            label.TabIndex = Controls.Count - 1;
            label.Text = $"{property.GetCustomAttribute<CommandValueNameAttribute>()?.Name ?? property.Name}:";
            label.Location = new Point(Constants.CommandEditor.PropertiesNameLocation.X,
                                       Constants.CommandEditor.PropertiesNameLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            label.Size = Constants.CommandEditor.PropertiesNameSize;
            Controls.Add(label);
        }

        private void InitializeStringFields(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            InitializeLabelOfField(command, property, index);

            var txtField = new TextBox();
            txtField.Location = new Point(Constants.CommandEditor.PropertiesValueLocation.X,
                                          Constants.CommandEditor.PropertiesValueLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            txtField.Name = $"txt{property.Name}";
            txtField.Size = Constants.CommandEditor.PropertiesTextBoxSize;
            txtField.TabIndex = Controls.Count - 1;
            txtField.Text = property.GetValue(command) as string;

            Controls.Add(txtField);
        }

        private void InitializeFloatFields(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            InitializeLabelOfField(command, property, index);

            var numField = new NumericUpDown();
            numField.Location = new Point(Constants.CommandEditor.PropertiesValueLocation.X,
                                          Constants.CommandEditor.PropertiesValueLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            numField.Name = $"num{property.Name}";
            numField.Size = Constants.CommandEditor.PropertiesNumFieldSize;
            numField.TabIndex = Controls.Count - 1;
            numField.DecimalPlaces = 6;
            numField.Minimum = (decimal)-10000.0f;
            numField.Maximum = (decimal)10000.0f;
            numField.Increment = 1;
            numField.Value = Convert.ToDecimal(property.GetValue(command));

            Controls.Add(numField);
        }

        private void InitializeIntFields(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            InitializeLabelOfField(command, property, index);

            var numField = new NumericUpDown();
            numField.Location = new Point(Constants.CommandEditor.PropertiesValueLocation.X,
                                          Constants.CommandEditor.PropertiesValueLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            numField.Name = $"num{property.Name}";
            numField.Size = Constants.CommandEditor.PropertiesNumFieldSize;
            numField.TabIndex = Controls.Count - 1;
            numField.Minimum = int.MinValue;
            numField.Maximum = int.MaxValue;
            numField.Value = (int)property.GetValue(command);

            Controls.Add(numField);
        }

        private void InitializeBoolFields(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            InitializeLabelOfField(command, property, index);

            var checkBox = new CheckBox();
            checkBox.Location = new Point(Constants.CommandEditor.PropertiesValueLocation.X,
                                          Constants.CommandEditor.PropertiesValueLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            checkBox.Name = $"check{property.Name}";
            checkBox.TabIndex = Controls.Count - 1;
            checkBox.Text = string.Empty;
            checkBox.Size = Constants.CommandEditor.PropertiesCheckBoxSize;
            checkBox.CheckAlign = ContentAlignment.MiddleLeft;
            checkBox.Checked = (bool)property.GetValue(command);

            Controls.Add(checkBox);
        }

        private void InitializeVector3Fields(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            InitializeLabelOfField(command, property, index);

            var vector = (Vector3)property.GetValue(command);

            var numField1 = new NumericUpDown();
            numField1.Location = new Point(Constants.CommandEditor.PropertiesValueLocation.X,
                                          Constants.CommandEditor.PropertiesValueLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            numField1.Name = $"num{property.Name}1";
            numField1.Size = Constants.CommandEditor.PropertiesVector3NumFieldXSize;
            numField1.TabIndex = Controls.Count - 1;
            numField1.DecimalPlaces = 6;
            numField1.Minimum = (decimal)-10000.0f;
            numField1.Maximum = (decimal)10000.0f;
            numField1.Increment = 1;
            numField1.Value = Convert.ToDecimal(vector.X);

            Controls.Add(numField1);

            var numField2 = new NumericUpDown();
            numField2.Location = new Point(Constants.CommandEditor.PropertiesVector3NumFieldYLocation.X,
                                          Constants.CommandEditor.PropertiesVector3NumFieldYLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            numField2.Name = $"num{property.Name}2";
            numField2.Size = Constants.CommandEditor.PropertiesVector3NumFieldYSize;
            numField2.TabIndex = Controls.Count - 1;
            numField2.DecimalPlaces = 6;
            numField2.Minimum = (decimal)-10000.0f;
            numField2.Maximum = (decimal)10000.0f;
            numField2.Increment = 1;
            numField2.Value = Convert.ToDecimal(vector.Y);

            Controls.Add(numField2);

            var numField3 = new NumericUpDown();
            numField3.Location = new Point(Constants.CommandEditor.PropertiesVector3NumFieldZLocation.X,
                                          Constants.CommandEditor.PropertiesVector3NumFieldZLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            numField3.Name = $"num{property.Name}3";
            numField3.Size = Constants.CommandEditor.PropertiesVector3NumFieldZSize;
            numField3.TabIndex = Controls.Count - 1;
            numField3.DecimalPlaces = 6;
            numField3.Minimum = (decimal)-10000.0f;
            numField3.Maximum = (decimal)10000.0f;
            numField3.Increment = 1;
            numField3.Value = Convert.ToDecimal(vector.Z);

            Controls.Add(numField3);
        }

        private void InitializeBoolArrayFields(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            InitializeLabelOfField(command, property, index);

            var arr = (bool[])property.GetValue(command);

            var checkBox1 = new CheckBox();
            checkBox1.Location = new Point(Constants.CommandEditor.PropertiesValueLocation.X,
                                          Constants.CommandEditor.PropertiesValueLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            checkBox1.Name = $"check{property.Name}1";
            checkBox1.TabIndex = Controls.Count - 1;
            checkBox1.Text = string.Empty;
            checkBox1.Size = Constants.CommandEditor.PropertiesCheckBoxSize;
            checkBox1.CheckAlign = ContentAlignment.MiddleLeft;
            checkBox1.Checked = arr[0];

            Controls.Add(checkBox1);

            var checkBox2 = new CheckBox();
            checkBox2.Location = new Point(Constants.CommandEditor.PropertiesBoolArrayCheck2Location.X,
                                          Constants.CommandEditor.PropertiesBoolArrayCheck2Location.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            checkBox2.Name = $"check{property.Name}2";
            checkBox2.TabIndex = Controls.Count - 1;
            checkBox2.Text = string.Empty;
            checkBox2.Size = Constants.CommandEditor.PropertiesCheckBoxSize;
            checkBox2.CheckAlign = ContentAlignment.MiddleLeft;
            checkBox2.Checked = arr[1];

            Controls.Add(checkBox2);

            var checkBox3 = new CheckBox();
            checkBox3.Location = new Point(Constants.CommandEditor.PropertiesBoolArrayCheck3Location.X,
                                          Constants.CommandEditor.PropertiesBoolArrayCheck3Location.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            checkBox3.Name = $"check{property.Name}3";
            checkBox3.TabIndex = Controls.Count - 1;
            checkBox3.Text = string.Empty;
            checkBox3.Size = Constants.CommandEditor.PropertiesCheckBoxSize;
            checkBox3.CheckAlign = ContentAlignment.MiddleLeft;
            checkBox3.Checked = arr[2];

            Controls.Add(checkBox3);
        }

        private void InitializeEnumFields(EditorSequenceFileCommand command, PropertyInfo property, int index)
        {
            InitializeLabelOfField(command, property, index);

            var propertyType = property.PropertyType;

            var comboBox = new ComboBox();
            comboBox.Location = new Point(Constants.CommandEditor.PropertiesValueLocation.X,
                                          Constants.CommandEditor.PropertiesValueLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            comboBox.Name = $"combo{property.Name}";
            comboBox.Size = Constants.CommandEditor.PropertiesEnumComboBoxSize;
            comboBox.TabIndex = Controls.Count - 1;
            comboBox.Items.Add("(other)");
            comboBox.Items.AddRange(property.PropertyType.GetEnumNames());
            if (property.PropertyType.IsEnumDefined(property.GetValue(command)))
                comboBox.SelectedItem = property.PropertyType.GetEnumName(property.GetValue(command));
            else
                comboBox.SelectedIndex = 0;
            comboBox.SelectedIndexChanged += comboEnum_SelectedIndexChanged;

            Controls.Add(comboBox);

            var numField = new NumericUpDown();
            numField.Location = new Point(Constants.CommandEditor.PropertiesEnumNumFieldLocation.X,
                                          Constants.CommandEditor.PropertiesEnumNumFieldLocation.Y + (Constants.CommandEditor.PropertiesFullSize.Height * index));
            numField.Name = $"num{property.Name}";
            numField.Size = Constants.CommandEditor.PropertiesEnumNumFieldSize;
            numField.TabIndex = Controls.Count - 1;
            numField.Minimum = int.MinValue;
            numField.Maximum = int.MaxValue;
            numField.Value = (int)property.GetValue(command);
            numField.Enabled = comboBox.SelectedIndex == 0;

            Controls.Add(numField);
        }

        private void SaveSubCommandFields()
        {
            var properties = _command.SubCommandProperties;

            foreach (var property in properties)
            {
                if (property.PropertyType.Equals(typeof(string)))
                    property.SetValue(_command, GetTextBoxValue(property));
                else if (property.PropertyType.Equals(typeof(float)))
                    property.SetValue(_command, GetFloatNumValue(property));
                else if (property.PropertyType.Equals(typeof(int)))
                    property.SetValue(_command, GetIntNumValue(property));
                else if (property.PropertyType.Equals(typeof(bool)))
                    property.SetValue(_command, GetCheckBoxValue(property));
                else if (property.PropertyType.Equals(typeof(Vector3)))
                    property.SetValue(_command, GetVector3NumValue(property));
                else if (property.PropertyType.Equals(typeof(bool[])))
                    property.SetValue(_command, GetCheckBoxesValue(property));
                else if (property.PropertyType.IsEnum)
                    property.SetValue(_command, GetEnumValue(property));
                else
                {
                    MessageBox.Show($"No handling exists for type {property.PropertyType}. Property {property.Name} ignored.", "Properties", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    continue;
                }
            }
        }

        private string GetTextBoxValue(PropertyInfo property) => (Controls[$"txt{property.Name}"] as TextBox).Text;
        private float GetFloatNumValue(PropertyInfo property) => (float)(Controls[$"num{property.Name}"] as NumericUpDown).Value;
        private int GetIntNumValue(PropertyInfo property) => (int)(Controls[$"num{property.Name}"] as NumericUpDown).Value;
        private bool GetCheckBoxValue(PropertyInfo property) => (Controls[$"check{property.Name}"] as CheckBox).Checked;
        private Vector3 GetVector3NumValue(PropertyInfo property) => new Vector3(
            (float)(Controls[$"num{property.Name}1"] as NumericUpDown).Value,
            (float)(Controls[$"num{property.Name}2"] as NumericUpDown).Value,
            (float)(Controls[$"num{property.Name}3"] as NumericUpDown).Value);
        private bool[] GetCheckBoxesValue(PropertyInfo property) => [
            (Controls[$"check{property.Name}1"] as CheckBox).Checked,
            (Controls[$"check{property.Name}2"] as CheckBox).Checked,
            (Controls[$"check{property.Name}3"] as CheckBox).Checked];

        private object GetEnumValue(PropertyInfo property)
        {
            var comboBox = Controls[$"combo{property.Name}"] as ComboBox;
            var numField = Controls[$"num{property.Name}"] as NumericUpDown;
            if (comboBox.SelectedIndex == 0)
                return (int)numField.Value;
            else
                return property.PropertyType.GetEnumValues().GetValue(comboBox.SelectedIndex - 1);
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

            SaveSubCommandFields();

            DialogResult = DialogResult.OK;
        }

        private void comboEnum_SelectedIndexChanged(object sender, EventArgs e)
        {
            var comboBox = sender as ComboBox;
            var numField = Controls[$"num{comboBox.Name[5..]}"] as NumericUpDown;

            numField.Enabled = comboBox.SelectedIndex == 0;
        }
    }
}
