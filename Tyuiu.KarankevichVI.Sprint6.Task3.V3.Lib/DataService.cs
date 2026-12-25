using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KarankevichVI.Sprint6.Task3.V3.Lib
{
    public class DataService : ISprint6Task3V3
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            int[] colArray = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                colArray[i] = matrix[i, 1];
            }

            Array.Sort(colArray);

            for (int i = 0; i < rows; i++)
            {
                matrix[i, 1] = colArray[i];
            }

            return matrix;
        }
    }
}