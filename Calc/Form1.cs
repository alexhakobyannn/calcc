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
            var bt = sender as Button;
            if (txDisplay.Text == "0")
                txDisplay.Text = "";

            txDisplay.Text += bt?.Text;
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
    }
}
