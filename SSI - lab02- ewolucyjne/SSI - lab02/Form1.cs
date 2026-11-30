using System.Globalization;
using System.Text;

namespace SSI___lab2
{
    public partial class Form1 : Form
    {
        private readonly List<(double X, double Y)> punkty = new();
        private double xminWykres;
        private double xmaxWykres;
        private double xStart;
        private double yStart;
        private bool jestWynik;

        public Form1()
        {
            InitializeComponent();
            pictureWykres.Paint += pictureWykres_Paint;
        }

        private static double F(double x)
        {
            return Math.Sin(x / 10.0) * Math.Sin(x / 200.0);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double rozrzut = (double)numericRozrzut.Value;
            double wsp = (double)numericWspPrzyrostu.Value;
            int ile = (int)numericIteracje.Value;
            double xmin = (double)numericZakresMin.Value;
            double xmax = (double)numericZakresMax.Value;

            if (xmax <= xmin)
            {
                MessageBox.Show("zakres max musi byc wiekszy od zakres min.");
                return;
            }

            Random rnd = new Random();
            double x = xmin + rnd.NextDouble() * (xmax - xmin);
            double y = F(x);
            xStart = x;
            yStart = y;

            punkty.Clear();
            xminWykres = xmin;
            xmaxWykres = xmax;
            jestWynik = true;
            punkty.Add((x, y));

            var log = new StringBuilder();
            log.AppendLine("Wylosowane x = " + x.ToString("0.0000", CultureInfo.InvariantCulture)
                + "   F(x) = " + y.ToString("0.0000", CultureInfo.InvariantCulture));
            log.AppendLine("iter\tx\ty\trozrzut");
            log.AppendLine("0\t"
                + x.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                + y.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                + rozrzut.ToString("0.0000", CultureInfo.InvariantCulture));

            for (int i = 1; i <= ile; i++)
            {
                double xpot = x + (rnd.NextDouble() * 2.0 - 1.0) * rozrzut;
                if (xpot < xmin) xpot = xmin;
                if (xpot > xmax) xpot = xmax;

                double ypot = F(xpot);

                if (ypot >= y)
                {
                    x = xpot;
                    y = ypot;
                    rozrzut *= wsp;
                }
                else
                {
                    rozrzut /= wsp;
                }

                punkty.Add((x, y));
                log.AppendLine(i + "\t"
                    + x.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                    + y.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                    + rozrzut.ToString("0.0000", CultureInfo.InvariantCulture));
            }

            textLog.Text = log.ToString();
            textLog.SelectionStart = textLog.TextLength;
            textLog.ScrollToCaret();
            pictureWykres.Invalidate();
        }

        private void pictureWykres_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int szer = pictureWykres.Width;
            int wys = pictureWykres.Height;
            int lewo = 48;
            int prawo = 16;
            int gora = 28;
            int dol = 36;
            int poleX = szer - lewo - prawo;
            int poleY = wys - gora - dol;

            using var font = new Font("Segoe UI", 8);
            using var fontTytul = new Font("Segoe UI", 9, FontStyle.Bold);
            using var pioroOs = new Pen(Color.Black, 1.5f);
            using var pioroSiatka = new Pen(Color.FromArgb(230, 230, 230));
            using var pioroFunkcja = new Pen(Color.SteelBlue, 2f);
            using var pedzelPunkt = new SolidBrush(Color.OrangeRed);
            using var pedzelKoniec = new SolidBrush(Color.DarkGreen);
            using var pedzelStart = new SolidBrush(Color.MediumBlue);

            if (!jestWynik || xmaxWykres <= xminWykres)
            {
                g.DrawString("Uruchom Start, aby zobaczyc wykres.", font, Brushes.Gray, 20, 20);
                return;
            }

            string napisStart = "Wylosowane x = "
                + xStart.ToString("0.0000", CultureInfo.InvariantCulture)
                + "   F(x) = "
                + yStart.ToString("0.0000", CultureInfo.InvariantCulture);
            g.DrawString(napisStart, fontTytul, Brushes.MediumBlue, lewo, 2);

            double ymin = double.MaxValue;
            double ymax = double.MinValue;
            int ileProbek = 400;
            for (int i = 0; i <= ileProbek; i++)
            {
                double x = xminWykres + (xmaxWykres - xminWykres) * i / ileProbek;
                double y = F(x);
                if (y < ymin) ymin = y;
                if (y > ymax) ymax = y;
            }

            if (Math.Abs(ymax - ymin) < 1e-9)
            {
                ymin -= 0.1;
                ymax += 0.1;
            }
            else
            {
                double margines = (ymax - ymin) * 0.1;
                ymin -= margines;
                ymax += margines;
            }

            for (int i = 0; i <= 4; i++)
            {
                float u = i / 4f;
                float xLinia = lewo + u * poleX;
                float yLinia = gora + poleY - u * poleY;
                g.DrawLine(pioroSiatka, xLinia, gora, xLinia, gora + poleY);
                g.DrawLine(pioroSiatka, lewo, yLinia, lewo + poleX, yLinia);

                double xWart = xminWykres + u * (xmaxWykres - xminWykres);
                double yWart = ymin + u * (ymax - ymin);
                string nx = xWart.ToString("0.0", CultureInfo.InvariantCulture);
                string ny = yWart.ToString("0.00", CultureInfo.InvariantCulture);
                var rx = g.MeasureString(nx, font);
                var ry = g.MeasureString(ny, font);
                g.DrawString(nx, font, Brushes.Black, xLinia - rx.Width / 2, gora + poleY + 4);
                g.DrawString(ny, font, Brushes.Black, lewo - ry.Width - 4, yLinia - ry.Height / 2);
            }

            g.DrawLine(pioroOs, lewo, gora, lewo, gora + poleY);
            g.DrawLine(pioroOs, lewo, gora + poleY, lewo + poleX, gora + poleY);
            g.DrawString("x", font, Brushes.Black, lewo + poleX / 2f, wys - 18);
            g.DrawString("F(x)", font, Brushes.Black, 4, 4);

            PointF? poprzedni = null;
            for (int i = 0; i <= ileProbek; i++)
            {
                double x = xminWykres + (xmaxWykres - xminWykres) * i / ileProbek;
                double y = F(x);
                float px = lewo + (float)((x - xminWykres) / (xmaxWykres - xminWykres) * poleX);
                float py = gora + poleY - (float)((y - ymin) / (ymax - ymin) * poleY);
                var punkt = new PointF(px, py);
                if (poprzedni.HasValue)
                    g.DrawLine(pioroFunkcja, poprzedni.Value, punkt);
                poprzedni = punkt;
            }

            for (int i = 0; i < punkty.Count; i++)
            {
                float px = lewo + (float)((punkty[i].X - xminWykres) / (xmaxWykres - xminWykres) * poleX);
                float py = gora + poleY - (float)((punkty[i].Y - ymin) / (ymax - ymin) * poleY);

                Brush pedzel;
                if (i == 0)
                    pedzel = pedzelStart;
                else if (i == punkty.Count - 1)
                    pedzel = pedzelKoniec;
                else
                    pedzel = pedzelPunkt;

                g.FillEllipse(pedzel, px - 3, py - 3, 6, 6);
            }
        }
    }
}
