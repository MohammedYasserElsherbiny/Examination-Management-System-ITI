using Examination_Management_System.StudentModel;
using System;
using System.Collections.Generic;
using System.Text;
using Examination_Management_System.ExamModel;

namespace Examination_Management_System.SubjectModel
{
    internal class Subject
    {
        public string Name { get; set; }
        public List<Student> EnrolledStudents;
        public void Enroll(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            EnrolledStudents.Add(student);
        }

        public void NotifyStudents(Exam exam)
        {
            if (exam == null) throw new ArgumentNullException(nameof(exam));
            foreach (var student in EnrolledStudents)
            {
                if (student == null) continue;
                exam.ExamStarted += student.OnExamStarted;
            }
        }

        public Subject(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Subject name cannot be empty.");
            Name = name;
            EnrolledStudents = new List<Student>();
        }
    }
}
