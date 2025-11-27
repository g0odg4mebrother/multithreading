namespace Zadanie
{
    partial class CharCountForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.buttonCount = new System.Windows.Forms.Button();
            this.textBoxVowels = new System.Windows.Forms.TextBox();
            this.textBoxConsonants = new System.Windows.Forms.TextBox();
            this.textBoxSymbols = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonLoadExample = new System.Windows.Forms.Button();
            this.labelCharCount = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxTotal = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxSpaces = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxDigits = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonAnalyzeDetails = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(20, 40);
            this.textBoxInput.Multiline = true;
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxInput.Size = new System.Drawing.Size(350, 100);
            this.textBoxInput.TabIndex = 0;
            this.textBoxInput.TextChanged += new System.EventHandler(this.textBoxInput_TextChanged);
            // 
            // buttonCount
            // 
            this.buttonCount.Location = new System.Drawing.Point(20, 150);
            this.buttonCount.Name = "buttonCount";
            this.buttonCount.Size = new System.Drawing.Size(120, 30);
            this.buttonCount.TabIndex = 1;
            this.buttonCount.Text = "Подсчитать";
            this.buttonCount.UseVisualStyleBackColor = true;
            this.buttonCount.Click += new System.EventHandler(this.buttonCount_Click);
            // 
            // textBoxVowels
            // 
            this.textBoxVowels.Location = new System.Drawing.Point(100, 30);
            this.textBoxVowels.Name = "textBoxVowels";
            this.textBoxVowels.ReadOnly = true;
            this.textBoxVowels.Size = new System.Drawing.Size(60, 20);
            this.textBoxVowels.TabIndex = 2;
            // 
            // textBoxConsonants
            // 
            this.textBoxConsonants.Location = new System.Drawing.Point(100, 60);
            this.textBoxConsonants.Name = "textBoxConsonants";
            this.textBoxConsonants.ReadOnly = true;
            this.textBoxConsonants.Size = new System.Drawing.Size(60, 20);
            this.textBoxConsonants.TabIndex = 3;
            // 
            // textBoxSymbols
            // 
            this.textBoxSymbols.Location = new System.Drawing.Point(280, 60);
            this.textBoxSymbols.Name = "textBoxSymbols";
            this.textBoxSymbols.ReadOnly = true;
            this.textBoxSymbols.Size = new System.Drawing.Size(60, 20);
            this.textBoxSymbols.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Введите текст:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Гласные:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Согласные:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(200, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Символы:";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(150, 155);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(100, 20);
            this.progressBar.TabIndex = 9;
            this.progressBar.Visible = false;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(260, 160);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(44, 13);
            this.labelStatus.TabIndex = 10;
            this.labelStatus.Text = "Готов";
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(20, 190);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(120, 30);
            this.buttonClear.TabIndex = 11;
            this.buttonClear.Text = "Очистить";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonLoadExample
            // 
            this.buttonLoadExample.Location = new System.Drawing.Point(150, 190);
            this.buttonLoadExample.Name = "buttonLoadExample";
            this.buttonLoadExample.Size = new System.Drawing.Size(120, 30);
            this.buttonLoadExample.TabIndex = 12;
            this.buttonLoadExample.Text = "Загрузить пример";
            this.buttonLoadExample.UseVisualStyleBackColor = true;
            this.buttonLoadExample.Click += new System.EventHandler(this.buttonLoadExample_Click);
            // 
            // labelCharCount
            // 
            this.labelCharCount.AutoSize = true;
            this.labelCharCount.Location = new System.Drawing.Point(280, 20);
            this.labelCharCount.Name = "labelCharCount";
            this.labelCharCount.Size = new System.Drawing.Size(73, 13);
            this.labelCharCount.TabIndex = 13;
            this.labelCharCount.Text = "Символов: 0";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBoxTotal);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.textBoxSpaces);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.textBoxDigits);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBoxVowels);
            this.groupBox1.Controls.Add(this.textBoxConsonants);
            this.groupBox1.Controls.Add(this.textBoxSymbols);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(20, 230);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(350, 150);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Результаты подсчета";
            // 
            // textBoxTotal
            // 
            this.textBoxTotal.Location = new System.Drawing.Point(280, 120);
            this.textBoxTotal.Name = "textBoxTotal";
            this.textBoxTotal.ReadOnly = true;
            this.textBoxTotal.Size = new System.Drawing.Size(60, 20);
            this.textBoxTotal.TabIndex = 15;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(200, 123);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 13);
            this.label8.TabIndex = 14;
            this.label8.Text = "Всего:";
            // 
            // textBoxSpaces
            // 
            this.textBoxSpaces.Location = new System.Drawing.Point(280, 30);
            this.textBoxSpaces.Name = "textBoxSpaces";
            this.textBoxSpaces.ReadOnly = true;
            this.textBoxSpaces.Size = new System.Drawing.Size(60, 20);
            this.textBoxSpaces.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(200, 33);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Пробелы:";
            // 
            // textBoxDigits
            // 
            this.textBoxDigits.Location = new System.Drawing.Point(100, 90);
            this.textBoxDigits.Name = "textBoxDigits";
            this.textBoxDigits.ReadOnly = true;
            this.textBoxDigits.Size = new System.Drawing.Size(60, 20);
            this.textBoxDigits.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Цифры:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 123);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 13);
            this.label5.TabIndex = 9;
            // 
            // buttonAnalyzeDetails
            // 
            this.buttonAnalyzeDetails.Location = new System.Drawing.Point(280, 190);
            this.buttonAnalyzeDetails.Name = "buttonAnalyzeDetails";
            this.buttonAnalyzeDetails.Size = new System.Drawing.Size(90, 30);
            this.buttonAnalyzeDetails.TabIndex = 15;
            this.buttonAnalyzeDetails.Text = "Детали";
            this.buttonAnalyzeDetails.UseVisualStyleBackColor = true;
            this.buttonAnalyzeDetails.Click += new System.EventHandler(this.buttonAnalyzeDetails_Click);
            // 
            // CharCountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 400);
            this.Controls.Add(this.buttonAnalyzeDetails);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.labelCharCount);
            this.Controls.Add(this.buttonLoadExample);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonCount);
            this.Controls.Add(this.textBoxInput);
            this.Name = "CharCountForm";
            this.Text = "Подсчет символов";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxInput;
        private System.Windows.Forms.Button buttonCount;
        private System.Windows.Forms.TextBox textBoxVowels;
        private System.Windows.Forms.TextBox textBoxConsonants;
        private System.Windows.Forms.TextBox textBoxSymbols;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonLoadExample;
        private System.Windows.Forms.Label labelCharCount;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxDigits;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxSpaces;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxTotal;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonAnalyzeDetails;
    }
}