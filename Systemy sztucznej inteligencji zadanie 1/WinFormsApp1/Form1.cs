using System.Globalization;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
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
            comboMiara.SelectedIndex = 0; // od razu wybiera 1 z wybór z comba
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
            }
            catch (FormatException)
            {
                MessageBox.Show("Ka¿dy wiersz powinien mieæ postaæ x1,x2.");
            }
        }

        // Czyta plik wiersz po wierszu: "-0.0824,0.9435" -> punkt (-0.0824, 0.9435)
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

            int ileIteracji = 100;
            Random rnd = new Random();

            // 1. losowe, rozne probki jako srodki grup
            List<int> wylosowane = new List<int>();
            while (wylosowane.Count < k)
            {
                int indeks = rnd.Next(probki.Count);
                if (wylosowane.Contains(indeks) == false)
                {
                    wylosowane.Add(indeks);
                }
            }

            List<(double X1, double X2)> srodki = new List<(double X1, double X2)>();
            for (int j = 0; j < k; j++)
            {
                srodki.Add(probki[wylosowane[j]]);
            }

            // numer grupy dla kazdej probki
            int[] grupa = new int[probki.Count];

            for (int iter = 1; iter <= ileIteracji; iter++)
            {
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
            }

            string tekst = "";
            for (int j = 0; j < k; j++)
            {
                tekst = tekst + "Grupa " + (j + 1) + ": ("
                    + srodki[j].X1.ToString(CultureInfo.InvariantCulture) + ", "
                    + srodki[j].X2.ToString(CultureInfo.InvariantCulture) + ")\n";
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



            MessageBox.Show(tekst);
        }
    }
}