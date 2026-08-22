using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PassForge
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            lblLengthValue.Text = $"Length: {trackBarLength.Value}";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
            var generator = new PasswordGenerator();

            generator.Length = trackBarLength.Value;
            generator.IncludeLowercase = chkLowercase.Checked;
            generator.IncludeUppercase = chkUppercase.Checked;
            generator.IncludeDigits = chkDigits.Checked;
            generator.IncludeSpecialChars = chkSpecialChars.Checked;

            txtGeneratedPassword.Text = generator.Generate();
            }
            catch(ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Invalid password length", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No options selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeneratedPassword.Text))
            {
                Clipboard.SetText(txtGeneratedPassword.Text);
            }
        }
    }
}
