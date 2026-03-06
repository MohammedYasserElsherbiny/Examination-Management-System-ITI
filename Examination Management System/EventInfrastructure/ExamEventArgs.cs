using Examination_Management_System.ExamModel;
using Examination_Management_System.SubjectModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.EventInfrastructure
{
    internal class ExamEventArgs : EventArgs
    {
        public Subject EventSubject { get; }
        public Exam EventExam { get; }
        public ExamEventArgs(Subject subject, Exam exam)
        {
            EventSubject = subject;
            EventExam = exam;
        }
    }
}
