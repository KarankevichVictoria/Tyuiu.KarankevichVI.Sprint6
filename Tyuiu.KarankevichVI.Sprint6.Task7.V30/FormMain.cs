using System.IO;
using Tyuiu.KarankevichVI.Sprint6.Task7.V30.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task7.V30
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            openFileDialogTask_KVI.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogMatrix_KVI.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }
            return arrayValues;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewInMatrix_KVI.ColumnCount = 50;
            dataGridViewOutMatrix_KVI.ColumnCount = 50;

            dataGridViewInMatrix_KVI.RowCount = 50;
            dataGridViewOutMatrix_KVI.RowCount = 50;

            for (int i = 0; i < 50; i++)
            {
                dataGridViewInMatrix_KVI.Columns[i].Width = 25;
                dataGridViewOutMatrix_KVI.Columns[i].Width = 25;
            }
        }

        private void buttonOpenFile_KVI_Click(object sender, EventArgs e)
        {
            openFileDialogTask_KVI.ShowDialog();
            openFilePath = openFileDialogTask_KVI.FileName;

            if (!string.IsNullOrEmpty(openFilePath))
            {
                int[,] arrayValues = new int[rows, columns];
                arrayValues = LoadFromFileData(openFilePath);

                dataGridViewInMatrix_KVI.ColumnCount = columns;
                dataGridViewInMatrix_KVI.RowCount = rows;
                dataGridViewOutMatrix_KVI.ColumnCount = columns;
                dataGridViewOutMatrix_KVI.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewInMatrix_KVI.Columns[i].Width = 25;
                    dataGridViewOutMatrix_KVI.Columns[i].Width = 25;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewInMatrix_KVI.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone_KVI.Enabled = true;
            }
        }

        private void buttonDone_KVI_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = new int[rows, columns];
            arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOutMatrix_KVI.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_KVI.Enabled = true;
        }

        private void buttonSaveFile_KVI_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_KVI.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_KVI.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogMatrix_KVI.ShowDialog();

            string path = saveFileDialogMatrix_KVI.FileName;

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

            if (fileExists)
            {
                File.Delete(path);
            }

            int rows = dataGridViewOutMatrix_KVI.RowCount;
            int columns = dataGridViewOutMatrix_KVI.ColumnCount;

            string str = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + dataGridViewOutMatrix_KVI.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewOutMatrix_KVI.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }
        }

        private void buttonHelp_KVI_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }
}