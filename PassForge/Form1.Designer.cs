namespace PassForge
{
    partial class MainForm
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnCopy = new System.Windows.Forms.Button();
            this.trackBarLength = new System.Windows.Forms.TrackBar();
            this.lblLengthValue = new System.Windows.Forms.Label();
            this.chkLowercase = new System.Windows.Forms.CheckBox();
            this.chkUppercase = new System.Windows.Forms.CheckBox();
            this.chkDigits = new System.Windows.Forms.CheckBox();
            this.chkSpecialChars = new System.Windows.Forms.CheckBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblCountValue = new System.Windows.Forms.Label();
            this.trackBarCount = new System.Windows.Forms.TrackBar();
            this.lstGeneratedPasswords = new System.Windows.Forms.ListBox();
            this.btnCopyAll_Click = new System.Windows.Forms.Button();
            this.btnClearList = new System.Windows.Forms.Button();
            this.lblEntropyValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarCount)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnCopy.ForeColor = System.Drawing.Color.White;
            this.btnCopy.Location = new System.Drawing.Point(669, 76);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(83, 39);
            this.btnCopy.TabIndex = 1;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // trackBarLength
            // 
            this.trackBarLength.Location = new System.Drawing.Point(41, 76);
            this.trackBarLength.Maximum = 64;
            this.trackBarLength.Minimum = 4;
            this.trackBarLength.Name = "trackBarLength";
            this.trackBarLength.Size = new System.Drawing.Size(496, 45);
            this.trackBarLength.TabIndex = 2;
            this.trackBarLength.Value = 12;
            this.trackBarLength.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // lblLengthValue
            // 
            this.lblLengthValue.AutoSize = true;
            this.lblLengthValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblLengthValue.Location = new System.Drawing.Point(36, 31);
            this.lblLengthValue.Name = "lblLengthValue";
            this.lblLengthValue.Size = new System.Drawing.Size(114, 25);
            this.lblLengthValue.TabIndex = 3;
            this.lblLengthValue.Text = "Length: 12";
            // 
            // chkLowercase
            // 
            this.chkLowercase.AutoSize = true;
            this.chkLowercase.Checked = true;
            this.chkLowercase.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLowercase.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkLowercase.Location = new System.Drawing.Point(76, 255);
            this.chkLowercase.Name = "chkLowercase";
            this.chkLowercase.Size = new System.Drawing.Size(185, 29);
            this.chkLowercase.TabIndex = 4;
            this.chkLowercase.Text = "Lowercase (a-z)";
            this.chkLowercase.UseVisualStyleBackColor = true;
            // 
            // chkUppercase
            // 
            this.chkUppercase.AutoSize = true;
            this.chkUppercase.Checked = true;
            this.chkUppercase.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUppercase.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkUppercase.Location = new System.Drawing.Point(76, 309);
            this.chkUppercase.Name = "chkUppercase";
            this.chkUppercase.Size = new System.Drawing.Size(189, 29);
            this.chkUppercase.TabIndex = 5;
            this.chkUppercase.Text = "Uppercase (A-Z)";
            this.chkUppercase.UseVisualStyleBackColor = true;
            // 
            // chkDigits
            // 
            this.chkDigits.AutoSize = true;
            this.chkDigits.Checked = true;
            this.chkDigits.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDigits.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkDigits.Location = new System.Drawing.Point(414, 255);
            this.chkDigits.Name = "chkDigits";
            this.chkDigits.Size = new System.Drawing.Size(136, 29);
            this.chkDigits.TabIndex = 6;
            this.chkDigits.Text = "Digits (0-9)";
            this.chkDigits.UseVisualStyleBackColor = true;
            // 
            // chkSpecialChars
            // 
            this.chkSpecialChars.AutoSize = true;
            this.chkSpecialChars.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkSpecialChars.Location = new System.Drawing.Point(402, 309);
            this.chkSpecialChars.Name = "chkSpecialChars";
            this.chkSpecialChars.Size = new System.Drawing.Size(173, 29);
            this.chkSpecialChars.TabIndex = 7;
            this.chkSpecialChars.Text = "Special (!@#$)";
            this.chkSpecialChars.UseVisualStyleBackColor = true;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.btnGenerate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(160)))));
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(133, 369);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(325, 51);
            this.btnGenerate.TabIndex = 8;
            this.btnGenerate.Text = "Generate Password";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblCountValue
            // 
            this.lblCountValue.AutoSize = true;
            this.lblCountValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCountValue.Location = new System.Drawing.Point(36, 137);
            this.lblCountValue.Name = "lblCountValue";
            this.lblCountValue.Size = new System.Drawing.Size(109, 25);
            this.lblCountValue.TabIndex = 9;
            this.lblCountValue.Text = "Amount: 1";
            // 
            // trackBarCount
            // 
            this.trackBarCount.Location = new System.Drawing.Point(41, 184);
            this.trackBarCount.Maximum = 32;
            this.trackBarCount.Minimum = 1;
            this.trackBarCount.Name = "trackBarCount";
            this.trackBarCount.Size = new System.Drawing.Size(496, 45);
            this.trackBarCount.TabIndex = 10;
            this.trackBarCount.Value = 1;
            this.trackBarCount.Scroll += new System.EventHandler(this.trackBarCount_Scroll);
            // 
            // lstGeneratedPasswords
            // 
            this.lstGeneratedPasswords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lstGeneratedPasswords.FormattingEnabled = true;
            this.lstGeneratedPasswords.HorizontalScrollbar = true;
            this.lstGeneratedPasswords.ItemHeight = 20;
            this.lstGeneratedPasswords.Location = new System.Drawing.Point(758, 12);
            this.lstGeneratedPasswords.Name = "lstGeneratedPasswords";
            this.lstGeneratedPasswords.Size = new System.Drawing.Size(324, 464);
            this.lstGeneratedPasswords.TabIndex = 11;
            // 
            // btnCopyAll_Click
            // 
            this.btnCopyAll_Click.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.btnCopyAll_Click.FlatAppearance.BorderSize = 0;
            this.btnCopyAll_Click.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyAll_Click.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnCopyAll_Click.ForeColor = System.Drawing.Color.White;
            this.btnCopyAll_Click.Location = new System.Drawing.Point(618, 121);
            this.btnCopyAll_Click.Name = "btnCopyAll_Click";
            this.btnCopyAll_Click.Size = new System.Drawing.Size(134, 39);
            this.btnCopyAll_Click.TabIndex = 12;
            this.btnCopyAll_Click.Text = "Copy ALL";
            this.btnCopyAll_Click.UseVisualStyleBackColor = false;
            this.btnCopyAll_Click.Click += new System.EventHandler(this.btnCopyAll_Click_Click);
            // 
            // btnClearList
            // 
            this.btnClearList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.btnClearList.FlatAppearance.BorderSize = 0;
            this.btnClearList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearList.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnClearList.ForeColor = System.Drawing.Color.White;
            this.btnClearList.Location = new System.Drawing.Point(618, 166);
            this.btnClearList.Name = "btnClearList";
            this.btnClearList.Size = new System.Drawing.Size(134, 39);
            this.btnClearList.TabIndex = 13;
            this.btnClearList.Text = "Clear List";
            this.btnClearList.UseVisualStyleBackColor = false;
            this.btnClearList.Click += new System.EventHandler(this.btnClearList_Click);
            // 
            // lblEntropyValue
            // 
            this.lblEntropyValue.AutoSize = true;
            this.lblEntropyValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblEntropyValue.Location = new System.Drawing.Point(519, 12);
            this.lblEntropyValue.Name = "lblEntropyValue";
            this.lblEntropyValue.Size = new System.Drawing.Size(114, 25);
            this.lblEntropyValue.TabIndex = 15;
            this.lblEntropyValue.Text = "Length: 12";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1094, 504);
            this.Controls.Add(this.lblEntropyValue);
            this.Controls.Add(this.btnClearList);
            this.Controls.Add(this.btnCopyAll_Click);
            this.Controls.Add(this.lstGeneratedPasswords);
            this.Controls.Add(this.trackBarCount);
            this.Controls.Add(this.lblCountValue);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.chkSpecialChars);
            this.Controls.Add(this.chkDigits);
            this.Controls.Add(this.chkUppercase);
            this.Controls.Add(this.chkLowercase);
            this.Controls.Add(this.lblLengthValue);
            this.Controls.Add(this.trackBarLength);
            this.Controls.Add(this.btnCopy);
            this.ForeColor = System.Drawing.Color.Gainsboro;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PassForge — Password & PIN Generator";
            ((System.ComponentModel.ISupportInitialize)(this.trackBarLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarCount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.TrackBar trackBarLength;
        private System.Windows.Forms.Label lblLengthValue;
        private System.Windows.Forms.CheckBox chkLowercase;
        private System.Windows.Forms.CheckBox chkUppercase;
        private System.Windows.Forms.CheckBox chkDigits;
        private System.Windows.Forms.CheckBox chkSpecialChars;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblCountValue;
        private System.Windows.Forms.TrackBar trackBarCount;
        private System.Windows.Forms.ListBox lstGeneratedPasswords;
        private System.Windows.Forms.Button btnCopyAll_Click;
        private System.Windows.Forms.Button btnClearList;
        private System.Windows.Forms.Label lblEntropyValue;
    }
}

