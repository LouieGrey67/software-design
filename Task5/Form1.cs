using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            int[] numbers = { 3, 1, 5, 2, 4 };

            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for (int j = 0; j < numbers.Length - i - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                   
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }

            listBoxResults.DataSource = numbers;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            int[] numbers = { 3, 1, 5, 2, 4 };
            Class1 sorter = new Class1();
            int[] sorted = sorter.SortDescending(numbers);

            listBoxResults.DataSource = sorted;

        }
    }
}
