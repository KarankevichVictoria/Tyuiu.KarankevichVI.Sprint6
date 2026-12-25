using System.IO;
using Tyuiu.KarankevichVI.Sprint6.Task5.V3.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task5.V3
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        string path = @"C:\DataSprint6\InPutDataFileTask5V3.txt";

        private void buttonDone_KVI_Click(object sender, EventArgs e)
        {
            dataGridViewNums_KVI.ColumnCount = 2;
            dataGridViewNums_KVI.Columns[0].Width = 20;
            dataGridViewNums_KVI.Columns[1].Width = 50;

            this.chartDiag_KVI.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartDiag_KVI.ChartAreas[0].AxisY.Title = "Ось Y";

            chartDiag_KVI.Series[0].Points.Clear();
            dataGridViewNums_KVI.Rows.Clear();

            double[] numsMass = new double[ds.len];
            numsMass = ds.LoadFromDataFile(path);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewNums_KVI.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chartDiag_KVI.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }

        private void buttonOpenFile_KVI_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_KVI_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студентка группы ИСПб-26-1 Каранкевич Виктория Игоревна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}