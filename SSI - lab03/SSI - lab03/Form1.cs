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

        public Form1()
        {
            InitializeComponent();
            Text = "lab03 - bitmapy";
            var pb = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            pb.Paint += picture_Paint;
            Controls.Add(pb);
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
