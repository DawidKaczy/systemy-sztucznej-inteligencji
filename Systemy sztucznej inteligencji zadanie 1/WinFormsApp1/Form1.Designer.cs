namespace WinFormsApp1
{
    partial class Form1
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
            label1 = new Label();
            numericLiczbaGrup = new NumericUpDown();
            buttonWczytaj = new Button();
            labelPlik = new Label();
            label2 = new Label();
            comboMiara = new ComboBox();
            buttonStart = new Button();
            picturePrzed = new PictureBox();
            picturePo = new PictureBox();
            numericIteracje = new NumericUpDown();
            label3 = new Label();
            checkBoxStaleIteracje = new CheckBox();
            numericIteracjev2 = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericLiczbaGrup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picturePrzed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picturePo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracjev2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(398, 26);
            label1.Name = "label1";
            label1.Size = new Size(85, 15);
            label1.TabIndex = 0;
            label1.Text = "Liczba grup (k)";
            // 
            // numericLiczbaGrup
            // 
            numericLiczbaGrup.Location = new Point(398, 44);
            numericLiczbaGrup.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numericLiczbaGrup.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericLiczbaGrup.Name = "numericLiczbaGrup";
            numericLiczbaGrup.Size = new Size(140, 23);
            numericLiczbaGrup.TabIndex = 1;
            numericLiczbaGrup.Value = new decimal(new int[] { 2, 0, 0, 0 });
            numericLiczbaGrup.ValueChanged += numericLiczbaGrup_ValueChanged;
            // 
            // buttonWczytaj
            // 
            buttonWczytaj.Location = new Point(398, 110);
            buttonWczytaj.Name = "buttonWczytaj";
            buttonWczytaj.Size = new Size(140, 23);
            buttonWczytaj.TabIndex = 2;
            buttonWczytaj.Text = "Wczytaj plik csv";
            buttonWczytaj.UseVisualStyleBackColor = true;
            buttonWczytaj.Click += buttonWczytaj_Click;
            // 
            // labelPlik
            // 
            labelPlik.AutoSize = true;
            labelPlik.BackColor = Color.Transparent;
            labelPlik.ForeColor = Color.Red;
            labelPlik.Location = new Point(415, 136);
            labelPlik.Name = "labelPlik";
            labelPlik.Size = new Size(107, 15);
            labelPlik.TabIndex = 3;
            labelPlik.Text = "Nie wczytano pliku";
            labelPlik.Click += labelPlik_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(648, 26);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 4;
            label2.Text = "Miara odległości";
            label2.Click += label2_Click;
            // 
            // comboMiara
            // 
            comboMiara.FormattingEnabled = true;
            comboMiara.Location = new Point(648, 44);
            comboMiara.Name = "comboMiara";
            comboMiara.Size = new Size(140, 23);
            comboMiara.TabIndex = 5;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(648, 110);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(140, 23);
            buttonStart.TabIndex = 6;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // picturePrzed
            // 
            picturePrzed.BorderStyle = BorderStyle.FixedSingle;
            picturePrzed.Location = new Point(12, 262);
            picturePrzed.Name = "picturePrzed";
            picturePrzed.Size = new Size(595, 395);
            picturePrzed.TabIndex = 7;
            picturePrzed.TabStop = false;
            // 
            // picturePo
            // 
            picturePo.BorderStyle = BorderStyle.FixedSingle;
            picturePo.Location = new Point(613, 262);
            picturePo.Name = "picturePo";
            picturePo.Size = new Size(573, 395);
            picturePo.TabIndex = 8;
            picturePo.TabStop = false;
            // 
            // numericIteracje
            // 
            numericIteracje.Enabled = false;
            numericIteracje.Location = new Point(451, 192);
            numericIteracje.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numericIteracje.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericIteracje.Name = "numericIteracje";
            numericIteracje.Size = new Size(120, 23);
            numericIteracje.TabIndex = 9;
            numericIteracje.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Enabled = false;
            label3.Location = new Point(563, 174);
            label3.Name = "label3";
            label3.Size = new Size(78, 15);
            label3.TabIndex = 10;
            label3.Text = "Liczba iteracji";
            label3.Click += label3_Click;
            // 
            // checkBoxStaleIteracje
            // 
            checkBoxStaleIteracje.AutoSize = true;
            checkBoxStaleIteracje.Location = new Point(540, 221);
            checkBoxStaleIteracje.Name = "checkBoxStaleIteracje";
            checkBoxStaleIteracje.Size = new Size(122, 19);
            checkBoxStaleIteracje.TabIndex = 11;
            checkBoxStaleIteracje.Text = "Stała liczba iteracji";
            checkBoxStaleIteracje.UseVisualStyleBackColor = true;
            checkBoxStaleIteracje.CheckedChanged += checkBoxStaleIteracje_CheckedChanged;
            // 
            // numericIteracjev2
            // 
            numericIteracjev2.Enabled = false;
            numericIteracjev2.Location = new Point(613, 192);
            numericIteracjev2.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numericIteracjev2.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericIteracjev2.Name = "numericIteracjev2";
            numericIteracjev2.Size = new Size(120, 23);
            numericIteracjev2.TabIndex = 12;
            numericIteracjev2.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1198, 669);
            Controls.Add(numericIteracjev2);
            Controls.Add(checkBoxStaleIteracje);
            Controls.Add(label3);
            Controls.Add(numericIteracje);
            Controls.Add(picturePo);
            Controls.Add(picturePrzed);
            Controls.Add(buttonStart);
            Controls.Add(comboMiara);
            Controls.Add(label2);
            Controls.Add(labelPlik);
            Controls.Add(buttonWczytaj);
            Controls.Add(numericLiczbaGrup);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numericLiczbaGrup).EndInit();
            ((System.ComponentModel.ISupportInitialize)picturePrzed).EndInit();
            ((System.ComponentModel.ISupportInitialize)picturePo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracjev2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private NumericUpDown numericLiczbaGrup;
        private Button buttonWczytaj;
        private Label labelPlik;
        private Label label2;
        private ComboBox comboMiara;
        private Button buttonStart;
        private PictureBox picturePrzed;
        private PictureBox picturePo;
        private NumericUpDown numericIteracje;
        private Label label3;
        private CheckBox checkBoxStaleIteracje;
        private NumericUpDown numericIteracjev2;
    }
}
