using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentAssessmentSystem
{
    public class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Section { get; set; }
        public int Score { get; set; }
        public int Total { get; set; }

        public double Percent { get { return Total == 0 ? 0 : Math.Round(Score * 100.0 / Total, 1); } }

        public string Grade
        {
            get
            {
                double p = Percent;
                if (p >= 90) return "A";
                if (p >= 80) return "B";
                if (p >= 75) return "C";
                if (p >= 60) return "D";
                return "F";
            }
        }

        public string Remarks { get { return Percent >= 75 ? "Passed" : "Needs support"; } }
    }

    public class TestInfo
    {
        public string Title { get; set; }
        public string Subject { get; set; }
        public string Type { get; set; }
        public string Date { get; set; }
        public int Duration { get; set; }
        public int Items { get; set; }
        public int PassingScore { get; set; } = 75;
    }

    public class QuestionInfo
    {
        public string Id { get; set; }
        public string Topic { get; set; }
        public string Difficulty { get; set; }
        public string Cognitive { get; set; }
        public string Text { get; set; }
        public int Points { get; set; }
    }

    public class ItemStat
    {
        public int Item { get; set; }
        public string Question { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }

        // P = number of correct responses / total number of responses
        public double PValue { get { return Total == 0 ? 0 : Math.Round((double)Correct / Total, 2); } }

        public string Interpretation
        {
            get
            {
                if (PValue > 0.75) return "Easy";
                if (PValue < 0.25) return "Difficult";
                return "Average";
            }
        }

        public string Advice
        {
            get
            {
                switch (Interpretation)
                {
                    case "Easy": return "Most students got this right. Maybe make it a little harder.";
                    case "Difficult": return "Most students missed this. Check if the question is clear.";
                    default: return "Good question. Keep it!";
                }
            }
        }
    }

    public class ExamQuestion
    {
        public string Text { get; set; }
        public string A { get; set; }
        public string B { get; set; }
        public string C { get; set; }
        public string D { get; set; }
        public string Answer { get; set; }
    }

    public static class Stats
    {
        public static double Mean(List<double> v) { return v.Count == 0 ? 0 : v.Average(); }

        public static double Median(List<double> v)
        {
            if (v.Count == 0) return 0;
            var s = v.OrderBy(x => x).ToList();
            int m = s.Count / 2;
            return s.Count % 2 == 1 ? s[m] : (s[m - 1] + s[m]) / 2.0;
        }

        public static double Mode(List<double> v)
        {
            if (v.Count == 0) return 0;
            return v.GroupBy(x => x).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First().Key;
        }

        public static double StdDev(List<double> v)
        {
            if (v.Count < 2) return 0;
            double m = v.Average();
            return Math.Sqrt(v.Sum(x => (x - m) * (x - m)) / (v.Count - 1));
        }
    }
}
