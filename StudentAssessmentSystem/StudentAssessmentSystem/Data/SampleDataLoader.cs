using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace StudentAssessmentSystem
{
    /// <summary>
    /// Reads the CSV files in the SampleData folder so no data is hard-coded in the forms.
    /// Later, replace these methods with real database calls and the UI will not change.
    /// </summary>
    public static class SampleDataLoader
    {
        private static List<string[]> Rows(string file, int minColumns)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SampleData", file);
            if (!File.Exists(path)) return new List<string[]>();

            return File.ReadLines(path)
                       .Skip(1)
                       .Where(l => !string.IsNullOrWhiteSpace(l))
                       .Select(l => l.Split(',').Select(x => x.Trim()).ToArray())
                       .Where(r => r.Length >= minColumns)
                       .ToList();
        }

        private static int Num(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }

        public static List<Student> Students()
        {
            return Rows("students.csv", 5).Select(r => new Student
            {
                Id = r[0], Name = r[1], Section = r[2], Score = Num(r[3]), Total = Num(r[4])
            }).ToList();
        }

        public static List<TestInfo> Tests()
        {
            return Rows("tests.csv", 6).Select(r => new TestInfo
            {
                Title = r[0], Subject = r[1], Type = r[2], Date = r[3], Duration = Num(r[4]), Items = Num(r[5])
            }).ToList();
        }

        public static List<QuestionInfo> Questions()
        {
            return Rows("questions.csv", 6).Select(r => new QuestionInfo
            {
                Id = r[0], Topic = r[1], Difficulty = r[2], Cognitive = r[3], Text = r[4], Points = Num(r[5])
            }).ToList();
        }

        public static List<ItemStat> ItemStats()
        {
            return Rows("items.csv", 4).Select(r => new ItemStat
            {
                Item = Num(r[0]), Question = r[1], Correct = Num(r[2]), Total = Num(r[3])
            }).ToList();
        }

        public static List<ExamQuestion> ExamQuestions()
        {
            return Rows("exam.csv", 6).Select(r => new ExamQuestion
            {
                Text = r[0], A = r[1], B = r[2], C = r[3], D = r[4], Answer = r[5].ToUpper()
            }).ToList();
        }
    }
}
