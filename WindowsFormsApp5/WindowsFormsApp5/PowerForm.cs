using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zadanie
{
    public partial class PowerForm : Form
    {
        public PowerForm()
        {
            InitializeComponent();
        }

        private async void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBoxBase.Text, out double number) &&
                int.TryParse(textBoxExponent.Text, out int exponent))
            {
                textBoxResult.Text = "Вычисление...";
                buttonCalculate.Enabled = false;

                try
                {
                    await Task.Delay(1000);

                    double result = await CalculatePowerAsync(number, exponent);
                    textBoxResult.Text = $"{number} ^ {exponent} = {result}";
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
                textBoxResult.Text = "Введите корректное число и степень.";
            }
        }

        private Task<double> CalculatePowerAsync(double baseNumber, int exponent)
        {
            return Task.Run(() =>
            {
                if (exponent == 0) return 1.0;
                if (baseNumber == 0) return 0.0;

                double result = 1.0;
                int absExponent = Math.Abs(exponent);

                for (int i = 0; i < absExponent; i++)
                {
                    result *= baseNumber;
                }

                if (exponent < 0)
                {
                    result = 1.0 / result;
                }

                return result;
            });
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxBase.Clear();
            textBoxExponent.Clear();
            textBoxResult.Clear();
            textBoxBase.Focus();
        }

        private void textBoxBase_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void textBoxExponent_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
            {
                e.Handled = true;
            }
        }

        private void buttonExample_Click(object sender, EventArgs e)
        {
            textBoxBase.Text = "2.5";
            textBoxExponent.Text = "3";
        }
    }
}