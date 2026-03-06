using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.AnswerModel
{
    internal class Answer : IComparable<Answer>
    {
        public int ID { get; set; }
        public string Text { get; set; }
        public Answer(int id, string text)
        {
            if (id <= 0) throw new ArgumentException("Answer ID must be a positive integer.");
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Answer text cannot be empty.");
            ID = id;
            Text = text;
        }
        override public string ToString()
        {
            return Text;
        }
        override public bool Equals(object obj)
        {
            if (obj is Answer answer)
            {
                return Text == answer.Text;
            }
            return false;
        }
        override public int GetHashCode()
        {
            return Text.GetHashCode();
        }

        public int CompareTo(Answer? other)
        {
            return ID.CompareTo(other?.ID);
        }
    }
}
