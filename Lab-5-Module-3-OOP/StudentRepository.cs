using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_Module_3_OOP
{
    public static class StudentRepository
    {
        public static List<Student> LoadFromFile(string path)
        {
            var students = new List<Student>();
            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split(';');
                students.Add(new Student
                {
                    LastName = parts[0],
                    FirstName = parts[1],
                    Course = int.Parse(parts[2]),
                    StudentId = parts[3],
                    Hobby = parts[4],
                    IdCode = parts[5],
                    SportScore = double.Parse(parts[6])
                });
            }
            return students;
        }
    }
}
