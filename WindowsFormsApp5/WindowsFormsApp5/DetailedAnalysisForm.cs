using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Zadanie
{
    public partial class DetailedAnalysisForm : Form
    {
        private string _inputText;

        public DetailedAnalysisForm(string text)
        {
            InitializeComponent();
            _inputText = text;
            AnalyzeText();
        }

        private void AnalyzeText()
        {
            if (string.IsNullOrEmpty(_inputText))
                return;

            var charFrequency = new Dictionary<char, int>();
            foreach (char c in _inputText)
            {
                if (charFrequency.ContainsKey(c))
                    charFrequency[c]++;
                else
                    charFrequency[c] = 1;
            }

            var sortedChars = new List<KeyValuePair<char, int>>(charFrequency);
            sortedChars.Sort((x, y) => y.Value.CompareTo(x.Value));

            dataGridView.Rows.Clear();
            foreach (var pair in sortedChars)
            {
                string charDisplay = pair.Key == ' ' ? "[ПРОБЕЛ]" :
                                   pair.Key == '\t' ? "[TAB]" :
                                   pair.Key == '\r' ? "[CR]" :
                                   pair.Key == '\n' ? "[LF]" :
                                   pair.Key.ToString();

                string charCode = $"{(int)pair.Key}";

                dataGridView.Rows.Add(charDisplay, charCode, pair.Value,
                                    $"{(double)pair.Value / _inputText.Length * 100:F2}%");
            }

            labelTotalChars.Text = $"Всего символов: {_inputText.Length}";
            labelUniqueChars.Text = $"Уникальных символов: {charFrequency.Count}";
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}