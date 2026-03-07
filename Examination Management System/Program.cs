using System;
using System.Collections.Generic;
using Examination_Management_System.SubjectModel;
using Examination_Management_System.StudentModel;
using Examination_Management_System.ExamModel;
using Examination_Management_System.QuestionModel;
using Examination_Management_System.AnswerModel;

namespace Examination_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Create subject
            var subject = new Subject("Mathematics");

            // Create and enroll students
            var s1 = new Student("Alice", 1);
            var s2 = new Student("Bob", 2);
            subject.Enroll(s1);
            subject.Enroll(s2);

            // Create questions
            var q1 = new TrueFalseQuestion("Q1", "Is 2+2=4?", 1, new Answer(1, "True"));
            var q2 = new ChooseOneQuestion("Q2", "Capital of France?", 2, new string[] { "Berlin", "Paris", "Rome" }, new Answer(2, "Paris"));

            var correctForQ3 = new AnswerList();
            correctForQ3.Add(new Answer(1, "Red"));
            correctForQ3.Add(new Answer(3, "Blue"));
            var q3 = new ChooseAllQuestion("Q3", "Select colors (Red & Blue)", 3, new string[] { "Red", "Green", "Blue" }, correctForQ3);

            // Create PracticeExam
            var practice = new PracticeExam
            {
                Time = 30,
                NumberOfQuestions = 3,
                Subject = subject,
                Questions = new List<Question> { q1, q2, q3 },
                QuestionAnswerDictionary = new Dictionary<Question, AnswerList>()
            };

            // Simulate student answers for practice
            var pa1 = new AnswerList(); pa1.Add(new Answer(1, "True")); practice.QuestionAnswerDictionary[q1] = pa1;
            var pa2 = new AnswerList(); pa2.Add(new Answer(2, "Paris")); practice.QuestionAnswerDictionary[q2] = pa2;
            var pa3 = new AnswerList(); pa3.Add(new Answer(1, "Red")); pa3.Add(new Answer(3, "Blue")); practice.QuestionAnswerDictionary[q3] = pa3;

            // Create FinalExam
            var final = new FinalExam
            {
                Time = 60,
                NumberOfQuestions = 3,
                Subject = subject,
                Questions = new List<Question> { q1, q2, q3 },
                QuestionAnswerDictionary = new Dictionary<Question, AnswerList>()
            };

            // Simulate student answers for final
            final.QuestionAnswerDictionary[q1] = pa1;
            final.QuestionAnswerDictionary[q2] = pa2;
            final.QuestionAnswerDictionary[q3] = pa3;

            // Ask user which exam to run
            Console.WriteLine("Select Exam Type:\n1 - Practice\n2 - Final");
            var choice = Console.ReadLine();

            Exam selectedExam = null;
            if (choice == "1")
            {
                selectedExam = practice;
                QuestionList questions = new QuestionList("QsP.txt");
                questions.Add(q1);
                questions.Add(q2);
                questions.Add(q3);
            }
            else if (choice == "2")
            {
                selectedExam = final;
                QuestionList questions = new QuestionList("QsF.txt");
                questions.Add(q1);
                questions.Add(q2);
                questions.Add(q3);
            }
            else
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            // Subscribe students to exam notifications
            subject.NotifyStudents(selectedExam);

            // Start exam (will raise event)
            selectedExam.Start();

            // Show exam
            selectedExam.ShowExam();

            // Finish exam
            selectedExam.Finish();
        }
    }
}
