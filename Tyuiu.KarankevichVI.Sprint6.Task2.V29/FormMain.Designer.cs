namespace Tyuiu.KarankevichVI.Sprint6.Task2.V29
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxTask_KVI = new GroupBox();
            textBoxTask_KVI = new TextBox();
            groupBoxInputData_KVI = new GroupBox();
            label1 = new Label();
            label2 = new Label();
            textBoxStartStep_KVI = new TextBox();
            textBoxStopStep_KVI = new TextBox();
            buttonHelp_KVI = new Button();
            buttonDone_KVI = new Button();
            groupBoxResult_KVI = new GroupBox();
            label3 = new Label();
            dataGridViewFunction_KVI = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            chartFunction_KVI = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxTask_KVI.SuspendLayout();
            groupBoxInputData_KVI.SuspendLayout();
            groupBoxResult_KVI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KVI).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KVI).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(16, 12);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(489, 294);
            groupBoxTask_KVI.TabIndex = 0;
            groupBoxTask_KVI.TabStop = false;
            groupBoxTask_KVI.Text = "Условие";
            // 
            // textBoxTask_KVI
            // 
            textBoxTask_KVI.Location = new Point(9, 21);
            textBoxTask_KVI.Multiline = true;
            textBoxTask_KVI.Name = "textBoxTask_KVI";
            textBoxTask_KVI.ReadOnly = true;
            textBoxTask_KVI.Size = new Size(462, 93);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = resources.GetString("textBoxTask_KVI.Text");
            // 
            // groupBoxInputData_KVI
            // 
            groupBoxInputData_KVI.Controls.Add(textBoxStopStep_KVI);
            groupBoxInputData_KVI.Controls.Add(textBoxStartStep_KVI);
            groupBoxInputData_KVI.Controls.Add(label2);
            groupBoxInputData_KVI.Controls.Add(label1);
            groupBoxInputData_KVI.Location = new Point(16, 312);
            groupBoxInputData_KVI.Name = "groupBoxInputData_KVI";
            groupBoxInputData_KVI.Size = new Size(280, 85);
            groupBoxInputData_KVI.TabIndex = 1;
            groupBoxInputData_KVI.TabStop = false;
            groupBoxInputData_KVI.Text = "Ввод данных";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 18);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 0;
            label1.Text = "Старт шага";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(158, 18);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 1;
            label2.Text = "Конец шага";
            // 
            // textBoxStartStep_KVI
            // 
            textBoxStartStep_KVI.Location = new Point(6, 39);
            textBoxStartStep_KVI.Name = "textBoxStartStep_KVI";
            textBoxStartStep_KVI.Size = new Size(100, 23);
            textBoxStartStep_KVI.TabIndex = 2;
            textBoxStartStep_KVI.Text = "-5";
            // 
            // textBoxStopStep_KVI
            // 
            textBoxStopStep_KVI.Location = new Point(158, 39);
            textBoxStopStep_KVI.Name = "textBoxStopStep_KVI";
            textBoxStopStep_KVI.Size = new Size(100, 23);
            textBoxStopStep_KVI.TabIndex = 3;
            textBoxStopStep_KVI.Text = "5";
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.BackColor = Color.DodgerBlue;
            buttonHelp_KVI.Location = new Point(302, 312);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(100, 85);
            buttonHelp_KVI.TabIndex = 2;
            buttonHelp_KVI.Text = "Справка";
            buttonHelp_KVI.UseVisualStyleBackColor = false;
            buttonHelp_KVI.Click += this.buttonHelp_KVI_Click;
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.BackColor = Color.LimeGreen;
            buttonDone_KVI.Location = new Point(411, 312);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(94, 85);
            buttonDone_KVI.TabIndex = 3;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = false;
            buttonDone_KVI.Click += this.buttonDone_KVI_Click;
            // 
            // groupBoxResult_KVI
            // 
            groupBoxResult_KVI.Controls.Add(chartFunction_KVI);
            groupBoxResult_KVI.Controls.Add(dataGridViewFunction_KVI);
            groupBoxResult_KVI.Controls.Add(label3);
            groupBoxResult_KVI.Location = new Point(511, 21);
            groupBoxResult_KVI.Name = "groupBoxResult_KVI";
            groupBoxResult_KVI.Size = new Size(441, 368);
            groupBoxResult_KVI.TabIndex = 4;
            groupBoxResult_KVI.TabStop = false;
            groupBoxResult_KVI.Text = "Вывод данных";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 19);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 0;
            label3.Text = "Результат";
            // 
            // dataGridViewFunction_KVI
            // 
            dataGridViewFunction_KVI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_KVI.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewFunction_KVI.Location = new Point(7, 41);
            dataGridViewFunction_KVI.Name = "dataGridViewFunction_KVI";
            dataGridViewFunction_KVI.RowHeadersVisible = false;
            dataGridViewFunction_KVI.Size = new Size(103, 321);
            dataGridViewFunction_KVI.TabIndex = 1;
            // 
            // Column1
            // 
            Column1.HeaderText = "X";
            Column1.Name = "Column1";
            Column1.Width = 50;
            // 
            // Column2
            // 
            Column2.HeaderText = "F(X)";
            Column2.Name = "Column2";
            Column2.Width = 50;
            // 
            // chartFunction_KVI
            // 
            chartArea2.Name = "ChartArea1";
            chartFunction_KVI.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartFunction_KVI.Legends.Add(legend2);
            chartFunction_KVI.Location = new Point(116, 41);
            chartFunction_KVI.Name = "chartFunction_KVI";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.IsVisibleInLegend = false;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartFunction_KVI.Series.Add(series2);
            chartFunction_KVI.Size = new Size(317, 321);
            chartFunction_KVI.TabIndex = 2;
            chartFunction_KVI.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 401);
            Controls.Add(groupBoxResult_KVI);
            Controls.Add(buttonDone_KVI);
            Controls.Add(buttonHelp_KVI);
            Controls.Add(groupBoxInputData_KVI);
            Controls.Add(groupBoxTask_KVI);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 29 | Каранкевич В. И.";
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            groupBoxInputData_KVI.ResumeLayout(false);
            groupBoxInputData_KVI.PerformLayout();
            groupBoxResult_KVI.ResumeLayout(false);
            groupBoxResult_KVI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KVI).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KVI).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KVI;
        private TextBox textBoxTask_KVI;
        private GroupBox groupBoxInputData_KVI;
        private Label label2;
        private Label label1;
        private TextBox textBoxStopStep_KVI;
        private TextBox textBoxStartStep_KVI;
        private Button buttonHelp_KVI;
        private Button buttonDone_KVI;
        private GroupBox groupBoxResult_KVI;
        private Label label3;
        private DataGridView dataGridViewFunction_KVI;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KVI;
    }
}
