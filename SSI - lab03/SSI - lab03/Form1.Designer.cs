namespace SSI___lab03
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
            labelTest = new Label();
            comboTest = new ComboBox();
            labelMiara = new Label();
            comboMiara = new ComboBox();
            pictureWykres = new PictureBox();
            log = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureWykres).BeginInit();
            SuspendLayout();
            //
            // labelTest
            //
            labelTest.AutoSize = true;
            labelTest.Location = new Point(16, 16);
            labelTest.Name = "labelTest";
            labelTest.Size = new Size(28, 15);
            labelTest.Text = "Test";
            //
            // comboTest
            //
            comboTest.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTest.Items.AddRange(new object[] { "tst1", "tst2", "tst3", "tst1-lewo" });
            comboTest.Location = new Point(52, 12);
            comboTest.Name = "comboTest";
            comboTest.Size = new Size(100, 23);
            comboTest.TabIndex = 0;
            comboTest.SelectedIndexChanged += combo_SelectedIndexChanged;
            //
            // labelMiara
            //
            labelMiara.AutoSize = true;
            labelMiara.Location = new Point(160, 16);
            labelMiara.Name = "labelMiara";
            labelMiara.Size = new Size(37, 15);
            labelMiara.Text = "Miara";
            //
            // comboMiara
            //
            comboMiara.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMiara.Items.AddRange(new object[] { "Manhattan", "Czebyszew", "Euklides" });
            comboMiara.Location = new Point(210, 12);
            comboMiara.Name = "comboMiara";
            comboMiara.Size = new Size(120, 23);
            comboMiara.TabIndex = 1;
            comboMiara.SelectedIndexChanged += combo_SelectedIndexChanged;
            //
            // pictureWykres
            //
            pictureWykres.BorderStyle = BorderStyle.FixedSingle;
            pictureWykres.Location = new Point(12, 48);
            pictureWykres.Name = "pictureWykres";
            pictureWykres.Size = new Size(1040, 200);
            pictureWykres.TabIndex = 2;
            pictureWykres.TabStop = false;
            pictureWykres.Paint += picture_Paint;
            //
            // log
            //
            log.Font = new Font("Consolas", 9F);
            log.Location = new Point(12, 254);
            log.Multiline = true;
            log.Name = "log";
            log.ReadOnly = true;
            log.ScrollBars = ScrollBars.Vertical;
            log.Size = new Size(1040, 100);
            log.TabIndex = 3;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1064, 366);
            Controls.Add(log);
            Controls.Add(pictureWykres);
            Controls.Add(comboMiara);
            Controls.Add(labelMiara);
            Controls.Add(comboTest);
            Controls.Add(labelTest);
            Name = "Form1";
            Text = "lab03 - bitmapy";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureWykres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTest;
        private ComboBox comboTest;
        private Label labelMiara;
        private ComboBox comboMiara;
        private PictureBox pictureWykres;
        private TextBox log;
    }
}
