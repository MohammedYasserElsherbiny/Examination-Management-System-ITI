using Examination_Management_System.AnswerModel;
using Examination_Management_System.QuestionModel;
using Examination_Management_System.EventInfrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using Examination_Management_System.SubjectModel;

namespace Examination_Management_System.ExamModel
{
    internal abstract class Exam : ICloneable, IComparable<Exam>    
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; }
        public Dictionary<Question, AnswerList> QuestionAnswerDictionary { get; set; }
        public Subject Subject { get; set; }
        public ExamMode Mode { get; set; }
        public event ExamStartedHandler ExamStarted;
        public abstract void ShowExam();
        public virtual void Start()
        {
            ExamStarted?.Invoke(this, new ExamEventArgs ( this.Subject,  this ));
            Console.WriteLine($"\n=== Exam Starting ({GetType().Name}) | Subject: {Subject.Name} | Time: {Time} min ===");
            Mode = ExamMode.Starting;
        }
        public virtual void Finish()
        {
            Mode = ExamMode.Finished;
            Console.WriteLine("\n=== Exam Finished ===");
        }
        public void CorrectExam()
        {
            int score = 0;
            int total = 0;

            foreach (var question in Questions)
            {
                if (question == null) continue;

                if (QuestionAnswerDictionary.TryGetValue(question, out AnswerList studentAnswer))
                {
                    bool correct = question.CheckAnswer(studentAnswer);
                    if (correct) score += question.Marks;
                }
                total += question.Marks;
            }

            Console.WriteLine($"\n--- Result: {score} / {total} ---");
        }

       
        public object Clone()
        {
            Exam clone = (Exam)this.MemberwiseClone();

            if (this.Subject != null)
            {
                clone.Subject = new Subject(this.Subject.Name);
            }

            if (this.Questions != null)
            {
                clone.Questions = new List<Question>();
                foreach (var q in this.Questions)
                {
                    clone.Questions.Add(q);
                }
            }

            if (this.QuestionAnswerDictionary != null)
            {
                clone.QuestionAnswerDictionary = new Dictionary<Question, AnswerList>();
                foreach (var entry in this.QuestionAnswerDictionary)
                {
                    clone.QuestionAnswerDictionary.Add(entry.Key, entry.Value);
                }
            }

            clone.ExamStarted = null;

            return clone;
        }

        public int CompareTo(Exam? other)
        {
            if (other == null) return 1;
            int cmp = Time.CompareTo(other.Time);
            if (cmp != 0) return cmp;
            return NumberOfQuestions.CompareTo(other.NumberOfQuestions);
        }

        public override bool Equals(object obj)
        {
            return obj is Exam other &&
                   Time == other.Time &&
                   NumberOfQuestions == other.NumberOfQuestions &&
                   Subject?.Name == other.Subject?.Name;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Time, NumberOfQuestions, Subject?.Name);
        }

        public override string ToString()
        {
            return $"{GetType().Name}: {Subject?.Name} ({Time} mins, {NumberOfQuestions} Questions, Mode: {Mode})";
        }
    }
}
