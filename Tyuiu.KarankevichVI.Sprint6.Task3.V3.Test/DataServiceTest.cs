using Tyuiu.KarankevichVI.Sprint6.Task3.V3.Lib;

namespace Tyuiu.KarankevichVI.Sprint6.Task3.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] mas2 = new int[5, 5] { { -18, 21, 10, -2, 12 },
                                          { -18, -10, 33, -20, 32 },
                                          { 14, -15, -14, 12, -18 },
                                          { -19, 5, -3, 28, -17 },
                                          { -14, -9, 23, -13, 11 } };

            int[,] res = ds.Calculate(mas2);
            int[,] wait = new int[5, 5] { { -18, -15, 10, -2, 12 },
                                           { -18, -10, 33, -20, 32 },
                                           { 14, -9, -14, 12, -18 },
                                           { -19, 5, -3, 28, -17 },
                                           { -14, 21, 23, -13, 11 } };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}