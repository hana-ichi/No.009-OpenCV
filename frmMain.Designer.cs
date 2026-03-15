namespace OpenCVStudy
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nudThreshold = new NumericUpDown();
            pictureBox1 = new PictureBox();
            richTextBox1 = new RichTextBox();
            cmbPseudo = new ComboBox();
            btnCreate = new Button();
            nudAreaFilter = new NumericUpDown();
            lblAreaFilter = new Label();
            lblThreshold = new Label();
            lblColorMode = new Label();
            chkContour = new CheckBox();
            chkNumber = new CheckBox();
            lblTime = new Label();
            lblTime2 = new Label();
            nudZoom = new NumericUpDown();
            lblZoom = new Label();
            ((System.ComponentModel.ISupportInitialize)nudThreshold).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAreaFilter).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudZoom).BeginInit();
            SuspendLayout();
            // 
            // nudThreshold
            // 
            nudThreshold.Location = new Point(778, 271);
            nudThreshold.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudThreshold.Name = "nudThreshold";
            nudThreshold.Size = new Size(95, 27);
            nudThreshold.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(400, 400);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(418, 23);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(257, 400);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // cmbPseudo
            // 
            cmbPseudo.FormattingEnabled = true;
            cmbPseudo.Items.AddRange(new object[] { "Gray scale", "Jet", "Plasma", "Magma" });
            cmbPseudo.Location = new Point(778, 223);
            cmbPseudo.Name = "cmbPseudo";
            cmbPseudo.Size = new Size(95, 28);
            cmbPseudo.TabIndex = 3;
            cmbPseudo.Text = "Gray scale";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(778, 37);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(95, 29);
            btnCreate.TabIndex = 4;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            // 
            // nudAreaFilter
            // 
            nudAreaFilter.Location = new Point(778, 318);
            nudAreaFilter.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudAreaFilter.Name = "nudAreaFilter";
            nudAreaFilter.Size = new Size(95, 27);
            nudAreaFilter.TabIndex = 5;
            // 
            // lblAreaFilter
            // 
            lblAreaFilter.AutoSize = true;
            lblAreaFilter.Location = new Point(698, 320);
            lblAreaFilter.Name = "lblAreaFilter";
            lblAreaFilter.Size = new Size(74, 20);
            lblAreaFilter.TabIndex = 6;
            lblAreaFilter.Text = "Area filter";
            // 
            // lblThreshold
            // 
            lblThreshold.AutoSize = true;
            lblThreshold.Location = new Point(698, 273);
            lblThreshold.Name = "lblThreshold";
            lblThreshold.Size = new Size(74, 20);
            lblThreshold.TabIndex = 7;
            lblThreshold.Text = "Threshold";
            // 
            // lblColorMode
            // 
            lblColorMode.AutoSize = true;
            lblColorMode.Location = new Point(684, 226);
            lblColorMode.Name = "lblColorMode";
            lblColorMode.Size = new Size(88, 20);
            lblColorMode.TabIndex = 8;
            lblColorMode.Text = "Color mode";
            // 
            // chkContour
            // 
            chkContour.AutoSize = true;
            chkContour.Location = new Point(778, 81);
            chkContour.Name = "chkContour";
            chkContour.Size = new Size(84, 24);
            chkContour.TabIndex = 9;
            chkContour.Text = "Contour";
            chkContour.UseVisualStyleBackColor = true;
            // 
            // chkNumber
            // 
            chkNumber.AutoSize = true;
            chkNumber.Location = new Point(777, 111);
            chkNumber.Name = "chkNumber";
            chkNumber.Size = new Size(85, 24);
            chkNumber.TabIndex = 10;
            chkNumber.Text = "Number";
            chkNumber.UseVisualStyleBackColor = true;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(778, 370);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(49, 20);
            lblTime.TabIndex = 11;
            lblTime.Text = "Time: ";
            // 
            // lblTime2
            // 
            lblTime2.AutoSize = true;
            lblTime2.Location = new Point(778, 391);
            lblTime2.Name = "lblTime2";
            lblTime2.Size = new Size(49, 20);
            lblTime2.TabIndex = 12;
            lblTime2.Text = "Time: ";
            // 
            // nudZoom
            // 
            nudZoom.Location = new Point(777, 176);
            nudZoom.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            nudZoom.Name = "nudZoom";
            nudZoom.Size = new Size(95, 27);
            nudZoom.TabIndex = 13;
            // 
            // lblZoom
            // 
            lblZoom.AutoSize = true;
            lblZoom.Location = new Point(722, 178);
            lblZoom.Name = "lblZoom";
            lblZoom.Size = new Size(49, 20);
            lblZoom.TabIndex = 14;
            lblZoom.Text = "Zoom";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 450);
            Controls.Add(lblZoom);
            Controls.Add(nudZoom);
            Controls.Add(lblTime2);
            Controls.Add(lblTime);
            Controls.Add(chkNumber);
            Controls.Add(chkContour);
            Controls.Add(lblColorMode);
            Controls.Add(lblThreshold);
            Controls.Add(lblAreaFilter);
            Controls.Add(nudAreaFilter);
            Controls.Add(btnCreate);
            Controls.Add(cmbPseudo);
            Controls.Add(richTextBox1);
            Controls.Add(pictureBox1);
            Controls.Add(nudThreshold);
            Name = "frmMain";
            Text = "OpenCV study";
            ((System.ComponentModel.ISupportInitialize)nudThreshold).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAreaFilter).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudZoom).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudThreshold;
        private PictureBox pictureBox1;
        private RichTextBox richTextBox1;
        private ComboBox cmbPseudo;
        private Button btnCreate;
        private NumericUpDown nudAreaFilter;
        private Label lblAreaFilter;
        private Label lblThreshold;
        private Label lblColorMode;
        private CheckBox chkContour;
        private CheckBox chkNumber;
        private Label lblTime;
        private Label lblTime2;
        private NumericUpDown nudZoom;
        private Label lblZoom;
    }
}
