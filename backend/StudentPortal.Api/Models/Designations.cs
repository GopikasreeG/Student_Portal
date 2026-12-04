namespace StudentPortal.Api.Models;

public static class Designations
{
    public const string Teacher = "Teacher";
    public const string Student = "Student";

    /// <summary>Case-insensitive validation; returns the canonical value.</summary>
    public static bool TryNormalize(string? value, out string normalized)
    {
        normalized = string.Empty;
        if (string.Equals(value?.Trim(), Teacher, StringComparison.OrdinalIgnoreCase)) { normalized = Teacher; return true; }
        if (string.Equals(value?.Trim(), Student, StringComparison.OrdinalIgnoreCase)) { normalized = Student; return true; }
        return false;
    }
}
