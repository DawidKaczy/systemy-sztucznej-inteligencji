namespace SSI___lab2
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
            numericN = new NumericUpDown();
            label2 = new Label();
            numericRinercji = new NumericUpDown();
            label3 = new Label();
            numericRglob = new NumericUpDown();
            label4 = new Label();
            numericRlok = new NumericUpDown();
            label5 = new Label();
            numericIteracje = new NumericUpDown();
            label6 = new Label();
            numericZakresMin = new NumericUpDown();
            label7 = new Label();
            numericZakresMax = new NumericUpDown();
            buttonStart = new Button();
            labelKrok = new Label();
            trackKrok = new TrackBar();
            labelKrokWartosc = new Label();
            pictureWykres = new PictureBox();
            textLog = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericRinercji).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericRglob).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericRlok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackKrok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureWykres).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 43);
            label1.Name = "label1";
            label1.Size = new Size(16, 15);
            label1.TabIndex = 0;
            label1.Text = "N";
            // 
            // numericN
            // 
            numericN.Location = new Point(19, 61);
            numericN.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericN.Name = "numericN";
            numericN.Size = new Size(103, 23);
            numericN.TabIndex = 1;
            numericN.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(128, 43);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 2;
            label2.Text = "Rinercji";
            // 
            // numericRinercji
            // 
            numericRinercji.DecimalPlaces = 2;
            numericRinercji.Location = new Point(128, 61);
            numericRinercji.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericRinercji.Name = "numericRinercji";
            numericRinercji.Size = new Size(103, 23);
            numericRinercji.TabIndex = 3;
            numericRinercji.Value = new decimal(new int[] { 2, 0, 0, 65536 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(237, 43);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 4;
            label3.Text = "Rglob";
            // 
            // numericRglob
            // 
            numericRglob.DecimalPlaces = 2;
            numericRglob.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericRglob.Location = new Point(237, 61);
            numericRglob.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericRglob.Name = "numericRglob";
            numericRglob.Size = new Size(103, 23);
            numericRglob.TabIndex = 5;
            numericRglob.Value = new decimal(new int[] { 3, 0, 0, 65536 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(346, 43);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 6;
            label4.Text = "Rlok";
            // 
            // numericRlok
            // 
            numericRlok.DecimalPlaces = 2;
            numericRlok.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericRlok.Location = new Point(346, 61);
            numericRlok.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numericRlok.Name = "numericRlok";
            numericRlok.Size = new Size(103, 23);
            numericRlok.TabIndex = 7;
            numericRlok.Value = new decimal(new int[] { 3, 0, 0, 65536 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(455, 43);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 8;
            label5.Text = "Iteracje";
            // 
            // numericIteracje
            // 
            numericIteracje.Location = new Point(455, 61);
            numericIteracje.Name = "numericIteracje";
            numericIteracje.Size = new Size(103, 23);
            numericIteracje.TabIndex = 9;
            numericIteracje.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(564, 43);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 10;
            label6.Text = "ZakresMin";
            // 
            // numericZakresMin
            // 
            numericZakresMin.Location = new Point(564, 61);
            numericZakresMin.Name = "numericZakresMin";
            numericZakresMin.Size = new Size(103, 23);
            numericZakresMin.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(673, 43);
            label7.Name = "label7";
            label7.Size = new Size(63, 15);
            label7.TabIndex = 12;
            label7.Text = "ZakresMax";
            // 
            // numericZakresMax
            // 
            numericZakresMax.Location = new Point(673, 61);
            numericZakresMax.Name = "numericZakresMax";
            numericZakresMax.Size = new Size(103, 23);
            numericZakresMax.TabIndex = 13;
            numericZakresMax.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(782, 58);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(75, 28);
            buttonStart.TabIndex = 14;
            buttonStart.Text = "START";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // labelKrok
            // 
            labelKrok.AutoSize = true;
            labelKrok.Location = new Point(19, 100);
            labelKrok.Name = "labelKrok";
            labelKrok.Size = new Size(93, 15);
            labelKrok.TabIndex = 17;
            labelKrok.Text = "Krok wizualizacji";
            // 
            // trackKrok
            // 
            trackKrok.Location = new Point(118, 100);
            trackKrok.Name = "trackKrok";
            trackKrok.Size = new Size(549, 45);
            trackKrok.TabIndex = 18;
            trackKrok.TickStyle = TickStyle.None;
            // 
            // labelKrokWartosc
            // 
            labelKrokWartosc.AutoSize = true;
            labelKrokWartosc.Location = new Point(673, 100);
            labelKrokWartosc.Name = "labelKrokWartosc";
            labelKrokWartosc.Size = new Size(48, 15);
            labelKrokWartosc.TabIndex = 19;
            labelKrokWartosc.Text = "krok: —";
            // 
            // pictureWykres
            // 
            pictureWykres.BorderStyle = BorderStyle.FixedSingle;
            pictureWykres.Location = new Point(12, 151);
            pictureWykres.Name = "pictureWykres";
            pictureWykres.Size = new Size(845, 500);
            pictureWykres.TabIndex = 15;
            pictureWykres.TabStop = false;
            // 
            // textLog
            // 
            textLog.Location = new Point(12, 657);
            textLog.Multiline = true;
            textLog.Name = "textLog";
            textLog.ScrollBars = ScrollBars.Vertical;
            textLog.Size = new Size(845, 153);
            textLog.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(874, 822);
            Controls.Add(labelKrokWartosc);
            Controls.Add(trackKrok);
            Controls.Add(labelKrok);
            Controls.Add(textLog);
            Controls.Add(pictureWykres);
            Controls.Add(buttonStart);
            Controls.Add(numericZakresMax);
            Controls.Add(label7);
            Controls.Add(numericZakresMin);
            Controls.Add(label6);
            Controls.Add(numericIteracje);
            Controls.Add(label5);
            Controls.Add(numericRlok);
            Controls.Add(label4);
            Controls.Add(numericRglob);
            Controls.Add(label3);
            Controls.Add(numericRinercji);
            Controls.Add(label2);
            Controls.Add(numericN);
            Controls.Add(label1);
            Name = "Form1";
            Text = "PSO - problem 2D";
            ((System.ComponentModel.ISupportInitialize)numericN).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericRinercji).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericRglob).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericRlok).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackKrok).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureWykres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numericN;
        private Label label2;
        private NumericUpDown numericRinercji;
        private Label label3;
        private NumericUpDown numericRglob;
        private Label label4;
        private NumericUpDown numericRlok;
        private Label label5;
        private NumericUpDown numericIteracje;
        private Label label6;
        private NumericUpDown numericZakresMin;
        private Label label7;
        private NumericUpDown numericZakresMax;
        private Button buttonStart;
        private Label labelKrok;
        private TrackBar trackKrok;
        private Label labelKrokWartosc;
        private PictureBox pictureWykres;
        private TextBox textLog;
    }
}
