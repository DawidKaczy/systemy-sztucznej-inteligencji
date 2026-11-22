using System.Globalization;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private int[] grupa = Array.Empty<int>();
        private readonly List<(double X1, double X2)> srodki = new();
        private int[] grupaLewa = Array.Empty<int>();
        private readonly List<(double X1, double X2)> srodkiLewe = new();
        private bool jestWynik = false;
        private bool trybPorownania = false;
        private int iteracjaLewa = 0;
        private int iteracjaPrawa = 0;

        // Tu program trzyma wczytane punkty (x1, x2)
        private readonly List<(double X1, double X2)> probki = new();

        // Odleglosc miedzy punktem A (a1, a2) i punktem B (b1, b2).
        private double Odleglosc(double a1, double a2, double b1, double b2)
        {
            if (comboMiara.Text == "Euklidesowa")
            {
                double r1 = a1 - b1;
                double r2 = a2 - b2;
                double suma = r1 * r1 + r2 * r2;
                return Math.Sqrt(suma);
            }
            else if (comboMiara.Text == "Manhattan (taksówkowa)")
            {
                return Math.Abs(a1 - b1) + Math.Abs(a2 - b2);
            }
            else if (comboMiara.Text == "Czebyszewa")
            {
                double roznica1 = Math.Abs(a1 - b1);
                double roznica2 = Math.Abs(a2 - b2);
                return Math.Max(roznica1, roznica2);
            }
            else if (comboMiara.Text == "Tylko x1")
            {
                return Math.Abs(a1 - b1);
            }
            else
            {
                double mink = 2;
                double roznica1 = Math.Abs(a1 - b1);
                double roznica2 = Math.Abs(a2 - b2);
                double suma = Math.Pow(roznica1, mink) + Math.Pow(roznica2, mink);
                return Math.Pow(suma, 1.0 / mink);
            }
        }

        public Form1()
        {
            InitializeComponent();
            comboMiara.Items.Add("Euklidesowa");
            comboMiara.Items.Add("Manhattan (taksówkowa)");
            comboMiara.Items.Add("Czebyszewa");
            comboMiara.Items.Add("Minkowskiego");
            comboMiara.Items.Add("Tylko x1");
            comboMiara.SelectedIndex = 0; // od razu wybiera 1 z wybór z comba
            picturePrzed.Paint += picturePrzed_Paint;
            picturePo.Paint += picturePo_Paint;
            jestWynik = false;
            picturePrzed.Invalidate();
            picturePo.Invalidate();
        }



        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void labelPlik_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        private void buttonWczytaj_Click(object sender, EventArgs e)
        {
            // Okno wyboru pliku
            using var dialog = new OpenFileDialog
            {
                Title = "Wybierz plik z próbkami",
                Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var wczytane = WczytajProbki(dialog.FileName);
                if (wczytane.Count == 0)
                {
                    MessageBox.Show("Plik nie zawiera próbek.");
                    return;
                }

                probki.Clear();
                probki.AddRange(wczytane);
                labelPlik.Text = $"{Path.GetFileName(dialog.FileName)} ({probki.Count} próbek)";
                labelPlik.ForeColor = Color.Green;
                jestWynik = false;
                trybPorownania = false;
                picturePrzed.Invalidate();
                picturePo.Invalidate();
            }
            catch (FormatException)
            {
                MessageBox.Show("Ka¿dy wiersz powinien mieæ postaæ x1,x2.");
            }
        }

        private static List<(double X1, double X2)> WczytajProbki(string path)
        {
            var wynik = new List<(double X1, double X2)>();
            foreach (var line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',');
                wynik.Add((
                    double.Parse(parts[0].Trim(), CultureInfo.InvariantCulture),
                    double.Parse(parts[1].Trim(), CultureInfo.InvariantCulture)));
            }
            return wynik;
        }

        private void numericLiczbaGrup_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkBoxStaleIteracje_CheckedChanged(object sender, EventArgs e)
        {
            bool wlaczony = checkBoxStaleIteracje.Checked;
            numericIteracje.Enabled = wlaczony;
            numericIteracjev2.Enabled = wlaczony;
            label3.Enabled = wlaczony;
        }

        private static void ZapiszSnapshot(
            int[] zrodloGrupa,
            List<(double X1, double X2)> zrodloSrodki,
            out int[] docelowaGrupa,
            List<(double X1, double X2)> doceloweSrodki)
        {
            docelowaGrupa = (int[])zrodloGrupa.Clone();
            doceloweSrodki.Clear();
            doceloweSrodki.AddRange(zrodloSrodki);
        }

        private string OpisGrup(int numerIteracji, int[] grupy, List<(double X1, double X2)> srodkiGrup)
        {
            string tekst = "Po " + numerIteracji + " iteracjach:\n";
            int k = srodkiGrup.Count;
            for (int j = 0; j < k; j++)
            {
                int ile = 0;
                double minX1 = 0, maxX1 = 0, minX2 = 0, maxX2 = 0;
                bool pierwszy = true;

                for (int s = 0; s < probki.Count; s++)
                {
                    if (s >= grupy.Length || grupy[s] != j)
                        continue;

                    if (pierwszy)
                    {
                        minX1 = maxX1 = probki[s].X1;
                        minX2 = maxX2 = probki[s].X2;
                        pierwszy = false;
                    }
                    else
                    {
                        if (probki[s].X1 < minX1) minX1 = probki[s].X1;
                        if (probki[s].X1 > maxX1) maxX1 = probki[s].X1;
                        if (probki[s].X2 < minX2) minX2 = probki[s].X2;
                        if (probki[s].X2 > maxX2) maxX2 = probki[s].X2;
                    }
                    ile++;
                }

                tekst += "Grupa " + (j + 1) + ":\n";
                tekst += "  Srodek: ("
                    + srodkiGrup[j].X1.ToString(CultureInfo.InvariantCulture) + ", "
                    + srodkiGrup[j].X2.ToString(CultureInfo.InvariantCulture) + ")\n";
                tekst += "  Liczba probek: " + ile + "\n";
                if (ile > 0)
                {
                    tekst += "  x1: min=" + minX1.ToString(CultureInfo.InvariantCulture)
                        + ", max=" + maxX1.ToString(CultureInfo.InvariantCulture) + "\n";
                    tekst += "  x2: min=" + minX2.ToString(CultureInfo.InvariantCulture)
                        + ", max=" + maxX2.ToString(CultureInfo.InvariantCulture) + "\n";
                }
            }
            return tekst + "\n";
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (probki.Count == 0)
            {
                MessageBox.Show("Najpierw wczytaj plik CSV.");
                return;
            }

            int k = (int)numericLiczbaGrup.Value;
            if (k > probki.Count)
            {
                MessageBox.Show("Liczba grup nie moze byc wieksza niz liczba probek.");
                return;
            }

            bool staleIteracje = checkBoxStaleIteracje.Checked;
            int iterLewa = (int)numericIteracje.Value;
            int iterPrawa = (int)numericIteracjev2.Value;
            int ileIteracji = staleIteracje ? Math.Max(iterLewa, iterPrawa) : 100;

            if (staleIteracje && iterLewa > iterPrawa)
            {
                MessageBox.Show("Lewa liczba iteracji nie moze byc wieksza od prawej.");
                return;
            }

            Random rnd = new Random();

            List<int> wylosowane = new List<int>();
            while (wylosowane.Count < k)
            {
                int indeks = rnd.Next(probki.Count);
                if (wylosowane.Contains(indeks) == false)
                {
                    wylosowane.Add(indeks);
                }
            }

            srodki.Clear();
            for (int j = 0; j < k; j++)
            {
                srodki.Add(probki[wylosowane[j]]);
            }

            grupa = new int[probki.Count];
            int[] staraGrupa = new int[probki.Count];
            int wykonaneIteracje = 0;
            grupaLewa = Array.Empty<int>();
            srodkiLewe.Clear();
            trybPorownania = false;

            for (int iter = 1; iter <= ileIteracji; iter++)
            {
                wykonaneIteracje = iter;

                for (int s = 0; s < probki.Count; s++)
                    staraGrupa[s] = grupa[s];

                // 2. przypisz probke do najblizszego srodka
                for (int s = 0; s < probki.Count; s++)
                {
                    int najblizsza = 0;
                    double najmniejsza = Odleglosc(probki[s].X1, probki[s].X2, srodki[0].X1, srodki[0].X2);

                    for (int j = 1; j < k; j++)
                    {
                        double d = Odleglosc(probki[s].X1, probki[s].X2, srodki[j].X1, srodki[j].X2);
                        if (d < najmniejsza)
                        {
                            najmniejsza = d;
                            najblizsza = j;
                        }
                    }

                    grupa[s] = najblizsza;
                }

                // 3. nowy srodek = srednia probek w grupie
                for (int j = 0; j < k; j++)
                {
                    double sumaX1 = 0;
                    double sumaX2 = 0;
                    int ile = 0;

                    for (int s = 0; s < probki.Count; s++)
                    {
                        if (grupa[s] == j)
                        {
                            sumaX1 = sumaX1 + probki[s].X1;
                            sumaX2 = sumaX2 + probki[s].X2;
                            ile = ile + 1;
                        }
                    }

                    if (ile == 0)
                    {
                        continue;
                    }

                    srodki[j] = (sumaX1 / ile, sumaX2 / ile);
                }

                if (staleIteracje && iter == iterLewa)
                {
                    ZapiszSnapshot(grupa, srodki, out grupaLewa, srodkiLewe);
                }

                bool zmiana = false;
                for (int s = 0; s < probki.Count; s++)
                {
                    if (grupa[s] != staraGrupa[s])
                    {
                        zmiana = true;
                        break;
                    }
                }

                if (!staleIteracje && !zmiana && iter > 1)
                    break;
            }

            trybPorownania = staleIteracje && grupaLewa.Length > 0;
            iteracjaLewa = iterLewa;
            iteracjaPrawa = wykonaneIteracje;

            string tekst = "Wykonane iteracje: " + wykonaneIteracje + "\n\n";
            if (trybPorownania)
            {
                tekst += OpisGrup(iterLewa, grupaLewa, srodkiLewe);
                tekst += OpisGrup(wykonaneIteracje, grupa, srodki);
            }
            else
            {
                for (int j = 0; j < k; j++)
                {
                    tekst = tekst + "Grupa " + (j + 1) + ": ("
                        + srodki[j].X1.ToString(CultureInfo.InvariantCulture) + ", "
                        + srodki[j].X2.ToString(CultureInfo.InvariantCulture) + ")\n";
                }
            }

            // Zapis do pliku csv
            DirectoryInfo katalog = new DirectoryInfo(AppContext.BaseDirectory);
            while (katalog != null && katalog.GetFiles("*.sln").Length == 0)
            {
                katalog = katalog.Parent;
            }

            string start = AppContext.BaseDirectory;
            if (katalog != null)
            {
                start = katalog.FullName;
            }

            string folder = Path.Combine(start, "wyniki");

            Directory.CreateDirectory(folder);

            foreach (string stary in Directory.GetFiles(folder, "*.csv"))
            {
                File.Delete(stary);
            }

            for (int j = 0; j < k; j++)
            {
                List<string> linie = new List<string>();

                for (int s = 0; s < probki.Count; s++)
                {
                    if (grupa[s] == j)
                    {
                        linie.Add(
                            probki[s].X1.ToString(CultureInfo.InvariantCulture) + "," +
                            probki[s].X2.ToString(CultureInfo.InvariantCulture));
                    }
                }

                string plik = Path.Combine(folder, "grupa" + (j + 1) + ".csv");
                File.WriteAllLines(plik, linie);
            }



            jestWynik = true;
            picturePrzed.Invalidate();
            picturePo.Invalidate();
            MessageBox.Show(tekst);
        }

        private void Rysuj(
            Graphics g,
            int szer,
            int wys,
            string tytul,
            bool koloruj,
            int[] grupy,
            List<(double X1, double X2)> srodkiGrup)
        {
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using var fontTytul = new Font("Segoe UI", 11, FontStyle.Bold);
            using var fontOs = new Font("Segoe UI", 8);
            using var pedzelTekst = new SolidBrush(Color.FromArgb(40, 40, 40));
            using var pioroOs = new Pen(Color.Black, 1.5f);
            using var pioroSiatka = new Pen(Color.FromArgb(225, 225, 225), 1);

            var rozmiarTytulu = g.MeasureString(tytul, fontTytul);
            g.DrawString(tytul, fontTytul, pedzelTekst, (szer - rozmiarTytulu.Width) / 2, 4);

            if (probki.Count == 0)
                return;

            int lewo = 52;
            int dol = 44;
            int gora = 36;
            int prawo = koloruj ? 120 : 18;

            double minX = probki[0].X1, maxX = probki[0].X1;
            double minY = probki[0].X2, maxY = probki[0].X2;
            for (int s = 1; s < probki.Count; s++)
            {
                if (probki[s].X1 < minX) minX = probki[s].X1;
                if (probki[s].X1 > maxX) maxX = probki[s].X1;
                if (probki[s].X2 < minY) minY = probki[s].X2;
                if (probki[s].X2 > maxY) maxY = probki[s].X2;
            }

            minX = minX - 0.3;
            minY = minY - 0.3;
            double zakresX = (maxX - minX) + 0.3;
            double zakresY = (maxY - minY) + 0.3;
            if (zakresX == 0) zakresX = 1;
            if (zakresY == 0) zakresY = 1;

            int poleX = szer - lewo - prawo;
            int poleY = wys - gora - dol;

            int ileKresek = 4;
            for (int i = 0; i <= ileKresek; i++)
            {
                double u = i / (double)ileKresek;
                float x = lewo + (float)(u * poleX);
                float y = gora + poleY - (float)(u * poleY);

                g.DrawLine(pioroSiatka, x, gora, x, gora + poleY);
                g.DrawLine(pioroSiatka, lewo, y, lewo + poleX, y);

                string napisX = (minX + u * zakresX).ToString("0.00", CultureInfo.InvariantCulture);
                string napisY = (minY + u * zakresY).ToString("0.00", CultureInfo.InvariantCulture);

                var rozX = g.MeasureString(napisX, fontOs);
                var rozY = g.MeasureString(napisY, fontOs);
                g.DrawString(napisX, fontOs, pedzelTekst, x - rozX.Width / 2, gora + poleY + 4);
                g.DrawString(napisY, fontOs, pedzelTekst, lewo - rozY.Width - 6, y - rozY.Height / 2);
            }

            g.DrawLine(pioroOs, lewo, gora, lewo, gora + poleY);
            g.DrawLine(pioroOs, lewo, gora + poleY, lewo + poleX, gora + poleY);
            g.DrawString("x1", fontOs, Brushes.Black, lewo + poleX / 2 - 8, wys - 16);
            g.DrawString("x2", fontOs, Brushes.Black, lewo + 4, gora - 16);

            Color[] kolory =
            {
                Color.Red, Color.Blue, Color.Green, Color.Orange,
                Color.Purple, Color.Brown, Color.Teal, Color.Magenta,
                Color.DarkGoldenrod, Color.Navy, Color.Crimson, Color.DarkCyan,
                Color.Olive, Color.DeepPink, Color.SaddleBrown, Color.DarkGreen,
                Color.SteelBlue, Color.DarkOrange, Color.Indigo, Color.MediumVioletRed
            };

            for (int s = 0; s < probki.Count; s++)
            {
                float px = lewo + (float)((probki[s].X1 - minX) / zakresX * poleX);
                float py = gora + poleY - (float)((probki[s].X2 - minY) / zakresY * poleY);

                Color kolor = Color.Gray;
                if (koloruj && s < grupy.Length)
                    kolor = kolory[grupy[s] % kolory.Length];

                using var pedzel = new SolidBrush(kolor);
                g.FillEllipse(pedzel, px - 3, py - 3, 6, 6);
            }

            if (!koloruj)
                return;

            for (int j = 0; j < srodkiGrup.Count; j++)
            {
                float px = lewo + (float)((srodkiGrup[j].X1 - minX) / zakresX * poleX);
                float py = gora + poleY - (float)((srodkiGrup[j].X2 - minY) / zakresY * poleY);
                g.FillRectangle(Brushes.Black, px - 4, py - 4, 8, 8);
            }

            int lx = lewo + poleX + 14;
            int ly = gora;
            int ileGrup = srodkiGrup.Count;
            for (int j = 0; j < ileGrup; j++)
            {
                using var pedzel = new SolidBrush(kolory[j % kolory.Length]);
                g.FillEllipse(pedzel, lx, ly + j * 20, 10, 10);
                g.DrawString("Grupa " + (j + 1), fontOs, pedzelTekst, lx + 16, ly + j * 20 - 2);
            }

            int ySrodek = ly + ileGrup * 20 + 8;
            g.FillRectangle(Brushes.Black, lx, ySrodek, 10, 10);
            g.DrawString("Srodek", fontOs, pedzelTekst, lx + 16, ySrodek - 2);
        }

        private void picturePrzed_Paint(object sender, PaintEventArgs e)
        {
            if (trybPorownania)
            {
                Rysuj(
                    e.Graphics,
                    picturePrzed.Width,
                    picturePrzed.Height,
                    "Po " + iteracjaLewa + " iteracjach",
                    true,
                    grupaLewa,
                    srodkiLewe);
            }
            else
            {
                Rysuj(
                    e.Graphics,
                    picturePrzed.Width,
                    picturePrzed.Height,
                    "Przed grupowaniem",
                    false,
                    grupa,
                    srodki);
            }
        }

        private void picturePo_Paint(object sender, PaintEventArgs e)
        {
            string tytul = trybPorownania
                ? "Po " + iteracjaPrawa + " iteracjach"
                : "Po grupowaniu";

            Rysuj(
                e.Graphics,
                picturePo.Width,
                picturePo.Height,
                tytul,
                jestWynik,
                grupa,
                srodki);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
