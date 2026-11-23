using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;

namespace SSI___lab2
{
    public partial class Form1 : Form
    {
        private sealed class Czastka
        {
            public double X1, X2;
            public double Lok1, Lok2;
            public double Iner1, Iner2;
            public double Glob1, Glob2;
            public double PullLok1, PullLok2;
        }

        private sealed class Klatka
        {
            public int Krok;
            public double Xglob1, Xglob2, Fglob;
            public double Xworst1, Xworst2, Fworst; // najslabszy w biezacej puli
            public List<Czastka> Czastki = new();
        }

        private readonly List<Klatka> historia = new();
        private double xminWykres, xmaxWykres;
        private double rinercjiWykres, rglobWykres, rlokWykres;
        private bool jestWynik;

        private double[,]? siatkaF;
        private int siatkaN;
        private double fMin, fMax;

        public Form1()
        {
            InitializeComponent();
            pictureWykres.Paint += pictureWykres_Paint;
            trackKrok.Scroll += trackKrok_Scroll;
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

        private static Klatka ZrobKlatke(
            int krok,
            double[] x1, double[] x2,
            double[] xlok1, double[] xlok2,
            double[] iner1, double[] iner2,
            double[] pullG1, double[] pullG2,
            double[] pullL1, double[] pullL2,
            double xg1, double xg2, double fg)
        {
            var k = new Klatka { Krok = krok, Xglob1 = xg1, Xglob2 = xg2, Fglob = fg };
            int idxWorst = 0;
            double fWorst = F(x1[0], x2[0]);
            for (int j = 0; j < x1.Length; j++)
            {
                double fj = F(x1[j], x2[j]);
                if (fj < fWorst)
                {
                    fWorst = fj;
                    idxWorst = j;
                }
                k.Czastki.Add(new Czastka
                {
                    X1 = x1[j],
                    X2 = x2[j],
                    Lok1 = xlok1[j],
                    Lok2 = xlok2[j],
                    Iner1 = iner1[j],
                    Iner2 = iner2[j],
                    Glob1 = pullG1[j],
                    Glob2 = pullG2[j],
                    PullLok1 = pullL1[j],
                    PullLok2 = pullL2[j]
                });
            }
            k.Xworst1 = x1[idxWorst];
            k.Xworst2 = x2[idxWorst];
            k.Fworst = fWorst;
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
            labelKrokWartosc.Text = $"krok: {k.Krok} / {historia[^1].Krok}   F={k.Fglob:0.0000}";
        }

        private void trackKrok_Scroll(object? sender, EventArgs e)
        {
            OdswiezLabelKrok();
            pictureWykres.Invalidate();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            int n = (int)numericN.Value;
            double rinercji = (double)numericRinercji.Value;
            double rglob = (double)numericRglob.Value;
            double rlok = (double)numericRlok.Value;
            int ileIteracji = (int)numericIteracje.Value;
            double xmin = (double)numericZakresMin.Value;
            double xmax = (double)numericZakresMax.Value;

            if (xmax <= xmin)
            {
                MessageBox.Show("Zakres max musi byc wiekszy od zakres min.");
                return;
            }

            Random rnd = new Random(42);

            double[] x1 = new double[n];
            double[] x2 = new double[n];
            double[] xlok1 = new double[n];
            double[] xlok2 = new double[n];
            double[] v1 = new double[n];
            double[] v2 = new double[n];

            double[] iner1 = new double[n];
            double[] iner2 = new double[n];
            double[] pullG1 = new double[n];
            double[] pullG2 = new double[n];
            double[] pullL1 = new double[n];
            double[] pullL2 = new double[n];

            double v0 = (xmax - xmin) * 0.05;
            for (int j = 0; j < n; j++)
            {
                x1[j] = xmin + rnd.NextDouble() * (xmax - xmin);
                x2[j] = xmin + rnd.NextDouble() * (xmax - xmin);
                xlok1[j] = x1[j];
                xlok2[j] = x2[j];
                v1[j] = (rnd.NextDouble() * 2 - 1) * v0;
                v2[j] = (rnd.NextDouble() * 2 - 1) * v0;
            }

            double xglob1 = 0, xglob2 = 0, fglob = double.NegativeInfinity;

            // init gBest z pozycji startowych
            for (int j = 0; j < n; j++)
            {
                double oc = F(x1[j], x2[j]);
                if (oc > fglob)
                {
                    fglob = oc;
                    xglob1 = x1[j];
                    xglob2 = x2[j];
                }
            }

            var log = new StringBuilder();
            log.AppendLine("iter\tbest_F\tbest_x1\tbest_x2\tworst_x1\tworst_x2");

            static string LiniaLogu(Klatka k) =>
                k.Krok + "\t"
                + k.Fglob.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                + k.Xglob1.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                + k.Xglob2.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                + k.Xworst1.ToString("0.0000", CultureInfo.InvariantCulture) + "\t"
                + k.Xworst2.ToString("0.0000", CultureInfo.InvariantCulture);

            xminWykres = xmin;
            xmaxWykres = xmax;
            rinercjiWykres = rinercji;
            rglobWykres = rglob;
            rlokWykres = rlok;
            PoliczSiatkeF(xmin, xmax, 100);

            historia.Clear();
            // krok 0 = start (bez pulli z aktualizacji)
            var k0 = ZrobKlatke(0, x1, x2, xlok1, xlok2, iner1, iner2, pullG1, pullG2, pullL1, pullL2, xglob1, xglob2, fglob);
            historia.Add(k0);
            log.AppendLine(LiniaLogu(k0));

            for (int iter = 1; iter <= ileIteracji; iter++)
            {
                double[] ocena = new double[n];
                int idxBest = 0;

                for (int j = 0; j < n; j++)
                {
                    ocena[j] = F(x1[j], x2[j]);
                    if (ocena[j] > ocena[idxBest]) idxBest = j;
                }

                if (ocena[idxBest] > fglob)
                {
                    xglob1 = x1[idxBest];
                    xglob2 = x2[idxBest];
                    fglob = ocena[idxBest];
                }

                for (int j = 0; j < n; j++)
                {
                    if (ocena[j] > F(xlok1[j], xlok2[j]))
                    {
                        xlok1[j] = x1[j];
                        xlok2[j] = x2[j];
                    }
                }

                // snapshot PRZED ruchem: pozycja + wektory tej aktualizacji
                for (int j = 0; j < n; j++)
                {
                    double rndglob = rnd.NextDouble();
                    double rndlok = rnd.NextDouble();

                    iner1[j] = v1[j] * rinercji;
                    iner2[j] = v2[j] * rinercji;
                    pullG1[j] = (xglob1 - x1[j]) * rglob * rndglob;
                    pullG2[j] = (xglob2 - x2[j]) * rglob * rndglob;
                    pullL1[j] = (xlok1[j] - x1[j]) * rlok * rndlok;
                    pullL2[j] = (xlok2[j] - x2[j]) * rlok * rndlok;
                }

                var klatka = ZrobKlatke(iter, x1, x2, xlok1, xlok2, iner1, iner2, pullG1, pullG2, pullL1, pullL2, xglob1, xglob2, fglob);
                historia.Add(klatka);
                log.AppendLine(LiniaLogu(klatka));

                for (int j = 0; j < n; j++)
                {
                    v1[j] = iner1[j] + pullG1[j] + pullL1[j];
                    v2[j] = iner2[j] + pullG2[j] + pullL2[j];
                    x1[j] = Clamp(x1[j] + v1[j], xmin, xmax);
                    x2[j] = Clamp(x2[j] + v2[j], xmin, xmax);
                }
            }

            log.AppendLine();
            log.AppendLine("Koniec: F=" + fglob.ToString("0.0000", CultureInfo.InvariantCulture)
                + "  x1=" + xglob1.ToString("0.0000", CultureInfo.InvariantCulture)
                + "  x2=" + xglob2.ToString("0.0000", CultureInfo.InvariantCulture));

            textLog.Text = log.ToString();
            textLog.SelectionStart = textLog.TextLength;
            textLog.ScrollToCaret();

            jestWynik = true;
            UstawSuwak(historia.Count - 1);
            pictureWykres.Invalidate();
        }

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
                g.DrawString("Uruchom START, aby zobaczyc populacje PSO.", font, Brushes.Gray, 20, 20);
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
            int ilePoziomow = 12;
            for (int k = 1; k < ilePoziomow; k++)
            {
                double poziom = fMin + fZakres * k / ilePoziomow;
                RysujIzolinie(g, pioroIzolinia, poziom, lewo, gora, poleX, poleY);
            }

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
                + "   rinercji=" + rinercjiWykres.ToString("0.##", CultureInfo.InvariantCulture)
                + "   rglob=" + rglobWykres.ToString("0.##", CultureInfo.InvariantCulture)
                + "   rlok=" + rlokWykres.ToString("0.##", CultureInfo.InvariantCulture)
                + "   naj.oc=" + klatka.Fglob.ToString("0.0000", CultureInfo.InvariantCulture);
            g.DrawString(naglowek, fontTytul, Brushes.Black, lewo, 4);

            float pxNaJedn = poleX / (float)zakres;

            using var pioroInercja = new Pen(Color.Cyan, 2.8f);
            using var pioroGlob = new Pen(Color.Red, 2.2f) { DashStyle = DashStyle.Dot };
            using var pioroLok = new Pen(Color.Black, 2.2f);
            using var pioroPula = new Pen(Color.Blue, 2.5f);
            using var pedzelBest = new SolidBrush(Color.Red);

            foreach (var c in klatka.Czastki)
            {
                float px = MapX(c.X1);
                float py = MapY(c.X2);

                RysujWektorPx(g, pioroInercja, px, py, c.Iner1, c.Iner2, pxNaJedn);

                float gx = MapX(klatka.Xglob1);
                float gy = MapY(klatka.Xglob2);
                if (Math.Abs(px - gx) + Math.Abs(py - gy) > 2)
                    g.DrawLine(pioroGlob, px, py, gx, gy);
                else
                    RysujWektorPx(g, pioroGlob, px, py, c.Glob1, c.Glob2, pxNaJedn);

                float lx = MapX(c.Lok1);
                float ly = MapY(c.Lok2);
                if (Math.Abs(px - lx) + Math.Abs(py - ly) > 3)
                    g.DrawLine(pioroLok, px, py, lx, ly);
                else
                    RysujWektorPx(g, pioroLok, px, py, c.PullLok1, c.PullLok2, pxNaJedn);

                g.DrawRectangle(pioroPula, px - 6, py - 6, 12, 12);
            }

            float bx = MapX(klatka.Xglob1);
            float by = MapY(klatka.Xglob2);
            g.FillEllipse(pedzelBest, bx - 5, by - 5, 10, 10);
            using (var pBest = new Pen(Color.DarkRed, 2f))
            {
                g.DrawLine(pBest, bx - 9, by, bx + 9, by);
                g.DrawLine(pBest, bx, by - 9, bx, by + 9);
            }

            // najgorszy w biezacej puli (min F) — pomaranczowy + X
            using var pedzelWorst = new SolidBrush(Color.DarkOrange);
            using var pioroWorst = new Pen(Color.OrangeRed, 2.5f);
            float wx = MapX(klatka.Xworst1);
            float wy = MapY(klatka.Xworst2);
            g.FillEllipse(pedzelWorst, wx - 6, wy - 6, 12, 12);
            g.DrawLine(pioroWorst, wx - 9, wy - 9, wx + 9, wy + 9);
            g.DrawLine(pioroWorst, wx - 9, wy + 9, wx + 9, wy - 9);

            float legX = lewo + poleX + 8;
            float legY = gora;
            g.FillRectangle(Brushes.White, legX - 4, legY - 4, 122, 148);
            g.DrawRectangle(Pens.Gray, legX - 4, legY - 4, 122, 148);

            g.FillEllipse(pedzelBest, legX, legY + 4, 8, 8);
            g.DrawString("os. naj", font, Brushes.Black, legX + 14, legY);

            g.FillEllipse(pedzelWorst, legX, legY + 24, 8, 8);
            g.DrawLine(pioroWorst, legX - 1, legY + 22, legX + 9, legY + 32);
            g.DrawLine(pioroWorst, legX - 1, legY + 32, legX + 9, legY + 22);
            g.DrawString("os. najg.", font, Brushes.Black, legX + 14, legY + 20);

            g.DrawLine(pioroInercja, legX, legY + 48, legX + 28, legY + 48);
            g.DrawString("inercja", font, Brushes.Black, legX + 34, legY + 40);

            g.DrawLine(pioroGlob, legX, legY + 68, legX + 28, legY + 68);
            g.DrawString("do opt. glob.", font, Brushes.Black, legX + 34, legY + 60);

            g.DrawLine(pioroLok, legX, legY + 88, legX + 28, legY + 88);
            g.DrawString("do opt. lok.", font, Brushes.Black, legX + 34, legY + 80);

            g.DrawRectangle(pioroPula, legX, legY + 106, 10, 10);
            g.DrawString("pula", font, Brushes.Black, legX + 14, legY + 104);
        }

        private static void RysujWektorPx(Graphics g, Pen pen, float px, float py, double dx, double dy, float pxNaJedn)
        {
            double dl = Math.Sqrt(dx * dx + dy * dy);
            if (dl < 1e-9)
                return;

            float sx = (float)(dx * pxNaJedn * 0.85);
            float sy = -(float)(dy * pxNaJedn * 0.85);
            float dlPx = (float)Math.Sqrt(sx * sx + sy * sy);
            if (dlPx < 28f)
            {
                float k = 28f / dlPx;
                sx *= k;
                sy *= k;
            }
            else if (dlPx > 90f)
            {
                float k = 90f / dlPx;
                sx *= k;
                sy *= k;
            }

            g.DrawLine(pen, px, py, px + sx, py + sy);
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

                    if (punkty.Count >= 2)
                        g.DrawLine(pen, punkty[0], punkty[1]);
                    if (punkty.Count >= 4)
                        g.DrawLine(pen, punkty[2], punkty[3]);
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
            if (Math.Abs(vB - vA) < 1e-12)
                return;

            double t = (poziom - vA) / (vB - vA);
            if (t < 0 || t > 1) return;

            double gx = ixA + t * (ixB - ixA);
            double gy = iyA + t * (iyB - iyA);

            float px = lewo + (float)gx * komX;
            float py = gora + (float)(n - gy) * komY;
            wynik.Add(new PointF(px, py));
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
