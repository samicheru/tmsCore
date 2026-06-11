public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // Guard clauses
        if (student is null)
            throw new ArgumentNullException(nameof(student));

        if (course is null)
            throw new ArgumentNullException(nameof(course));

        if (course.Capacity <= 0)
            throw new InvalidOperationException("Course is full or invalid capacity.");

        if (course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException("Course is full.");

        // Switch expression
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _ => "Academic Warning"
        };

        Console.WriteLine($"{student.Name} is in {standing}.");

        return new EnrollmentRecord(
            student.Id,
            course.Code,
            DateTime.UtcNow
        );
    }

    // ✅ MUST BE INSIDE CLASS
    public async Task<Student> FetchStudentAsync(string id)
    {
        Console.WriteLine($"Fetching {id}...");
        await Task.Delay(300);

        return new Student
        {
            Id = id,
            Name = $"Student-{id}",
            Age = 20,
            GPA = id switch
            {
                "S1" => 3.8m,
                "S2" => 2.4m,
                "S3" => 3.5m,
                "S4" => 1.9m,
                "S5" => 3.2m,
                _ => 2.5m
            }
        };
    }

    // ✅ MUST BE INSIDE CLASS
    public async Task<Course> FetchCourseAsync(string code)
    {
        Console.WriteLine($"Fetching course {code}...");
        await Task.Delay(200);

        return new Course
        {
            Code = code,
            Title = $"Course-{code}",
            Capacity = code switch
            {
                "CRS-101" => 2,
                "CRS-201" => 30,
                _ => 10
            }
        };
    }
}