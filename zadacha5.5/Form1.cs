namespace zadacha5._5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Point point1 = new Point(10, 20);
            (int x, int y) = point1;

            Point point2 = new Point(5, 7);
            (_, int y2) = point2;

            label1.Text = $"Точка 1: X = {x}, Y = {y}";
            label2.Text = $"Точка 2: Y = {y2} (X проигнорирован)";
        }
    }
}
