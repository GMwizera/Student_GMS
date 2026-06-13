namespace StudentGMS;

// A letter-grade category. (This is the "enum" the assignment asks for.)
public enum GradeLevel
{
    A, // 80 - 100
    B, // 70 - 79
    C, // 60 - 69
    D, // 50 - 59
    F  //  0 - 49
}

// A small helper that turns a number grade into a letter category.
public static class GradeHelper
{
    public static GradeLevel GetLevel(int grade)
    {
        if (grade >= 80) return GradeLevel.A;
        if (grade >= 70) return GradeLevel.B;
        if (grade >= 60) return GradeLevel.C;
        if (grade >= 50) return GradeLevel.D;
        return GradeLevel.F;
    }
}
