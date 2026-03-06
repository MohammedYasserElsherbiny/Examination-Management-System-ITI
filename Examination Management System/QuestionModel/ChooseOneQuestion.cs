using Examination_Management_System.AnswerModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.QuestionModel
{
    internal class ChooseOneQuestion : Question
    {
        public override bool CheckAnswer(AnswerList studentAnswer)
        {
            if (studentAnswer == null || studentAnswer.count == 0) return false;
            if (studentAnswer.count != CorrectAnswers.count) return false;

            studentAnswer.Sort();
            CorrectAnswers.Sort();
            for (int i = 0; i < studentAnswer.count; i++)
            {
                if (!studentAnswer[i].Equals(CorrectAnswers[i]))
                    return false;
            }
            return true;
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
                Answers.Add(new Answer ( id++, option ));
            }
            CorrectAnswers = new AnswerList();
            CorrectAnswers.Add(_correctAnswer);
        }
    }
}
