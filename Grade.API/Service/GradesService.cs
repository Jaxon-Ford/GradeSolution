using Grade.Shared.Interfaces;

namespace Grade.API.Service;

public class GradesService : IGradeCalculator
{
    public string CalculateGrade(int percentage)
    {
        if (percentage >= 90) return "A";
        if (percentage >= 80) return "B";
        if (percentage >= 70) return "C";
        if (percentage >= 60) return "D";
        return "F";
    }
}