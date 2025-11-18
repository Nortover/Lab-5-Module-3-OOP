using Lab_5_Module_3_OOP;

class Program
{
    static void Main()
    {
        var students = StudentRepository.LoadFromFile("students.txt");
        var service = new StudentService(students);

        int count = service.CountSportStudentsOnCourse2();
        Console.WriteLine($"Кількість студентів 2-го курсу, що займаються спортом: {count}");

        var top = service.EnrollTop10PercentToTeam();
        Console.WriteLine("\nДо команди університету зараховано:");
        foreach (var s in top)
            Console.WriteLine($"{s.LastName} {s.FirstName} ({s.SportScore} балів)");
    }
}