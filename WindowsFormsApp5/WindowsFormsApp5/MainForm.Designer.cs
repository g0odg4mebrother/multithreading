namespace Zadanie
{
    partial class MainForm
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
            this.btnFileCopy = new System.Windows.Forms.Button();
            this.btnFactorial = new System.Windows.Forms.Button();
            this.btnPower = new System.Windows.Forms.Button();
            this.btnCharCount = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnFileCopy
            // 
            this.btnFileCopy.Location = new System.Drawing.Point(50, 60);
            this.btnFileCopy.Name = "btnFileCopy";
            this.btnFileCopy.Size = new System.Drawing.Size(200, 40);
            this.btnFileCopy.TabIndex = 0;
            this.btnFileCopy.Text = "Копирование файлов";
            this.btnFileCopy.UseVisualStyleBackColor = true;
            this.btnFileCopy.Click += new System.EventHandler(this.btnFileCopy_Click);
            // 
            // btnFactorial
            // 
            this.btnFactorial.Location = new System.Drawing.Point(50, 120);
            this.btnFactorial.Name = "btnFactorial";
            this.btnFactorial.Size = new System.Drawing.Size(200, 40);
            this.btnFactorial.TabIndex = 1;
            this.btnFactorial.Text = "Вычисление факториала";
            this.btnFactorial.UseVisualStyleBackColor = true;
            this.btnFactorial.Click += new System.EventHandler(this.btnFactorial_Click);
            // 
            // btnPower
            // 
            this.btnPower.Location = new System.Drawing.Point(50, 180);
            this.btnPower.Name = "btnPower";
            this.btnPower.Size = new System.Drawing.Size(200, 40);
            this.btnPower.TabIndex = 2;
            this.btnPower.Text = "Возведение в степень";
            this.btnPower.UseVisualStyleBackColor = true;
            this.btnPower.Click += new System.EventHandler(this.btnPower_Click);
            // 
            // btnCharCount
            // 
            this.btnCharCount.Location = new System.Drawing.Point(50, 240);
            this.btnCharCount.Name = "btnCharCount";
            this.btnCharCount.Size = new System.Drawing.Size(200, 40);
            this.btnCharCount.TabIndex = 3;
            this.btnCharCount.Text = "Подсчет символов";
            this.btnCharCount.UseVisualStyleBackColor = true;
            this.btnCharCount.Click += new System.EventHandler(this.btnCharCount_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(45, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 24);
            this.label1.TabIndex = 4;
            this.label1.Text = "Выберите операцию:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCharCount);
            this.Controls.Add(this.btnPower);
            this.Controls.Add(this.btnFactorial);
            this.Controls.Add(this.btnFileCopy);
            this.Name = "MainForm";
            this.Text = "Главное меню";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFileCopy;
        private System.Windows.Forms.Button btnFactorial;
        private System.Windows.Forms.Button btnPower;
        private System.Windows.Forms.Button btnCharCount;
        private System.Windows.Forms.Label label1;
    }
}