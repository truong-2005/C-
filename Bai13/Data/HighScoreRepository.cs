using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Example13.Data
{
    public class HighScoreRepository
    {
        private readonly string filePath = "highscores.txt";  // Ví dụ file lưu trữ điểm cao

        public void Save(int score)
        {
            File.AppendAllText(filePath, score.ToString() + Environment.NewLine);
        }

        public List<int> LoadScores()
        {
            if (File.Exists(filePath))
            {
                return File.ReadAllLines(filePath).Select(int.Parse).ToList();
            }
            return new List<int>();
        }
    }
}
