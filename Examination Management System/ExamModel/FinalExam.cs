using Examination_Management_System.AnswerModel;
using Examination_Management_System.QuestionModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.ExamModel
{
    internal class FinalExam : Exam
    {
        public override void ShowExam()
        {
            Console.WriteLine($"\n=== Final Exam | Subject: {Subject.Name} | Time: {Time} min ===");
            foreach (var question in Questions)
            {
                question.Display();
                Console.WriteLine();
            }
        }

        public override void Finish()
        {
            base.Finish();
            foreach (var question in Questions)
            {
                if (question == null) continue;

                if (QuestionAnswerDictionary.TryGetValue(question, out AnswerList studentAnswer))
                {
                    Console.WriteLine($"Question: {question}");
                    Console.WriteLine($"Student Answer: {studentAnswer}");
                }
            }

            CorrectExam();
        }
    }
}
