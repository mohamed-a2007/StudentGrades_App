using System;
using System.Diagnostics;
using System.Linq;

namespace StudenGradesApp
{
    public class Grade
    {
        public string Subject { get; set; }
        public int Score { get; set; }

        public Grade(string subject, int score)
        {
            Subject = subject;
            Score = score;
        }
    }
    public class Student
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public Grade[] Grades { get; set; }

        public Student(string id, string name, Grade[] grades)
        {
            ID = id; Name = name; Grades = grades;
        }
    }

    public static class StudentData
    {
        public static Student[] AllStudents = new Student[]
        {
            new Student("S001", "كمال اكرامي", new Grade[] {
                new Grade("OOP", 85),
                new Grade("Logic Design", 90),
                new Grade("Probability", 78),
                new Grade("Information Technology", 92),
                new Grade("Information System", 88)
            }),

            new Student("S002", "فارس تامر", new Grade[] {
                new Grade("OOP", 75),
                new Grade("Logic Design", 82),
                new Grade("Probability", 80),
                new Grade("Information Technology", 85),
                new Grade("Information System", 79)
            }),

            new Student("S003", "محمد احمد", new Grade[] {
                new Grade("OOP", 95),
                new Grade("Logic Design", 88),
                new Grade("Probability", 92),
                new Grade("Information Technology", 90),
                new Grade("Information System", 94)
            }),

            new Student("S004", "كريم محمد", new Grade[] {
                new Grade("OOP", 70),
                new Grade("Logic Design", 75),
                new Grade("Probability", 68),
                new Grade("Information Technology", 80),
                new Grade("Information System", 72)
            }),

            new Student("S005", "محمد عثمان", new Grade[] {
                new Grade("OOP", 88),
                new Grade("Logic Design", 85),
                new Grade("Probability", 84),
                new Grade("Information Technology", 82),
                new Grade("Information System", 80)
            }),
            new Student ("s006","مؤمن سعد",new Grade[]
            {
                new Grade("OOP", 89),
                new Grade("Logic Design", 95),
                new Grade("Probability", 64),
                new Grade("Information Technology", 72),
                new Grade("Information System", 90)

            }),
                 new Student("s007","كريم وليد",new Grade[]
            {
                new Grade("OOP", 59),
                new Grade("Logic Design", 85),
                new Grade("Probability", 84),
                new Grade("Information Technology", 62),
                new Grade("Information System", 87),

            })
        };


        public static Student Find(string id)
        {
            return AllStudents.FirstOrDefault(s => s.ID.Equals(id, StringComparison.OrdinalIgnoreCase));
        }
    }
}