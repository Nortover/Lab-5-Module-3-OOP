using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_Module_3_OOP
{
    public class StudentService
    {
        private List<Student> students;

        public StudentService(List<Student> students)
        {
            this.students = students;
        }

        public int CountSportStudentsOnCourse2()
        {
            return students.Count(s => s.Course == 2 && s.Hobby.ToLower() == "спорт");
        }

        public List<Student> EnrollTop10PercentToTeam()
        {
            var sportStudents = students
                .Where(s => s.Course == 2 && s.Hobby.ToLower() == "спорт")
                .OrderByDescending(s => s.SportScore)
                .ToList();

            if (sportStudents.Count == 0)
                return new List<Student>();

            int topCount = Math.Max(1, (int)Math.Ceiling(sportStudents.Count * 0.1));
            var topStudents = sportStudents.Take(topCount).ToList();

            foreach (var s in topStudents)
                s.IsInUniversityTeam = true;

            return topStudents;
        }
    }
}
