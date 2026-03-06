using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_Management_System.AnswerModel
{
    internal class AnswerList
    {
        public List<Answer> _answers { get; set; }
        public int count { get => _answers.Count; }
        public AnswerList()
        {
            _answers = new List<Answer>();
        }
        public void Add(Answer answer)
        {
            _answers.Add(answer);
        }
        public Answer GetById(int id)
        {
            return _answers.Find(a => a.ID == id);
        }
        public void Sort()
        {
            _answers.Sort();
        }
        public Answer this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();
                return _answers[index];
            }
        }
        override public string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var answer in _answers)
            {
                sb.AppendLine(answer.ToString());
            }
            return sb.ToString();
        }
    }
}
