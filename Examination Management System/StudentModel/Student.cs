using System;
using System.Collections.Generic;
using System.Text;
using Examination_Management_System.EventInfrastructure;

namespace Examination_Management_System.StudentModel
{
    internal class Student
    {
        public string Name { get; set; }
        public int ID { get; set; }
        public Student(string name, int id)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Student name cannot be empty.");
            if (id <= 0) throw new ArgumentException("Student ID must be a positive integer.");
            Name = name;
            ID = id;
        }
        public void OnExamStarted(object sender, ExamEventArgs e)
        {
            Console.WriteLine($"Student {Name} (ID: {ID}) has started the exam.");
        }
    }
}
