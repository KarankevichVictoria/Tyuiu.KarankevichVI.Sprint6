using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KarankevichVI.Sprint6.Task6.V28.Lib
{
    public class DataService : ISprint6Task6V28
    {
        public string CollectTextFromFile(string path)
        {
            string resStr = "";
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length >= 2)
                    {
                        resStr = resStr + " " + words[words.Length - 2];
                    }
                }
            }
            return resStr.Trim();
        }
    }
}