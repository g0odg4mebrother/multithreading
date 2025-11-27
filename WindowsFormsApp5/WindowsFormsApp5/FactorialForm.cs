using System;
using System.Numerics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zadanie
{
    public partial class FactorialForm : Form
    {
        public FactorialForm()
        {
            InitializeComponent();
        }

        private async void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxNumber.Text, out int number) && number >= 0)
            {
                textBoxResult.Text = "Вычисление...";
                buttonCalculate.Enabled = false;

                try
                {
                    BigInteger result = await CalculateFactorialAsync(number);
                    textBoxResult.Text = $"{number}! = {result}";
                }
                catch (Exception ex)
                {
                    textBoxResult.Text = $"Ошибка: {ex.Message}";
                }
                finally
                {
                    buttonCalculate.Enabled = true;
                }
            }
            else
            {
                textBoxResult.Text = "Введите корректное неотрицательное число.";
            }
        }

        private Task<BigInteger> CalculateFactorialAsync(int number)
        {
            return Task.Run(() => CalculateFactorial(number));
        }

        private BigInteger CalculateFactorial(int n)
        {
            BigInteger result = BigInteger.One;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}