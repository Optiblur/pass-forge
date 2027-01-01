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
                lstGeneratedPasswords.Items.Clear();

                var generator = new PasswordGenerator();
                generator.Length = trackBarLength.Value;
                generator.IncludeLowercase = chkLowercase.Checked;
                generator.IncludeUppercase = chkUppercase.Checked;
                generator.IncludeDigits = chkDigits.Checked;
                generator.IncludeSpecialChars = chkSpecialChars.Checked;

                for (int i = 0; i < trackBarCount.Value; i++)
                {
                    lstGeneratedPasswords.Items.Add(generator.Generate());
                }
                int maxWidth = 0;
                foreach (var item in lstGeneratedPasswords.Items)
                {
                    int itemWidth = TextRenderer.MeasureText(item.ToString(), lstGeneratedPasswords.Font).Width;
                    if (itemWidth > maxWidth)
                        maxWidth = itemWidth;
                }
                lstGeneratedPasswords.HorizontalExtent = maxWidth;
                double entropy = generator.CalculateEntropy();
                lblEntropyValue.Text = $"Entropia: {entropy:F1} bitów";
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Invalid password length",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No options selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (lstGeneratedPasswords.SelectedItem != null)
            {
                Clipboard.SetText(lstGeneratedPasswords.SelectedItem.ToString());
            }
            else
            {
                MessageBox.Show("Select the entry from the list that you want to copy.",
                    "Not selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void trackBarCount_Scroll(object sender, EventArgs e)
        {
            lblCountValue.Text = $"Amount: {trackBarCount.Value}";
        }

        private void btnCopyAll_Click_Click(object sender, EventArgs e)
        {
            if (lstGeneratedPasswords.Items.Count == 0)
            {
                MessageBox.Show("Brak haseł do skopiowania.", "Pusta lista",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StringBuilder allPasswords = new StringBuilder();
            foreach (var item in lstGeneratedPasswords.Items)
            {
                allPasswords.AppendLine(item.ToString());
            }

            Clipboard.SetText(allPasswords.ToString());
        }

        private void btnClearList_Click(object sender, EventArgs e)
        {
            lstGeneratedPasswords.Items.Clear();
        }
    }
}
