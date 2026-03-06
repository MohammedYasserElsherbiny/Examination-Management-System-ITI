using Examination_Management_System.AnswerModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Examination_Management_System.QuestionModel
{
    internal class ChooseAllQuestion : Question
    {
        public override bool CheckAnswer(params Answer[] studentAnswer)
        {
            if (studentAnswer == null || studentAnswer.Length == 0) return false;
            if (studentAnswer.Length != CorrectAnswers.count) return false;

            Array.Sort(studentAnswer);
            CorrectAnswers.Sort();
            for(int i = 0; i < studentAnswer.Length; i++)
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

        public ChooseAllQuestion(string _header, string _body, int _marks, string[] options, AnswerList _correctAnswers) : base(_header, _body, _marks)
        {
            int id = 1;
            foreach (var option in options)
            {
                Answers.Add(new Answer( id++, option ));
            }
            CorrectAnswers = _correctAnswers;
        }
    }
}
