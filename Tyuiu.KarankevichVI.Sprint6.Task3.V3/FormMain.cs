using Tyuiu.KarankevichVI.Sprint6.Task3.V3.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task3.V3
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        int[,] mtrx = new int[5, 5] { { -18, 21, 10, -2, 12 },
                                      { -18, -10, 33, -20, 32 },
                                      { 14, -15, -14, 12, -18 },
                                      { -19, 5, -3, 28, -17 },
                                      { -14, -9, 23, -13, 11 } };

        private void Form1_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewResult_KVI.ColumnCount = columns;
            dataGridViewResult_KVI.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewResult_KVI.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_KVI.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_KVI_Click(object sender, EventArgs e)
        {
            int[,] resMtrx = ds.Calculate(mtrx);
            int rows = resMtrx.GetUpperBound(0) + 1;
            int columns = resMtrx.Length / rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_KVI.Rows[i].Cells[j].Value = Convert.ToString(resMtrx[i, j]);
                }
            }
        }
    }
}