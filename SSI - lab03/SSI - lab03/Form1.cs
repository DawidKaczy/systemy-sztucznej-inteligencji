namespace SSI___lab03
{
    public partial class Form1 : Form
    {
        private readonly int[,] wz1 =
        {
            { 0, 0, 0, 1 },
            { 0, 0, 1, 1 },
            { 0, 1, 0, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 0, 1 }
        };

        private readonly int[,] wz2 =
        {
            { 0, 1, 1, 1 },
            { 1, 0, 0, 1 },
            { 0, 0, 1, 0 },
            { 0, 1, 0, 0 },
            { 1, 1, 1, 1 }
        };

        private readonly int[,] wz3 =
        {
            { 1, 1, 1, 0 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 0 }
        };

        private readonly int[,] tst1 =
        {
            { 0, 0, 0, 0 },
            { 0, 0, 1, 1 },
            { 0, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 0, 1 }
        };

        private readonly int[,] tst2 =
        {
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 1, 1, 1, 1 },
            { 0, 0, 1, 1 },
            { 1, 1, 1, 1 }
        };

        private readonly int[,] tst3 =
        {
            { 1, 1, 1, 1 },
            { 0, 0, 0, 1 },
            { 0, 0, 1, 0 },
            { 1, 1, 0, 0 },
            { 1, 1, 1, 1 }
        };

        private enum Miara { Manhattan, Czebyszew, Euklides }

        private ComboBox comboTest = null!;
        private ComboBox comboMiara = null!;
        private TextBox log = null!;

        private static double Odl(int y1, int x1, int y2, int x2, Miara m)
        {
            int dy = Math.Abs(y1 - y2);
            int dx = Math.Abs(x1 - x2);
            return m switch
            {
                Miara.Manhattan => dy + dx,
                Miara.Czebyszew => Math.Max(dy, dx),
                _ => Math.Sqrt(dy * dy + dx * dx)
            };
        }

        // suma min. odleglosci kazdego czarnego punktu A do najblizszego czarnego w B
        private static double Niepodobienstwo(int[,] a, int[,] b, Miara m)
        {
            double miara = 0;
            int ha = a.GetLength(0), wa = a.GetLength(1);
            int hb = b.GetLength(0), wb = b.GetLength(1);

            for (int ay = 0; ay < ha; ay++)
            {
                for (int ax = 0; ax < wa; ax++)
                {
                    if (a[ay, ax] != 1) continue;

                    double odlMin = double.PositiveInfinity;
                    for (int by = 0; by < hb; by++)
                    {
                        for (int bx = 0; bx < wb; bx++)
                        {
                            if (b[by, bx] != 1) continue;
                            odlMin = Math.Min(odlMin, Odl(ay, ax, by, bx, m));
                        }
                    }
                    miara += odlMin;
                }
            }
            return miara;
        }

        private static double Obustronna(int[,] a, int[,] b, Miara m)
            => -(Niepodobienstwo(a, b, m) + Niepodobienstwo(b, a, m));

        public Form1()
        {
            InitializeComponent();
            Text = "lab03 - bitmapy";

            var panel = new Panel { Dock = DockStyle.Top, Height = 40 };

            panel.Controls.Add(new Label { Text = "Test", AutoSize = true, Location = new Point(16, 12) });
            comboTest = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(52, 8),
                Width = 80
            };
            comboTest.Items.AddRange(new object[] { "tst1", "tst2", "tst3" });
            comboTest.SelectedIndexChanged += (_, _) => Przelicz();

            panel.Controls.Add(new Label { Text = "Miara", AutoSize = true, Location = new Point(160, 12) });
            comboMiara = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(210, 8),
                Width = 120
            };
            comboMiara.Items.AddRange(new object[] { "Manhattan", "Czebyszew", "Euklides" });
            comboMiara.SelectedIndexChanged += (_, _) => Przelicz();

            panel.Controls.Add(comboTest);
            panel.Controls.Add(comboMiara);

            log = new TextBox
            {
                Dock = DockStyle.Bottom,
                Multiline = true,
                ReadOnly = true,
                Height = 100,
                Font = new Font("Consolas", 9)
            };
            var pb = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            pb.Paint += picture_Paint;

            Controls.Add(pb);
            Controls.Add(log);
            Controls.Add(panel);

            comboTest.SelectedIndex = 1;
            comboMiara.SelectedIndex = 0;
        }

        private void Przelicz()
        {
            if (comboTest.SelectedIndex < 0 || comboMiara.SelectedIndex < 0)
                return;

            int[,] tst = comboTest.SelectedIndex switch
            {
                0 => tst1,
                1 => tst2,
                _ => tst3
            };
            var m = (Miara)comboMiara.SelectedIndex;
            var wzorce = new (string nazwa, int[,] bmp)[] { ("wz1", wz1), ("wz2", wz2), ("wz3", wz3) };

            const int kol = 12;
            string Kom(double v) => v.ToString("0.####").PadLeft(kol);
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(comboTest.Text + "  " + comboMiara.Text);
            sb.Append("".PadRight(16));
            foreach (var w in wzorce)
                sb.Append(w.nazwa.PadLeft(kol));
            sb.AppendLine();

            void Wiersz(string etykieta, Func<int[,], double> wart)
            {
                sb.Append(etykieta.PadRight(16));
                foreach (var w in wzorce)
                    sb.Append(Kom(wart(w.bmp)));
                sb.AppendLine();
            }

            Wiersz("tst -> wz", wz => Niepodobienstwo(tst, wz, m));
            Wiersz("wz -> tst", wz => Niepodobienstwo(wz, tst, m));

            string najlepszy = wzorce[0].nazwa;
            double best = double.NegativeInfinity;
            sb.Append("obustronna".PadRight(16));
            foreach (var w in wzorce)
            {
                double o = Obustronna(tst, w.bmp, m);
                sb.Append(Kom(o));
                if (o > best)
                {
                    best = o;
                    najlepszy = w.nazwa;
                }
            }
            sb.AppendLine();
            sb.Append("najblizszy: " + najlepszy);
            log.Text = sb.ToString();
        }

        private void picture_Paint(object? sender, PaintEventArgs e)
        {
            (string nazwa, int[,] bmp)[] zestaw =
            {
                ("wz1", wz1),
                ("wz2", wz2),
                ("wz3", wz3),
                ("tst1", tst1),
                ("tst2", tst2),
                ("tst3", tst3)
            };

            using var font = new Font("Segoe UI", 9);
            int kom = 28;
            int odstep = 36;

            for (int i = 0; i < zestaw.Length; i++)
            {
                int x0 = 24 + i * (4 * kom + odstep);
                int y0 = 36;
                e.Graphics.DrawString(zestaw[i].nazwa, font, Brushes.Black, x0, 8);
                RysujBitmape(e.Graphics, zestaw[i].bmp, x0, y0, kom);
            }
        }

        private static void RysujBitmape(Graphics g, int[,] bmp, int x0, int y0, int kom)
        {
            int h = bmp.GetLength(0);
            int w = bmp.GetLength(1);
            using var pioro = new Pen(Color.LightGray);
            using var pedzel = new SolidBrush(Color.Black);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    var r = new Rectangle(x0 + x * kom, y0 + y * kom, kom, kom);
                    g.DrawRectangle(pioro, r);
                    if (bmp[y, x] == 1)
                        g.FillRectangle(pedzel, r);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
