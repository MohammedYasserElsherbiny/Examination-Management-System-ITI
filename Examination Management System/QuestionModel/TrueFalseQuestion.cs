using Examination_Management_System.AnswerModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.QuestionModel
{
    internal class TrueFalseQuestion : Question
    {
        public override bool CheckAnswer(params Answer[] studentAnswer)
        {
            if (studentAnswer == null || studentAnswer.Length == 0) return false;
            return studentAnswer[0].Equals(CorrectAnswer);
        }

        public override void Display()
        {
            Console.WriteLine(this);
            foreach (var answer in Answers._answers)
            {
                Console.WriteLine($"{answer.ID}. {answer.Text}");
            }
        }

        public TrueFalseQuestion(string _header, string _body, int _marks, Answer _correctAnswer) : base(_header, _body, _marks)
        {
            Answers.Add(new Answer { ID = 1, Text = "True" });
            Answers.Add(new Answer { ID = 2, Text = "False" });
            CorrectAnswer = _correctAnswer;
        }
    }
}
