using Lab_5_Module_3_OOP;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public class StudentServiceTests
{
    [TestMethod]
    public void CountSportStudentsOnCourse2_ReturnsCorrectCount()
    {
        var students = new List<Student>
        {
            new Student { Course = 2, Hobby = "спорт" },
            new Student { Course = 2, Hobby = "музика" },
            new Student { Course = 2, Hobby = "СПОРТ" },
            new Student { Course = 1, Hobby = "спорт" }
        };
        var service = new StudentService(students);

        var result = service.CountSportStudentsOnCourse2();

        Assert.AreEqual(2, result);
    }

    [TestMethod]
    public void EnrollTop10PercentToTeam_SelectsTopBySportScore()
    {
        var students = new List<Student>
        {
            new Student { Course = 2, Hobby = "спорт", SportScore = 90 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 70 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 60 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 50 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 40 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 30 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 20 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 10 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 5 },
            new Student { Course = 2, Hobby = "спорт", SportScore = 1 }
        };

        var service = new StudentService(students);

        var top = service.EnrollTop10PercentToTeam();

        Assert.AreEqual(1, top.Count); 
        Assert.AreEqual(90, top.First().SportScore);
        Assert.IsTrue(top.First().IsInUniversityTeam);
    }
    public void EnrollTop10PercentToTeam_NoSportStudents()
    {
        var students = new List<Student>
    {
        new Student { Course = 2, Hobby = "музика" }
    };

        var service = new StudentService(students);
        var top = service.EnrollTop10PercentToTeam();

        Assert.AreEqual(0, top.Count); 
    }
}