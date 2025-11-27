using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Zadanie
{
    public partial class CharCountForm : Form
    {
        public CharCountForm()
        {
            InitializeComponent();
        }

        private async void buttonCount_Click(object sender, EventArgs e)
        {
            string inputText = textBoxInput.Text;

            if (string.IsNullOrWhiteSpace(inputText))
            {
                MessageBox.Show("Введите текст для анализа.", "Предупреждение",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            buttonCount.Enabled = false;
            progressBar.Visible = true;
            labelStatus.Text = "Подсчет символов...";

            try
            {
                var counts = await CountCharactersAsync(inputText);

                textBoxVowels.Text = counts.Vowels.ToString();
                textBoxConsonants.Text = counts.Consonants.ToString();
                textBoxDigits.Text = counts.Digits.ToString();
                textBoxSpaces.Text = counts.Spaces.ToString();
                textBoxSymbols.Text = counts.Symbols.ToString();
                textBoxTotal.Text = counts.Total.ToString();

                labelStatus.Text = "Подсчет завершен";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при подсчете символов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelStatus.Text = "Ошибка";
            }
            finally
            {
                buttonCount.Enabled = true;
                progressBar.Visible = false;
            }
        }

        private Task<(int Vowels, int Consonants, int Digits, int Spaces, int Symbols, int Total)>
            CountCharactersAsync(string input)
        {
            return Task.Run(() =>
            {
                int vowels = 0, consonants = 0, digits = 0, spaces = 0, symbols = 0;
                string vowelsLetters = "аеёиоуыэюяaeiouAEIOUАЕЁИОУЫЭЮЯ";

                System.Threading.Thread.Sleep(500);

                foreach (char c in input)
                {
                    if (char.IsLetter(c))
                    {
                        if (vowelsLetters.IndexOf(c.ToString(), StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            vowels++;
                        }
                        else
                            consonants++;
                    }
                    else if (char.IsDigit(c))
                    {
                        digits++;
                    }
                    else if (char.IsWhiteSpace(c))
                    {
                        spaces++;
                    }
                    else
                    {
                        symbols++;
                    }
                }

                int total = vowels + consonants + digits + spaces + symbols;

                return (vowels, consonants, digits, spaces, symbols, total);
            });
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxInput.Clear();
            textBoxVowels.Clear();
            textBoxConsonants.Clear();
            textBoxDigits.Clear();
            textBoxSpaces.Clear();
            textBoxSymbols.Clear();
            textBoxTotal.Clear();
            labelStatus.Text = "Готов";
            textBoxInput.Focus();
        }

        private void buttonLoadExample_Click(object sender, EventArgs e)
        {
            textBoxInput.Text = "Hello World! Привет Мир! 12345 @#$%";
            labelStatus.Text = "Пример загружен";
        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {
            labelCharCount.Text = $"Символов: {textBoxInput.Text.Length}";
        }

        private void buttonAnalyzeDetails_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxInput.Text))
            {
                MessageBox.Show("Введите текст для детального анализа.", "Предупреждение",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DetailedAnalysisForm detailsForm = new DetailedAnalysisForm(textBoxInput.Text);
            detailsForm.ShowDialog();
        }
    }
}