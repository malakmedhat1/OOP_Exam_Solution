using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Questions
{
    internal class MCQ : Question
    {
        public MCQ() { }
        public MCQ(string header, string body, float mark)
        {
            Header_of_the_question = header;
            Body_of_the_question = body;
            Mark = mark;
        }


    }
}
