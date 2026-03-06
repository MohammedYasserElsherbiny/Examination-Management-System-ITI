using Examination_Management_System.AnswerModel;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Examination_Management_System.QuestionModel
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList Answers { get; set; }
        public Answer CorrectAnswer { get; set; }
        public AnswerList CorrectAnswers { get; set; }
        public abstract void Display();
        public abstract bool CheckAnswer(params Answer[] studentAnswer);
        override public string ToString()
        {
            return $"{Header}\n{Body}\nMarks: {Marks}";
        }
        override public bool Equals(object obj)
        {
            if (obj is Question question)
            {
                return Header == question.Header && Body == question.Body && Marks == question.Marks;
            }
            return false;
        }
        override public int GetHashCode()
        {
            return HashCode.Combine(Header, Body, Marks);
        }
        public Question(string _header, string _body, int _marks) 
        {
            if (string.IsNullOrWhiteSpace(_header)) throw new ArgumentException("Header cannot be empty.");
            if (string.IsNullOrWhiteSpace(_body)) throw new ArgumentException("Body cannot be empty.");
            if (_marks <= 0) throw new ArgumentException("Marks must be greater than 0.");

            Header = _header;
            Body = _body;
            Marks = _marks;
            Answers = new AnswerList();
        }
    }
}
