namespace Tyuiu.KarankevichVI.Sprint6.Task5.V3
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxTask_KVI = new GroupBox();
            buttonHelp_KVI = new Button();
            buttonOpenFile_KVI = new Button();
            buttonDone_KVI = new Button();
            textBoxTask_KVI = new TextBox();
            groupBoxResult_KVI = new GroupBox();
            dataGridViewNums_KVI = new DataGridView();
            chartDiag_KVI = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxTask_KVI.SuspendLayout();
            groupBoxResult_KVI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_KVI).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDiag_KVI).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.Controls.Add(buttonHelp_KVI);
            groupBoxTask_KVI.Controls.Add(buttonOpenFile_KVI);
            groupBoxTask_KVI.Controls.Add(buttonDone_KVI);
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(12, 12);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(940, 82);
            groupBoxTask_KVI.TabIndex = 0;
            groupBoxTask_KVI.TabStop = false;
            groupBoxTask_KVI.Text = "Условие";
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.BackColor = Color.LightBlue;
            buttonHelp_KVI.Cursor = Cursors.Hand;
            buttonHelp_KVI.Location = new Point(853, 19);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(75, 54);
            buttonHelp_KVI.TabIndex = 3;
            buttonHelp_KVI.Text = "Справка";
            buttonHelp_KVI.UseVisualStyleBackColor = false;
            buttonHelp_KVI.Click += this.buttonHelp_KVI_Click;
            // 
            // buttonOpenFile_KVI
            // 
            buttonOpenFile_KVI.BackColor = Color.DodgerBlue;
            buttonOpenFile_KVI.Cursor = Cursors.Hand;
            buttonOpenFile_KVI.Location = new Point(762, 19);
            buttonOpenFile_KVI.Name = "buttonOpenFile_KVI";
            buttonOpenFile_KVI.Size = new Size(75, 54);
            buttonOpenFile_KVI.TabIndex = 2;
            buttonOpenFile_KVI.Text = "Открыть файл";
            buttonOpenFile_KVI.UseVisualStyleBackColor = false;
            buttonOpenFile_KVI.Click += this.buttonOpenFile_KVI_Click;
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.BackColor = Color.LimeGreen;
            buttonDone_KVI.Cursor = Cursors.Hand;
            buttonDone_KVI.Location = new Point(661, 19);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(83, 54);
            buttonDone_KVI.TabIndex = 1;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = false;
            buttonDone_KVI.Click += this.buttonDone_KVI_Click;
            // 
            // textBoxTask_KVI
            // 
            textBoxTask_KVI.Location = new Point(13, 19);
            textBoxTask_KVI.Multiline = true;
            textBoxTask_KVI.Name = "textBoxTask_KVI";
            textBoxTask_KVI.ReadOnly = true;
            textBoxTask_KVI.Size = new Size(508, 57);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = "Прочитать данные из файла InPutFileTask5V3.txt. Вывести в dataGridView. Вывести все вещественные числа.  Построить диаграмму по этим значениям.";
            // 
            // groupBoxResult_KVI
            // 
            groupBoxResult_KVI.Controls.Add(chartDiag_KVI);
            groupBoxResult_KVI.Controls.Add(dataGridViewNums_KVI);
            groupBoxResult_KVI.Location = new Point(12, 100);
            groupBoxResult_KVI.Name = "groupBoxResult_KVI";
            groupBoxResult_KVI.Size = new Size(940, 329);
            groupBoxResult_KVI.TabIndex = 1;
            groupBoxResult_KVI.TabStop = false;
            groupBoxResult_KVI.Text = "Вывод данных";
            // 
            // dataGridViewNums_KVI
            // 
            dataGridViewNums_KVI.AllowUserToAddRows = false;
            dataGridViewNums_KVI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_KVI.ColumnHeadersVisible = false;
            dataGridViewNums_KVI.Location = new Point(12, 22);
            dataGridViewNums_KVI.Name = "dataGridViewNums_KVI";
            dataGridViewNums_KVI.ReadOnly = true;
            dataGridViewNums_KVI.RowHeadersVisible = false;
            dataGridViewNums_KVI.Size = new Size(167, 292);
            dataGridViewNums_KVI.TabIndex = 0;
            // 
            // chartDiag_KVI
            // 
            chartArea4.Name = "ChartArea1";
            chartDiag_KVI.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            chartDiag_KVI.Legends.Add(legend4);
            chartDiag_KVI.Location = new Point(185, 22);
            chartDiag_KVI.Name = "chartDiag_KVI";
            series4.ChartArea = "ChartArea1";
            series4.IsVisibleInLegend = false;
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            chartDiag_KVI.Series.Add(series4);
            chartDiag_KVI.Size = new Size(743, 292);
            chartDiag_KVI.TabIndex = 1;
            chartDiag_KVI.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 441);
            Controls.Add(groupBoxResult_KVI);
            Controls.Add(groupBoxTask_KVI);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 3 | Каранкевич В.И.";
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            groupBoxResult_KVI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_KVI).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartDiag_KVI).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KVI;
        private TextBox textBoxTask_KVI;
        private Button buttonHelp_KVI;
        private Button buttonOpenFile_KVI;
        private Button buttonDone_KVI;
        private GroupBox groupBoxResult_KVI;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag_KVI;
        private DataGridView dataGridViewNums_KVI;
    }
}
