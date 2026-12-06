namespace SSI___lab2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelMu = new Label();
            numericMu = new NumericUpDown();
            labelLambda = new Label();
            numericLambda = new NumericUpDown();
            labelTurniej = new Label();
            numericTurniej = new NumericUpDown();
            labelMutacja = new Label();
            numericMutacja = new NumericUpDown();
            labelIteracje = new Label();
            numericIteracje = new NumericUpDown();
            labelZakresMin = new Label();
            numericZakresMin = new NumericUpDown();
            labelZakresMax = new Label();
            numericZakresMax = new NumericUpDown();
            buttonStart = new Button();
            labelKrok = new Label();
            trackKrok = new TrackBar();
            labelKrokWartosc = new Label();
            pictureWykres = new PictureBox();
            textLog = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericMu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericLambda).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericTurniej).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericMutacja).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackKrok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureWykres).BeginInit();
            SuspendLayout();
            //
            // labelMu
            //
            labelMu.AutoSize = true;
            labelMu.Location = new Point(19, 20);
            labelMu.Name = "labelMu";
            labelMu.Size = new Size(21, 15);
            labelMu.Text = "μ";
            //
            // numericMu
            //
            numericMu.Location = new Point(19, 38);
            numericMu.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericMu.Name = "numericMu";
            numericMu.Size = new Size(90, 23);
            numericMu.TabIndex = 1;
            numericMu.Value = new decimal(new int[] { 4, 0, 0, 0 });
            //
            // labelLambda
            //
            labelLambda.AutoSize = true;
            labelLambda.Location = new Point(125, 20);
            labelLambda.Name = "labelLambda";
            labelLambda.Size = new Size(16, 15);
            labelLambda.Text = "λ";
            //
            // numericLambda
            //
            numericLambda.Location = new Point(125, 38);
            numericLambda.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericLambda.Name = "numericLambda";
            numericLambda.Size = new Size(90, 23);
            numericLambda.TabIndex = 2;
            numericLambda.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // labelTurniej
            //
            labelTurniej.AutoSize = true;
            labelTurniej.Location = new Point(231, 20);
            labelTurniej.Name = "labelTurniej";
            labelTurniej.Size = new Size(88, 15);
            labelTurniej.Text = "turniej_rozmiar";
            //
            // numericTurniej
            //
            numericTurniej.Location = new Point(231, 38);
            numericTurniej.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericTurniej.Name = "numericTurniej";
            numericTurniej.Size = new Size(90, 23);
            numericTurniej.TabIndex = 3;
            numericTurniej.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // labelMutacja
            //
            labelMutacja.AutoSize = true;
            labelMutacja.Location = new Point(337, 20);
            labelMutacja.Name = "labelMutacja";
            labelMutacja.Size = new Size(97, 15);
            labelMutacja.Text = "mutacja_poziom";
            //
            // numericMutacja
            //
            numericMutacja.DecimalPlaces = 1;
            numericMutacja.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericMutacja.Location = new Point(337, 38);
            numericMutacja.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numericMutacja.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            numericMutacja.Name = "numericMutacja";
            numericMutacja.Size = new Size(90, 23);
            numericMutacja.TabIndex = 4;
            numericMutacja.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // labelIteracje
            //
            labelIteracje.AutoSize = true;
            labelIteracje.Location = new Point(443, 20);
            labelIteracje.Name = "labelIteracje";
            labelIteracje.Size = new Size(45, 15);
            labelIteracje.Text = "Iteracje";
            //
            // numericIteracje
            //
            numericIteracje.Location = new Point(443, 38);
            numericIteracje.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericIteracje.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericIteracje.Name = "numericIteracje";
            numericIteracje.Size = new Size(90, 23);
            numericIteracje.TabIndex = 5;
            numericIteracje.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // labelZakresMin
            //
            labelZakresMin.AutoSize = true;
            labelZakresMin.Location = new Point(549, 20);
            labelZakresMin.Name = "labelZakresMin";
            labelZakresMin.Size = new Size(62, 15);
            labelZakresMin.Text = "ZakresMin";
            //
            // numericZakresMin
            //
            numericZakresMin.Location = new Point(549, 38);
            numericZakresMin.Name = "numericZakresMin";
            numericZakresMin.Size = new Size(90, 23);
            numericZakresMin.TabIndex = 6;
            //
            // labelZakresMax
            //
            labelZakresMax.AutoSize = true;
            labelZakresMax.Location = new Point(655, 20);
            labelZakresMax.Name = "labelZakresMax";
            labelZakresMax.Size = new Size(63, 15);
            labelZakresMax.Text = "ZakresMax";
            //
            // numericZakresMax
            //
            numericZakresMax.Location = new Point(655, 38);
            numericZakresMax.Name = "numericZakresMax";
            numericZakresMax.Size = new Size(90, 23);
            numericZakresMax.TabIndex = 7;
            numericZakresMax.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // buttonStart
            //
            buttonStart.Location = new Point(761, 35);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(80, 28);
            buttonStart.TabIndex = 8;
            buttonStart.Text = "START";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            //
            // labelKrok
            //
            labelKrok.AutoSize = true;
            labelKrok.Location = new Point(19, 80);
            labelKrok.Name = "labelKrok";
            labelKrok.Size = new Size(95, 15);
            labelKrok.Text = "Krok wizualizacji";
            //
            // trackKrok
            //
            trackKrok.Location = new Point(120, 70);
            trackKrok.Name = "trackKrok";
            trackKrok.Size = new Size(520, 45);
            trackKrok.TabIndex = 9;
            trackKrok.TickStyle = TickStyle.None;
            //
            // labelKrokWartosc
            //
            labelKrokWartosc.AutoSize = true;
            labelKrokWartosc.Location = new Point(646, 80);
            labelKrokWartosc.Name = "labelKrokWartosc";
            labelKrokWartosc.Size = new Size(50, 15);
            labelKrokWartosc.Text = "krok: —";
            //
            // pictureWykres
            //
            pictureWykres.BorderStyle = BorderStyle.FixedSingle;
            pictureWykres.Location = new Point(12, 121);
            pictureWykres.Name = "pictureWykres";
            pictureWykres.Size = new Size(845, 480);
            pictureWykres.TabIndex = 10;
            pictureWykres.TabStop = false;
            //
            // textLog
            //
            textLog.Location = new Point(12, 607);
            textLog.Multiline = true;
            textLog.Name = "textLog";
            textLog.ScrollBars = ScrollBars.Vertical;
            textLog.Size = new Size(845, 100);
            textLog.TabIndex = 11;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(874, 719);
            Controls.Add(textLog);
            Controls.Add(pictureWykres);
            Controls.Add(labelKrokWartosc);
            Controls.Add(trackKrok);
            Controls.Add(labelKrok);
            Controls.Add(buttonStart);
            Controls.Add(numericZakresMax);
            Controls.Add(labelZakresMax);
            Controls.Add(numericZakresMin);
            Controls.Add(labelZakresMin);
            Controls.Add(numericIteracje);
            Controls.Add(labelIteracje);
            Controls.Add(numericMutacja);
            Controls.Add(labelMutacja);
            Controls.Add(numericTurniej);
            Controls.Add(labelTurniej);
            Controls.Add(numericLambda);
            Controls.Add(labelLambda);
            Controls.Add(numericMu);
            Controls.Add(labelMu);
            Name = "Form1";
            Text = "μ+λ - problem 2D";
            ((System.ComponentModel.ISupportInitialize)numericMu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericLambda).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericTurniej).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericMutacja).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericIteracje).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericZakresMax).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackKrok).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureWykres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelMu;
        private NumericUpDown numericMu;
        private Label labelLambda;
        private NumericUpDown numericLambda;
        private Label labelTurniej;
        private NumericUpDown numericTurniej;
        private Label labelMutacja;
        private NumericUpDown numericMutacja;
        private Label labelIteracje;
        private NumericUpDown numericIteracje;
        private Label labelZakresMin;
        private NumericUpDown numericZakresMin;
        private Label labelZakresMax;
        private NumericUpDown numericZakresMax;
        private Button buttonStart;
        private Label labelKrok;
        private TrackBar trackKrok;
        private Label labelKrokWartosc;
        private PictureBox pictureWykres;
        private TextBox textLog;
    }
}
