using Examination_Management_System.AnswerModel;
using Examination_Management_System.QuestionModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.ExamModel
{
    internal class PracticeExam : Exam
    {
        public override void ShowExam()
        {
            Console.WriteLine($"\n=== Practice Exam | Subject: {Subject.Name} | Time: {Time} min ===");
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
                    Console.WriteLine($"Student Answer: {studentAnswer}");
                    if(question is ChooseAllQuestion chooseAllQuestion)
                    {
                        Console.WriteLine($"Correct Answers: {string.Join(", ", chooseAllQuestion.CorrectAnswers)}");
                    }
                     else
                    {
                        Console.WriteLine($"Correct Answer: {question.CorrectAnswers}");
                    }
                }
            }

            CorrectExam();
        }
    }
}
