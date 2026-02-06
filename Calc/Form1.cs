namespace Calc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btOne_Click(object sender, EventArgs e)
        {
            if (txDisplay.Text == "0")
                txDisplay.Text = "";

            if (txDisplay.Text.Length > 7)
                return;

            txDisplay.Text += btOne.Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
    }
}
