using System;
using System.Windows.Forms;

namespace Zadanie
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnFileCopy_Click(object sender, EventArgs e)
        {
            FileCopyForm fileCopyForm = new FileCopyForm();
            fileCopyForm.Show();
        }

        private void btnFactorial_Click(object sender, EventArgs e)
        {
            FactorialForm factorialForm = new FactorialForm();
            factorialForm.Show();
        }

        private void btnPower_Click(object sender, EventArgs e)
        {
            PowerForm powerForm = new PowerForm();
            powerForm.Show();
        }

        private void btnCharCount_Click(object sender, EventArgs e)
        {
            CharCountForm charCountForm = new CharCountForm();
            charCountForm.Show();
        }
    }
}