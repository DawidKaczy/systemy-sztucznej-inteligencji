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
            numericRozrzut = new NumericUpDown();
            numericWspPrzyrostu = new NumericUpDown();
            numericIteracje = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            numericZakresMin = new NumericUpDown();
            numericZakresMax = new NumericUpDown();
            label4 = new Label();
            label5 = new Label();
            pictureWykres = new PictureBox();
            textLog = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericRozrzut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericWspPrzyrostu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureWykres).BeginInit();
            SuspendLayout();
            // 
            // numericRozrzut
            // 
            numericRozrzut.DecimalPlaces = 2;
            numericRozrzut.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericRozrzut.Location = new Point(64, 77);
            numericRozrzut.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericRozrzut.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            numericRozrzut.Name = "numericRozrzut";
            numericRozrzut.Size = new Size(120, 23);
            numericRozrzut.TabIndex = 0;
            numericRozrzut.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // numericWspPrzyrostu
            // 
            numericWspPrzyrostu.DecimalPlaces = 2;
            numericWspPrzyrostu.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericWspPrzyrostu.Location = new Point(201, 77);
            numericWspPrzyrostu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericWspPrzyrostu.Minimum = new decimal(new int[] { 101, 0, 0, 131072 });
            numericWspPrzyrostu.Name = "numericWspPrzyrostu";
            numericWspPrzyrostu.Size = new Size(120, 23);
            numericWspPrzyrostu.TabIndex = 1;
            numericWspPrzyrostu.Value = new decimal(new int[] { 11, 0, 0, 65536 });
            // 
            // numericIteracje
            // 
            numericIteracje.Location = new Point(338, 77);
            numericIteracje.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericIteracje.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericIteracje.Name = "numericIteracje";
            numericIteracje.Size = new Size(120, 23);
            numericIteracje.TabIndex = 2;
            numericIteracje.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 46);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 3;
            label1.Text = "rozrzut";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(201, 46);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 4;
            label2.Text = "wsp_przyrostu";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(338, 46);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 5;
            label3.Text = "l_iteracji";
            label3.Click += label3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(365, 131);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Start";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // numericZakresMin
            // 
            numericZakresMin.DecimalPlaces = 2;
            numericZakresMin.Location = new Point(480, 77);
            numericZakresMin.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericZakresMin.Name = "numericZakresMin";
            numericZakresMin.Size = new Size(120, 23);
            numericZakresMin.TabIndex = 7;
            // 
            // numericZakresMax
            // 
            numericZakresMax.DecimalPlaces = 2;
            numericZakresMax.Location = new Point(615, 77);
            numericZakresMax.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericZakresMax.Name = "numericZakresMax";
            numericZakresMax.Size = new Size(120, 23);
            numericZakresMax.TabIndex = 8;
            numericZakresMax.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(480, 46);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 9;
            label4.Text = "zakres min";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(615, 46);
            label5.Name = "label5";
            label5.Size = new Size(66, 15);
            label5.TabIndex = 10;
            label5.Text = "zakres max";
            label5.Click += label5_Click;
            // 
            // pictureWykres
            // 
            pictureWykres.BorderStyle = BorderStyle.FixedSingle;
            pictureWykres.Location = new Point(64, 180);
            pictureWykres.Name = "pictureWykres";
            pictureWykres.Size = new Size(671, 340);
            pictureWykres.TabIndex = 11;
            pictureWykres.TabStop = false;
            // 
            // textLog
            // 
            textLog.Location = new Point(64, 526);
            textLog.Multiline = true;
            textLog.Name = "textLog";
            textLog.ScrollBars = ScrollBars.Vertical;
            textLog.Size = new Size(671, 120);
            textLog.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 670);
            Controls.Add(textLog);
            Controls.Add(pictureWykres);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(numericZakresMax);
            Controls.Add(numericZakresMin);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numericIteracje);
            Controls.Add(numericWspPrzyrostu);
            Controls.Add(numericRozrzut);
            Name = "Form1";
            Text = "Algorytm 1+1";
            ((System.ComponentModel.ISupportInitialize)numericRozrzut).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericWspPrzyrostu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureWykres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericRozrzut;
        private NumericUpDown numericWspPrzyrostu;
        private NumericUpDown numericIteracje;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private NumericUpDown numericZakresMin;
        private NumericUpDown numericZakresMax;
        private Label label4;
        private Label label5;
        private PictureBox pictureWykres;
        private TextBox textLog;
    }
}
