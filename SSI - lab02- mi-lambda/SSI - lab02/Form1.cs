using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;

namespace SSI___lab2
{
    public partial class Form1 : Form
    {
        private sealed class Osobnik
        {
            public double X1, X2, F;
        }

        private sealed class Klatka
        {
            public int Krok;
            public List<Osobnik> Rodzice = new();
            public List<Osobnik> Potomkowie = new();
            public double BestX1, BestX2, BestF;
            public double WorstX1, WorstX2, WorstF;
        }

        private readonly List<Klatka> historia = new();
        private double xminWykres, xmaxWykres;
        private double muW, lambdaW, turniejW, mutacjaW;
        private bool jestWynik;

        private double[,]? siatkaF;
        private int siatkaN;
        private double fMin, fMax;

        public Form1()
        {
            InitializeComponent();
            pictureWykres.Paint += pictureWykres_Paint;
            trackKrok.Scroll += (_, _) =>
            {
                OdswiezLabelKrok();
                pictureWykres.Invalidate();
            };
            trackKrok.Enabled = false;
        }

        private static double F(double x1, double x2)
        {
            return Math.Sin(x1 * 0.05)
                + Math.Sin(x2 * 0.05)
                + 0.4 * Math.Sin(x1 * 0.15) * Math.Sin(x2 * 0.15);
        }

        private static double Clamp(double v, double xmin, double xmax)
        {
            if (v < xmin) return xmin;
            if (v > xmax) return xmax;
            return v;
        }

        private static Osobnik Kopia(Osobnik o) => new() { X1 = o.X1, X2 = o.X2, F = o.F };

        private void PoliczSiatkeF(double xmin, double xmax, int n)
        {
            siatkaN = n;
            siatkaF = new double[n + 1, n + 1];
            fMin = double.MaxValue;
            fMax = double.MinValue;
            double zakres = xmax - xmin;

            for (int iy = 0; iy <= n; iy++)
            {
                for (int ix = 0; ix <= n; ix++)
                {
                    double xx = xmin + zakres * ix / n;
                    double yy = xmin + zakres * iy / n;
                    double fv = F(xx, yy);
                    siatkaF[ix, iy] = fv;
                    if (fv < fMin) fMin = fv;
                    if (fv > fMax) fMax = fv;
                }
            }
        }

        private static Osobnik Turniej(List<Osobnik> pula, int rozmiar, Random rnd)
        {
            int n = pula.Count;
            int r = Math.Clamp(rozmiar, 1, n);
            Osobnik best = pula[rnd.Next(n)];
            for (int i = 1; i < r; i++)
            {
                var kand = pula[rnd.Next(n)];
                if (kand.F > best.F)
                    best = kand;
            }
            return best;
        }

        private static Osobnik Mutuj(Osobnik rodzic, double mutacja, double xmin, double xmax, Random rnd)
        {
            double x1 = Clamp(rodzic.X1 + (rnd.NextDouble() * 2 - 1) * mutacja, xmin, xmax);
            double x2 = Clamp(rodzic.X2 + (rnd.NextDouble() * 2 - 1) * mutacja, xmin, xmax);
            return new Osobnik { X1 = x1, X2 = x2, F = F(x1, x2) };
        }

        private static void UstawBestWorst(Klatka k)
        {
            var best = k.Rodzice[0];
            var worst = k.Rodzice[0];
            foreach (var o in k.Rodzice)
            {
                if (o.F > best.F) best = o;
                if (o.F < worst.F) worst = o;
            }
            k.BestX1 = best.X1;
            k.BestX2 = best.X2;
            k.BestF = best.F;
            k.WorstX1 = worst.X1;
            k.WorstX2 = worst.X2;
            k.WorstF = worst.F;
        }

        private static Klatka ZrobKlatke(int krok, List<Osobnik> rodzice, List<Osobnik>? potomkowie)
        {
            var k = new Klatka { Krok = krok };
            foreach (var o in rodzice)
                k.Rodzice.Add(Kopia(o));
            if (potomkowie != null)
            {
                foreach (var o in potomkowie)
                    k.Potomkowie.Add(Kopia(o));
            }
            UstawBestWorst(k);
            return k;
        }

        private void UstawSuwak(int maxKrok)
        {
            trackKrok.Minimum = 0;
            trackKrok.Maximum = Math.Max(0, maxKrok);
            trackKrok.Value = maxKrok;
            trackKrok.Enabled = maxKrok > 0;
            OdswiezLabelKrok();
        }

        private void OdswiezLabelKrok()
        {
            if (historia.Count == 0)
            {
                labelKrokWartosc.Text = "krok: —";
                return;
            }
            int i = Math.Clamp(trackKrok.Value, 0, historia.Count - 1);
            var k = historia[i];
            labelKrokWartosc.Text = $"krok: {k.Krok} / {historia[^1].Krok}   F={k.BestF:0.0000}";
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            int mu = (int)numericMu.Value;
            int lambda = (int)numericLambda.Value;
            int turniej = (int)numericTurniej.Value;
            double mutacja = (double)numericMutacja.Value;
            int ileIteracji = (int)numericIteracje.Value;
            double xmin = (double)numericZakresMin.Value;
            double xmax = (double)numericZakresMax.Value;

            if (xmax <= xmin)
            {
                MessageBox.Show("Zakres max musi byc wiekszy od zakres min.");
                return;
            }
            if (turniej > mu)
            {
                MessageBox.Show("turniej_rozmiar nie powinien byc wiekszy od μ.");
                return;
            }

            Random rnd = new Random();
            var rodzice = new List<Osobnik>(mu);
            for (int j = 0; j < mu; j++)
            {
                double x1 = xmin + rnd.NextDouble() * (xmax - xmin);
                double x2 = xmin + rnd.NextDouble() * (xmax - xmin);
                rodzice.Add(new Osobnik { X1 = x1, X2 = x2, F = F(x1, x2) });
            }

            xminWykres = xmin;
            xmaxWykres = xmax;
            muW = mu;
            lambdaW = lambda;
            turniejW = turniej;
            mutacjaW = mutacja;
            PoliczSiatkeF(xmin, xmax, 100);

            historia.Clear();
            historia.Add(ZrobKlatke(0, rodzice, null));

            var log = new StringBuilder();
            log.AppendLine("iter\tbest_F\tbest_x1\tbest_x2\tworst_x1\tworst_x2");
            log.AppendLine(LiniaLogu(historia[0]));

            for (int iter = 1; iter <= ileIteracji; iter++)
            {
                foreach (var o in rodzice)
                    o.F = F(o.X1, o.X2);

                var potomkowie = new List<Osobnik>(lambda);
                for (int i = 0; i < lambda; i++)
                {
                    var wygrany = Turniej(rodzice, turniej, rnd);
                    potomkowie.Add(Mutuj(wygrany, mutacja, xmin, xmax, rnd));
                }

                // μ+λ: najlepsze μ z rodziców + potomków
                var polaczeni = new List<Osobnik>(mu + lambda);
                foreach (var o in rodzice) polaczeni.Add(o);
                foreach (var o in potomkowie) polaczeni.Add(o);
                polaczeni.Sort((a, b) => b.F.CompareTo(a.F));

                rodzice = new List<Osobnik>(mu);
                for (int j = 0; j < mu; j++)
                    rodzice.Add(Kopia(polaczeni[j]));

                var klatka = ZrobKlatke(iter, rodzice, potomkowie);
                historia.Add(klatka);
                log.AppendLine(LiniaLogu(klatka));
            }

            var final = historia[^1];
            log.AppendLine();
            log.AppendLine("Koniec: F=" + final.BestF.ToString("0.0000", CultureInfo.InvariantCulture)
                + "  x1=" + final.BestX1.ToString("0.0000", CultureInfo.InvariantCulture)
                + "  x2=" + final.BestX2.ToString("0.0000", CultureInfo.InvariantCulture));

            textLog.Text = log.ToString();
            textLog.SelectionStart = textLog.TextLength;
            textLog.ScrollToCaret();

            jestWynik = true;
            UstawSuwak(historia.Count - 1);
            pictureWykres.Invalidate();
        }

        private static string LiniaLogu(Klatka k) =>
            k.Krok + "\t"
            + k.BestF.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
            + k.BestX1.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
            + k.BestX2.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
            + k.WorstX1.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
            + k.WorstX2.ToString("0.0000", CultureInfo.InvariantCulture);

        private Klatka? AktualnaKlatka()
        {
            if (!jestWynik || historia.Count == 0) return null;
            int i = Math.Clamp(trackKrok.Value, 0, historia.Count - 1);
            return historia[i];
        }

        private void pictureWykres_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int szer = pictureWykres.Width;
            int wys = pictureWykres.Height;
            int lewo = 50;
            int prawo = 130;
            int gora = 36;
            int dol = 36;
            int poleX = szer - lewo - prawo;
            int poleY = wys - gora - dol;

            using var font = new Font("Segoe UI", 8);
            using var fontTytul = new Font("Segoe UI", 9, FontStyle.Bold);

            var klatka = AktualnaKlatka();
            if (klatka == null || xmaxWykres <= xminWykres || siatkaF == null)
            {
                g.DrawString("Uruchom START, aby zobaczyc μ+λ.", font, Brushes.Gray, 20, 20);
                return;
            }

            double zakres = xmaxWykres - xminWykres;
            if (zakres == 0) zakres = 1;

            float MapX(double x) => lewo + (float)((x - xminWykres) / zakres * poleX);
            float MapY(double y) => gora + poleY - (float)((y - xminWykres) / zakres * poleY);

            double fZakres = fMax - fMin;
            if (fZakres < 1e-12) fZakres = 1;
            float komX = poleX / (float)siatkaN;
            float komY = poleY / (float)siatkaN;

            for (int iy = 0; iy < siatkaN; iy++)
            {
                for (int ix = 0; ix < siatkaN; ix++)
                {
                    double t = (siatkaF[ix, iy] - fMin) / fZakres;
                    using var pedzel = new SolidBrush(KolorMapy(t));
                    float px = lewo + ix * komX;
                    float py = gora + (siatkaN - 1 - iy) * komY;
                    g.FillRectangle(pedzel, px, py, komX + 1, komY + 1);
                }
            }

            using var pioroIzolinia = new Pen(Color.FromArgb(220, 255, 255, 240), 1.8f);
            for (int k = 1; k < 12; k++)
                RysujIzolinie(g, pioroIzolinia, fMin + fZakres * k / 12.0, lewo, gora, poleX, poleY);

            using var pioroOs = new Pen(Color.Black, 1.5f);
            for (int i = 0; i <= 4; i++)
            {
                float u = i / 4f;
                float xLinia = lewo + u * poleX;
                float yLinia = gora + poleY - u * poleY;
                double wart = xminWykres + u * zakres;
                string napis = wart.ToString("0", CultureInfo.InvariantCulture);
                var roz = g.MeasureString(napis, font);
                g.DrawString(napis, font, Brushes.Black, xLinia - roz.Width / 2, gora + poleY + 4);
                g.DrawString(napis, font, Brushes.Black, lewo - roz.Width - 4, yLinia - roz.Height / 2);
            }
            g.DrawLine(pioroOs, lewo, gora, lewo, gora + poleY);
            g.DrawLine(pioroOs, lewo, gora + poleY, lewo + poleX, gora + poleY);
            g.DrawString("x1", font, Brushes.Black, lewo + poleX / 2f - 8, wys - 16);
            g.DrawString("x2", font, Brushes.Black, 4, gora - 2);

            string naglowek =
                "krok=" + klatka.Krok
                + "   μ=" + muW.ToString("0", CultureInfo.InvariantCulture)
                + "   λ=" + lambdaW.ToString("0", CultureInfo.InvariantCulture)
                + "   turniej=" + turniejW.ToString("0", CultureInfo.InvariantCulture)
                + "   mut=" + mutacjaW.ToString("0.#", CultureInfo.InvariantCulture)
                + "   naj.oc=" + klatka.BestF.ToString("0.0000", CultureInfo.InvariantCulture);
            g.DrawString(naglowek, fontTytul, Brushes.Black, lewo, 4);

            using var pioroPot = new Pen(Color.FromArgb(160, 180, 180, 180), 1.5f);
            using var pioroRodz = new Pen(Color.Blue, 2.5f);
            using var pedzelBest = new SolidBrush(Color.Red);
            using var pedzelWorst = new SolidBrush(Color.DarkOrange);
            using var pioroWorst = new Pen(Color.OrangeRed, 2.5f);

            foreach (var o in klatka.Potomkowie)
            {
                float px = MapX(o.X1);
                float py = MapY(o.X2);
                g.DrawEllipse(pioroPot, px - 4, py - 4, 8, 8);
            }

            foreach (var o in klatka.Rodzice)
            {
                float px = MapX(o.X1);
                float py = MapY(o.X2);
                g.DrawRectangle(pioroRodz, px - 6, py - 6, 12, 12);
            }

            float bx = MapX(klatka.BestX1);
            float by = MapY(klatka.BestX2);
            g.FillEllipse(pedzelBest, bx - 5, by - 5, 10, 10);
            using (var pBest = new Pen(Color.DarkRed, 2f))
            {
                g.DrawLine(pBest, bx - 9, by, bx + 9, by);
                g.DrawLine(pBest, bx, by - 9, bx, by + 9);
            }

            float wx = MapX(klatka.WorstX1);
            float wy = MapY(klatka.WorstX2);
            g.FillEllipse(pedzelWorst, wx - 6, wy - 6, 12, 12);
            g.DrawLine(pioroWorst, wx - 9, wy - 9, wx + 9, wy + 9);
            g.DrawLine(pioroWorst, wx - 9, wy + 9, wx + 9, wy - 9);

            float legX = lewo + poleX + 8;
            float legY = gora;
            g.FillRectangle(Brushes.White, legX - 4, legY - 4, 122, 128);
            g.DrawRectangle(Pens.Gray, legX - 4, legY - 4, 122, 128);

            g.FillEllipse(pedzelBest, legX, legY + 4, 8, 8);
            g.DrawString("os. naj", font, Brushes.Black, legX + 14, legY);

            g.FillEllipse(pedzelWorst, legX, legY + 24, 8, 8);
            g.DrawString("os. najg.", font, Brushes.Black, legX + 14, legY + 20);

            g.DrawRectangle(pioroRodz, legX, legY + 46, 10, 10);
            g.DrawString("rodzice μ", font, Brushes.Black, legX + 14, legY + 44);

            g.DrawEllipse(pioroPot, legX, legY + 68, 10, 10);
            g.DrawString("potomkowie λ", font, Brushes.Black, legX + 14, legY + 66);
        }

        private void RysujIzolinie(Graphics g, Pen pen, double poziom, int lewo, int gora, int poleX, int poleY)
        {
            if (siatkaF == null) return;
            int n = siatkaN;
            float komX = poleX / (float)n;
            float komY = poleY / (float)n;

            for (int iy = 0; iy < n; iy++)
            {
                for (int ix = 0; ix < n; ix++)
                {
                    double v00 = siatkaF[ix, iy];
                    double v10 = siatkaF[ix + 1, iy];
                    double v01 = siatkaF[ix, iy + 1];
                    double v11 = siatkaF[ix + 1, iy + 1];
                    var punkty = new List<PointF>(4);

                    DodajPrzeciecie(punkty, v00, v10, ix, iy, ix + 1, iy, poziom, lewo, gora, komX, komY, n);
                    DodajPrzeciecie(punkty, v10, v11, ix + 1, iy, ix + 1, iy + 1, poziom, lewo, gora, komX, komY, n);
                    DodajPrzeciecie(punkty, v01, v11, ix, iy + 1, ix + 1, iy + 1, poziom, lewo, gora, komX, komY, n);
                    DodajPrzeciecie(punkty, v00, v01, ix, iy, ix, iy + 1, poziom, lewo, gora, komX, komY, n);

                    if (punkty.Count >= 2) g.DrawLine(pen, punkty[0], punkty[1]);
                    if (punkty.Count >= 4) g.DrawLine(pen, punkty[2], punkty[3]);
                }
            }
        }

        private static void DodajPrzeciecie(
            List<PointF> wynik,
            double vA, double vB,
            int ixA, int iyA, int ixB, int iyB,
            double poziom,
            int lewo, int gora, float komX, float komY, int n)
        {
            if ((vA < poziom && vB < poziom) || (vA > poziom && vB > poziom))
                return;
            if (Math.Abs(vB - vA) < 1e-12) return;

            double t = (poziom - vA) / (vB - vA);
            if (t < 0 || t > 1) return;

            double gx = ixA + t * (ixB - ixA);
            double gy = iyA + t * (iyB - iyA);
            wynik.Add(new PointF(lewo + (float)gx * komX, gora + (float)(n - gy) * komY));
        }

        private static Color KolorMapy(double t)
        {
            t = Math.Clamp(t, 0, 1);
            int r = (int)(40 + 215 * t);
            int gCol = (int)(30 + 200 * t);
            int b = (int)(120 + 40 * (1 - t));
            return Color.FromArgb(r, gCol, b);
        }
    }
}
