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
            return n * RecursiveFactorial(n - 1);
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

        public int RecursivePowercalculation(int Base, int Exponent)
        {

            if (Exponent == 0)
                return 1;

            return Base * RecursivePowercalculation(Base, Exponent - 1);
        }

        private void btnCalculateRecursivePower_Click(object sender, EventArgs e)
        {
            int result = RecursivePowercalculation(int.Parse(txtBaseInput.Text), int.Parse(txtExponentInput.Text));

            lblPowerResult.Text = $"Result: {result}";
        }

        public int RecursiveFibonacciSequence(int n)
        {

            if (n == 0)
                return 0;
            if (n == 1)
                return 1;

            return RecursiveFibonacciSequence(n - 1) + RecursiveFibonacciSequence(n - 2);

        }

        private void btnCalculateFibonacciSequence_Click(object sender, EventArgs e)
        {
            int result = RecursiveFibonacciSequence(int.Parse(txtFibonacciInput.Text));

            lblFibonacciResult.Text = $"Result: {result}";
        }
    }
}
