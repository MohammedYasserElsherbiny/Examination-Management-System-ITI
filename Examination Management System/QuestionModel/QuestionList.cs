using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Examination_Management_System.QuestionModel
{
    internal class QuestionList : List<Question>
    {
        private readonly string _filePath;
        public QuestionList(string fileName)
        {
            _filePath = fileName;
        }

        public new void Add(Question question)
        {
            base.Add(question);

            try
            {
                using (StreamWriter sw = new StreamWriter(_filePath, true))
                {
                    sw.WriteLine("-------------------------------------------");
                    sw.WriteLine($"Header   : {question.Header}");
                    sw.WriteLine($"Body     : {question.Body}");
                    sw.WriteLine($"Marks    : {question.Marks}");
                    sw.WriteLine("-------------------------------------------");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not write to log file: {ex.Message}");
            }
        }
    }
}
