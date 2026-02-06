namespace Calc
{
    public partial class Form1 : Form
    {
        private decimal num1 = 0;
        private decimal num2 = 0;
        private string operation = string.Empty;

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
            if (txDisplay.Text == "0" || txDisplay.Text == "Cannot divide by zero")
                txDisplay.Text = "";

            txDisplay.Text += bt?.Text;
        }

        private void btRevers_Click(object sender, EventArgs e)
        {
            double displayValue = double.Parse(txDisplay.Text);
            if (displayValue != 0)
            {
                displayValue = -displayValue;
                txDisplay.Text = displayValue.ToString();
            }
        }

        private void btRemove_Click(object sender, EventArgs e)
        {
            var text = txDisplay.Text;
            txDisplay.Text = text.Remove(text.Length - 1, 1);
            if (txDisplay.Text.Length < 1)
                txDisplay.Text = "0";
        }

        private void btDecimalSeparator_Click(object sender, EventArgs e)
        {
            if (txDisplay.Text.Contains("."))
                return;

            txDisplay.Text += ".";
        }

        private void btPlus_Click(object sender, EventArgs e)
        {
            var bt = sender as Button;
            num1 = decimal.Parse(txDisplay.Text);
            txDisplay.Text = "0";
            operation = bt.Text;
        }

        private void btResult(object sender, EventArgs e)
        {
            num2 = decimal.Parse(txDisplay.Text);
            switch (operation)
            {
                case "+":
                    txDisplay.Text = (num1 + num2).ToString();
                    break;
                case "-":
                    txDisplay.Text = (num1 - num2).ToString();
                    break;
                case "x":
                    txDisplay.Text = (num1 * num2).ToString();
                    break;
                case "÷":
                    if (num2 == 0)
                        txDisplay.Text = "Cannot divide by zero";
                    else
                        txDisplay.Text = (num1 / num2).ToString();
                    break;
            }
        }
    }
}
