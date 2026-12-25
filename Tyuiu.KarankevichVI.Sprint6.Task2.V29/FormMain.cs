using Tyuiu.KarankevichVI.Sprint6.Task2.V29.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task2.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_KVI_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KVI.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KVI.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_KVI.Titles.Clear();
                this.chartFunction_KVI.Titles.Add("График функции F(x)");

                this.chartFunction_KVI.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_KVI.ChartAreas[0].AxisY.Title = "Ось Y";

                this.dataGridViewFunction_KVI.Rows.Clear();
                this.chartFunction_KVI.Series[0].Points.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewFunction_KVI.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    this.chartFunction_KVI.Series[0].Points.AddXY(startStep, valueArray[i]);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_KVI_MouseEnter(object sender, EventArgs e)
        {
            buttonDone_KVI.BackColor = Color.Red;
        }

        private void buttonDone_KVI_MouseLeave(object sender, EventArgs e)
        {
            buttonDone_KVI.BackColor = Color.LimeGreen;
        }

        private void buttonDone_KVI_MouseDown(object sender, MouseEventArgs e)
        {
            buttonDone_KVI.BackColor = Color.Blue;
        }

        private void buttonHelp_KVI_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студентка группы ИСПб-26-1 Каранкевич Виктория Игоревна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}