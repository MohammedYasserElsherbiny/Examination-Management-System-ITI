using Examination_Management_System.AnswerModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.QuestionModel
{
    internal class ChooseOneQuestion : Question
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

        public ChooseOneQuestion(string _header, string _body, int _marks, string[] options, Answer _correctAnswer) : base(_header, _body, _marks)
        {
            int id = 1;
            foreach (var option in options)
            {
                Answers.Add(new Answer { ID = id++, Text = option });
            }
            CorrectAnswer = _correctAnswer;
        }
    }
}
