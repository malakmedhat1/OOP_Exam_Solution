using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.Answers;

namespace OOP_Exam.Questions
{
    internal class Question
    {
        public string? Header_of_the_question { get; set; }
        public string? Body_of_the_question { get; set; }
        public float Mark { get; set; }

        public Answer[] AnswerList = new Answer[4];
    }
}
