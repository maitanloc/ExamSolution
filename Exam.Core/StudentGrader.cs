using System;

namespace Exam.Core
{
    public class StudentGrader
    {
        public string GetGrade(double score)
        {
            if (score < 0 || score > 10)
                throw new ArgumentOutOfRangeException("Score must be between 0 and 10");
            if (score >= 9.0) return "Excellent";
            if (score >= 7.0) return "Good";
            if (score >= 5.0) return "Average";
            return "Fail";
        }
    }
}