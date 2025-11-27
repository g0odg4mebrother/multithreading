namespace Zadanie    
{
    partial class DetailedAnalysisForm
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
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.ColumnChar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelTotalChars = new System.Windows.Forms.Label();
            this.labelUniqueChars = new System.Windows.Forms.Label();
            this.buttonClose = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnChar,
            this.ColumnCode,
            this.ColumnCount,
            this.ColumnPercentage});
            this.dataGridView.Location = new System.Drawing.Point(12, 80);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.Size = new System.Drawing.Size(460, 300);
            this.dataGridView.TabIndex = 0;
            // 
            // ColumnChar
            // 
            this.ColumnChar.HeaderText = "Символ";
            this.ColumnChar.Name = "ColumnChar";
            this.ColumnChar.ReadOnly = true;
            this.ColumnChar.Width = 80;
            // 
            // ColumnCode
            // 
            this.ColumnCode.HeaderText = "Код";
            this.ColumnCode.Name = "ColumnCode";
            this.ColumnCode.ReadOnly = true;
            this.ColumnCode.Width = 60;
            // 
            // ColumnCount
            // 
            this.ColumnCount.HeaderText = "Количество";
            this.ColumnCount.Name = "ColumnCount";
            this.ColumnCount.ReadOnly = true;
            this.ColumnCount.Width = 80;
            // 
            // ColumnPercentage
            // 
            this.ColumnPercentage.HeaderText = "Процент";
            this.ColumnPercentage.Name = "ColumnPercentage";
            this.ColumnPercentage.ReadOnly = true;
            this.ColumnPercentage.Width = 80;
            // 
            // labelTotalChars
            // 
            this.labelTotalChars.AutoSize = true;
            this.labelTotalChars.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTotalChars.Location = new System.Drawing.Point(10, 20);
            this.labelTotalChars.Name = "labelTotalChars";
            this.labelTotalChars.Size = new System.Drawing.Size(127, 15);
            this.labelTotalChars.TabIndex = 1;
            this.labelTotalChars.Text = "Всего символов: 0";
            // 
            // labelUniqueChars
            // 
            this.labelUniqueChars.AutoSize = true;
            this.labelUniqueChars.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelUniqueChars.Location = new System.Drawing.Point(10, 40);
            this.labelUniqueChars.Name = "labelUniqueChars";
            this.labelUniqueChars.Size = new System.Drawing.Size(160, 15);
            this.labelUniqueChars.TabIndex = 2;
            this.labelUniqueChars.Text = "Уникальных символов: 0";
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(397, 390);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 30);
            this.buttonClose.TabIndex = 3;
            this.buttonClose.Text = "Закрыть";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.labelTotalChars);
            this.groupBox1.Controls.Add(this.labelUniqueChars);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(460, 60);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Общая статистика";
            // 
            // DetailedAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 431);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.dataGridView);
            this.Name = "DetailedAnalysisForm";
            this.Text = "Детальный анализ символов";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Label labelTotalChars;
        private System.Windows.Forms.Label labelUniqueChars;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnChar;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPercentage;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}