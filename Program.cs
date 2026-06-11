using System.Diagnostics;
var sw = Stopwatch.StartNew();

// Blocking
for (int i = 0; i < 5; i++)
{
    Thread.Sleep(300);
}
Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

// Async sequential
sw.Restart();
for (int i = 0; i < 5; i++)
{
    await Task.Delay(300);
}
Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");

// Async parallel
sw.Restart();
var tasks = Enumerable.Range(0, 5).Select(_ => Task.Delay(300));
await Task.WhenAll(tasks);
Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");
string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201"];

var service = new EnrollmentService();

var studentTasks = studentIds.Select(id => service.FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => service.FetchCourseAsync(code));

Student[] students = await Task.WhenAll(studentTasks);
Course[] courses = await Task.WhenAll(courseTasks);

Console.WriteLine($"\nLoaded {students.Length} students and {courses.Length} courses");
var enrollCourse = courses[0];

var enrollments = new List<EnrollmentRecord>();
var failures = new List<string>();

foreach (var student in students)
{
    try
    {
        var record = service.ProcessRegistration(student, enrollCourse);
        enrollCourse.EnrolledCount++;
        enrollments.Add(record);

        Console.WriteLine($"Enrolled: {student.Name}");
    }
    catch (Exception ex)
    {
        failures.Add($"{student.Name}: {ex.Message}");
        Console.WriteLine($"Rejected: {student.Name}");
    }
}
decimal avg = students.Average(s => s.GPA);

Console.WriteLine("\n===== REPORT =====");
Console.WriteLine($"Loaded: {students.Length}");
Console.WriteLine($"Success: {enrollments.Count}");
Console.WriteLine($"Failed: {failures.Count}");
Console.WriteLine($"Avg GPA: {avg:F2}");

foreach (var f in failures)
{
    Console.WriteLine(f);
}

string? region = null;

string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine(enrollment);

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };

try
{
    try
{
    course.Capacity = -5;
}
catch (Exception ex)
{
    Console.WriteLine($"Caught error: {ex.Message}");
}
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

var s = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
Console.WriteLine($"{s.Name} GPA: {s.GPA}");

void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    foreach (var item in assessments)
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
}

IGradable[] data =
{
    new Quiz { Title="C#", CorrectAnswers=18, TotalQuestions=20 },
    new LabAssignment { Title="API", FunctionalityScore=90, CodeQualityScore=85 }
};

PrintGradeReport(data);


var validStudent = new Student
{
    Id = "S1",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};

var validCourse = new Course
{
    Code = "CS-401",
    Title = "Advanced C#",
    Capacity = 30
};

var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"Guard caught: {ex.ParamName}");
}
var fullCourse = new Course
{
    Code = "CS-402",
    Title = "Full Course",
    Capacity = 1,
    EnrolledCount = 1
};

try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Business rule: {ex.Message}");
}