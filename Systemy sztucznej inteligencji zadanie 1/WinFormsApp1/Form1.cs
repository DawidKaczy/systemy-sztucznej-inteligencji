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
            if (probki.Count < 2)
            {
                MessageBox.Show("Najpierw wczytaj plik CSV.");
                return;
            }

            double d = Odleglosc(probki[0].X1, probki[0].X2, probki[1].X1, probki[1].X2);
            MessageBox.Show("Odleg³o?æ miêdzy pierwsz¹ i drug¹ próbk¹: " + d.ToString(CultureInfo.InvariantCulture));
        }
    }
}