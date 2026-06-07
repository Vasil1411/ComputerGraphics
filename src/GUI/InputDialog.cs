using System;
using System.Drawing;
using System.Windows.Forms;

namespace Draw
{
    public class InputDialog : Form
    {
        private Label label;
        private TextBox textBox;
        private Button buttonOk;
        private Button buttonCancel;

        public string InputText { get { return textBox.Text; } }

        public InputDialog(string title, string prompt, string defaultValue = "")
        {
            this.Text = title;
            label = new Label() { Left = 20, Top = 20, Text = prompt, AutoSize = true };
            textBox = new TextBox() { Left = 20, Top = 50, Width = 360, Text = defaultValue };
            buttonOk = new Button() { Text = "OK", Left = 220, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            buttonCancel = new Button() { Text = "Cancel", Left = 300, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            buttonOk.Click += (sender, e) => { this.Close(); };
            buttonCancel.Click += (sender, e) => { this.Close(); };

            this.ClientSize = new Size(400, 120);
            this.Controls.AddRange(new Control[] { label, textBox, buttonOk, buttonCancel });
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.AcceptButton = buttonOk;
            this.CancelButton = buttonCancel;
        }

        public static DialogResult Show(string title, string prompt, ref string value)
        {
            using (InputDialog dialog = new InputDialog(title, prompt, value))
            {
                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    value = dialog.InputText;
                }
                return result;
            }
        }
    }
}
