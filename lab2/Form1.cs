namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public int RecursiveFactorial(int n)
        {
            if (n == 0) return 1;
            return n = RecursiveFactorial(n - 1);
        }

        private void btnCalculateFactorial_Click(object sender, EventArgs e)
        {
            int number = int.Parse(txtInput.Text);
            int result = RecursiveFactorial(number);
            lblResult.Text = $"Factorial: {result}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public int RecursiveSum(int[] numbers, int n)
        {
            if (n == 0) return numbers[0];
            return numbers[n] + RecursiveSum(numbers, n - 1);
        }

        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            int[] numbers = txtArrayInput.Text.Split(',').Select(int.Parse).ToArray();
            int result = RecursiveSum(numbers, numbers.Length - 1);
            lblSumResult.Text = $"sum:{result} ";
        }

        public int RecursivePowercalculation(int Base, int Exponent, int result)
        {
            return result = Base * Exponent;
        }

        private void btnCalculateRecursivePower_Click(object sender, EventArgs e)
        {
            int result = RecursivePowercalculation(int.Parse(txtBaseInput.Text), int.Parse(txtExponentInput.Text), 0);

            lblPowerResult.Text = $"Result: {result}";
        }
    }
}
