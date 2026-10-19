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
            this.label1 = new System.Windows.Forms.Label();
            this.numericLiczbaGrup = new System.Windows.Forms.NumericUpDown();
            this.buttonWczytaj = new System.Windows.Forms.Button();
            this.labelPlik = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboMiara = new System.Windows.Forms.ComboBox();
            this.buttonStart = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericLiczbaGrup)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(131, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Liczba grup (k)";
            // 
            // numericLiczbaGrup
            // 
            this.numericLiczbaGrup.Location = new System.Drawing.Point(131, 102);
            this.numericLiczbaGrup.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericLiczbaGrup.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericLiczbaGrup.Name = "numericLiczbaGrup";
            this.numericLiczbaGrup.Size = new System.Drawing.Size(140, 23);
            this.numericLiczbaGrup.TabIndex = 1;
            this.numericLiczbaGrup.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericLiczbaGrup.ValueChanged += new System.EventHandler(this.numericLiczbaGrup_ValueChanged);
            // 
            // buttonWczytaj
            // 
            this.buttonWczytaj.Location = new System.Drawing.Point(131, 168);
            this.buttonWczytaj.Name = "buttonWczytaj";
            this.buttonWczytaj.Size = new System.Drawing.Size(140, 23);
            this.buttonWczytaj.TabIndex = 2;
            this.buttonWczytaj.Text = "Wczytaj plik csv";
            this.buttonWczytaj.UseVisualStyleBackColor = true;
            this.buttonWczytaj.Click += new System.EventHandler(this.buttonWczytaj_Click);
            // 
            // labelPlik
            // 
            this.labelPlik.AutoSize = true;
            this.labelPlik.BackColor = System.Drawing.Color.Transparent;
            this.labelPlik.ForeColor = System.Drawing.Color.Red;
            this.labelPlik.Location = new System.Drawing.Point(148, 194);
            this.labelPlik.Name = "labelPlik";
            this.labelPlik.Size = new System.Drawing.Size(107, 15);
            this.labelPlik.TabIndex = 3;
            this.labelPlik.Text = "Nie wczytano pliku";
            this.labelPlik.Click += new System.EventHandler(this.labelPlik_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(381, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Miara odległości";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // comboMiara
            // 
            this.comboMiara.FormattingEnabled = true;
            this.comboMiara.Location = new System.Drawing.Point(381, 102);
            this.comboMiara.Name = "comboMiara";
            this.comboMiara.Size = new System.Drawing.Size(140, 23);
            this.comboMiara.TabIndex = 5;
            // 
            // buttonStart
            // 
            this.buttonStart.Location = new System.Drawing.Point(381, 168);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(140, 23);
            this.buttonStart.TabIndex = 6;
            this.buttonStart.Text = "Start";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.comboMiara);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.labelPlik);
            this.Controls.Add(this.buttonWczytaj);
            this.Controls.Add(this.numericLiczbaGrup);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numericLiczbaGrup)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private NumericUpDown numericLiczbaGrup;
        private Button buttonWczytaj;
        private Label labelPlik;
        private Label label2;
        private ComboBox comboMiara;
        private Button buttonStart;
    }
}
