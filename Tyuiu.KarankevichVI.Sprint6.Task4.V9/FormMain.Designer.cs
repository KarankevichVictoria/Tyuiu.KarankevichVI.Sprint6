namespace Tyuiu.KarankevichVI.Sprint6.Task4.V9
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
            panelTop_KVI = new Panel();
            panelLeft_KVI = new Panel();
            splitter_KVI = new Splitter();
            panelFill_KVI = new Panel();
            groupBoxTask_KVI = new GroupBox();
            textBoxTask_KVI = new TextBox();
            groupBoxInputData_KVI = new GroupBox();
            label1 = new Label();
            textBoxStartStep_KVI = new TextBox();
            label2 = new Label();
            textBoxStopStep_KVI = new TextBox();
            buttonDone_KVI = new Button();
            buttonSave_KVI = new Button();
            buttonHelp_KVI = new Button();
            groupBoxOutput_KVI = new GroupBox();
            textBoxResult_KVI = new TextBox();
            chartFunction_KVI = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelTop_KVI.SuspendLayout();
            panelLeft_KVI.SuspendLayout();
            panelFill_KVI.SuspendLayout();
            groupBoxTask_KVI.SuspendLayout();
            groupBoxInputData_KVI.SuspendLayout();
            groupBoxOutput_KVI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KVI).BeginInit();
            SuspendLayout();
            // 
            // panelTop_KVI
            // 
            panelTop_KVI.BackColor = Color.MediumTurquoise;
            panelTop_KVI.Controls.Add(groupBoxInputData_KVI);
            panelTop_KVI.Controls.Add(groupBoxTask_KVI);
            panelTop_KVI.Dock = DockStyle.Top;
            panelTop_KVI.Location = new Point(0, 0);
            panelTop_KVI.Name = "panelTop_KVI";
            panelTop_KVI.Size = new Size(984, 135);
            panelTop_KVI.TabIndex = 0;
            // 
            // panelLeft_KVI
            // 
            panelLeft_KVI.BackColor = Color.MediumSlateBlue;
            panelLeft_KVI.Controls.Add(groupBoxOutput_KVI);
            panelLeft_KVI.Dock = DockStyle.Left;
            panelLeft_KVI.Location = new Point(0, 135);
            panelLeft_KVI.Name = "panelLeft_KVI";
            panelLeft_KVI.Padding = new Padding(5);
            panelLeft_KVI.Size = new Size(240, 376);
            panelLeft_KVI.TabIndex = 1;
            // 
            // splitter_KVI
            // 
            splitter_KVI.Location = new Point(240, 135);
            splitter_KVI.Name = "splitter_KVI";
            splitter_KVI.Size = new Size(3, 376);
            splitter_KVI.TabIndex = 2;
            splitter_KVI.TabStop = false;
            // 
            // panelFill_KVI
            // 
            panelFill_KVI.BackColor = Color.SandyBrown;
            panelFill_KVI.Controls.Add(chartFunction_KVI);
            panelFill_KVI.Dock = DockStyle.Fill;
            panelFill_KVI.Location = new Point(243, 135);
            panelFill_KVI.Name = "panelFill_KVI";
            panelFill_KVI.Padding = new Padding(5);
            panelFill_KVI.Size = new Size(741, 376);
            panelFill_KVI.TabIndex = 3;
            // 
            // groupBoxTask_KVI
            // 
            groupBoxTask_KVI.BackColor = Color.Transparent;
            groupBoxTask_KVI.Controls.Add(textBoxTask_KVI);
            groupBoxTask_KVI.Location = new Point(12, 12);
            groupBoxTask_KVI.Name = "groupBoxTask_KVI";
            groupBoxTask_KVI.Size = new Size(567, 100);
            groupBoxTask_KVI.TabIndex = 0;
            groupBoxTask_KVI.TabStop = false;
            groupBoxTask_KVI.Text = "Условие";
            // 
            // textBoxTask_KVI
            // 
            textBoxTask_KVI.Location = new Point(6, 19);
            textBoxTask_KVI.Multiline = true;
            textBoxTask_KVI.Name = "textBoxTask_KVI";
            textBoxTask_KVI.ReadOnly = true;
            textBoxTask_KVI.Size = new Size(555, 72);
            textBoxTask_KVI.TabIndex = 0;
            textBoxTask_KVI.Text = resources.GetString("textBoxTask_KVI.Text");
            // 
            // groupBoxInputData_KVI
            // 
            groupBoxInputData_KVI.Controls.Add(buttonHelp_KVI);
            groupBoxInputData_KVI.Controls.Add(buttonSave_KVI);
            groupBoxInputData_KVI.Controls.Add(buttonDone_KVI);
            groupBoxInputData_KVI.Controls.Add(textBoxStopStep_KVI);
            groupBoxInputData_KVI.Controls.Add(label2);
            groupBoxInputData_KVI.Controls.Add(textBoxStartStep_KVI);
            groupBoxInputData_KVI.Controls.Add(label1);
            groupBoxInputData_KVI.Location = new Point(585, 12);
            groupBoxInputData_KVI.Name = "groupBoxInputData_KVI";
            groupBoxInputData_KVI.Size = new Size(387, 100);
            groupBoxInputData_KVI.TabIndex = 0;
            groupBoxInputData_KVI.TabStop = false;
            groupBoxInputData_KVI.Text = "Ввод данных";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 19);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 0;
            label1.Text = "Старт шага";
            // 
            // textBoxStartStep_KVI
            // 
            textBoxStartStep_KVI.Location = new Point(13, 41);
            textBoxStartStep_KVI.Name = "textBoxStartStep_KVI";
            textBoxStartStep_KVI.Size = new Size(28, 23);
            textBoxStartStep_KVI.TabIndex = 1;
            textBoxStartStep_KVI.Text = "-5";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 19);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 2;
            label2.Text = "Конец шага";
            // 
            // textBoxStopStep_KVI
            // 
            textBoxStopStep_KVI.Location = new Point(87, 41);
            textBoxStopStep_KVI.Name = "textBoxStopStep_KVI";
            textBoxStopStep_KVI.Size = new Size(26, 23);
            textBoxStopStep_KVI.TabIndex = 3;
            textBoxStopStep_KVI.Text = "5";
            // 
            // buttonDone_KVI
            // 
            buttonDone_KVI.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDone_KVI.BackColor = Color.LimeGreen;
            buttonDone_KVI.Cursor = Cursors.Hand;
            buttonDone_KVI.Location = new Point(148, 37);
            buttonDone_KVI.Name = "buttonDone_KVI";
            buttonDone_KVI.Size = new Size(85, 48);
            buttonDone_KVI.TabIndex = 4;
            buttonDone_KVI.Text = "Выполнить";
            buttonDone_KVI.UseVisualStyleBackColor = false;
            buttonDone_KVI.Click += this.buttonDone_KVI_Click;
            // 
            // buttonSave_KVI
            // 
            buttonSave_KVI.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave_KVI.BackColor = Color.DodgerBlue;
            buttonSave_KVI.Cursor = Cursors.Hand;
            buttonSave_KVI.Location = new Point(239, 37);
            buttonSave_KVI.Name = "buttonSave_KVI";
            buttonSave_KVI.Size = new Size(76, 48);
            buttonSave_KVI.TabIndex = 5;
            buttonSave_KVI.Text = "Сохранить";
            buttonSave_KVI.UseVisualStyleBackColor = false;
            buttonSave_KVI.Click += this.buttonSave_KVI_Click;
            // 
            // buttonHelp_KVI
            // 
            buttonHelp_KVI.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_KVI.BackColor = Color.LightBlue;
            buttonHelp_KVI.Cursor = Cursors.Hand;
            buttonHelp_KVI.Location = new Point(321, 37);
            buttonHelp_KVI.Name = "buttonHelp_KVI";
            buttonHelp_KVI.Size = new Size(63, 48);
            buttonHelp_KVI.TabIndex = 6;
            buttonHelp_KVI.Text = "Справка";
            buttonHelp_KVI.UseVisualStyleBackColor = false;
            buttonHelp_KVI.Click += this.buttonHelp_KVI_Click;
            // 
            // groupBoxOutput_KVI
            // 
            groupBoxOutput_KVI.Controls.Add(textBoxResult_KVI);
            groupBoxOutput_KVI.Dock = DockStyle.Fill;
            groupBoxOutput_KVI.Location = new Point(5, 5);
            groupBoxOutput_KVI.Name = "groupBoxOutput_KVI";
            groupBoxOutput_KVI.Size = new Size(230, 366);
            groupBoxOutput_KVI.TabIndex = 0;
            groupBoxOutput_KVI.TabStop = false;
            groupBoxOutput_KVI.Text = "Вывод";
            // 
            // textBoxResult_KVI
            // 
            textBoxResult_KVI.Dock = DockStyle.Fill;
            textBoxResult_KVI.Location = new Point(3, 19);
            textBoxResult_KVI.Multiline = true;
            textBoxResult_KVI.Name = "textBoxResult_KVI";
            textBoxResult_KVI.ReadOnly = true;
            textBoxResult_KVI.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KVI.Size = new Size(224, 344);
            textBoxResult_KVI.TabIndex = 0;
            // 
            // chartFunction_KVI
            // 
            chartArea3.Name = "ChartArea1";
            chartFunction_KVI.ChartAreas.Add(chartArea3);
            chartFunction_KVI.Dock = DockStyle.Fill;
            legend3.Name = "Legend1";
            chartFunction_KVI.Legends.Add(legend3);
            chartFunction_KVI.Location = new Point(5, 5);
            chartFunction_KVI.Name = "chartFunction_KVI";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series3.IsVisibleInLegend = false;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartFunction_KVI.Series.Add(series3);
            chartFunction_KVI.Size = new Size(731, 366);
            chartFunction_KVI.TabIndex = 0;
            chartFunction_KVI.Text = "chart1";
            title3.Name = "Title1";
            title3.Text = "График функции F(x)";
            chartFunction_KVI.Titles.Add(title3);
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 511);
            Controls.Add(panelFill_KVI);
            Controls.Add(splitter_KVI);
            Controls.Add(panelLeft_KVI);
            Controls.Add(panelTop_KVI);
            MinimumSize = new Size(1000, 550);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 9 | Каранкевич В.И.";
            panelTop_KVI.ResumeLayout(false);
            panelLeft_KVI.ResumeLayout(false);
            panelFill_KVI.ResumeLayout(false);
            groupBoxTask_KVI.ResumeLayout(false);
            groupBoxTask_KVI.PerformLayout();
            groupBoxInputData_KVI.ResumeLayout(false);
            groupBoxInputData_KVI.PerformLayout();
            groupBoxOutput_KVI.ResumeLayout(false);
            groupBoxOutput_KVI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KVI).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop_KVI;
        private Panel panelLeft_KVI;
        private Splitter splitter_KVI;
        private Panel panelFill_KVI;
        private GroupBox groupBoxTask_KVI;
        private TextBox textBoxTask_KVI;
        private GroupBox groupBoxInputData_KVI;
        private Label label1;
        private TextBox textBoxStopStep_KVI;
        private Label label2;
        private TextBox textBoxStartStep_KVI;
        private Button buttonHelp_KVI;
        private Button buttonSave_KVI;
        private Button buttonDone_KVI;
        private GroupBox groupBoxOutput_KVI;
        private TextBox textBoxResult_KVI;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KVI;
    }
}
