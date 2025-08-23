using OOP_Exam.Answers;
using OOP_Exam.Questions.OOP_Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Questions
{
    internal class TrueOrFalse : Question
    {
        #region Constructors
        public TrueOrFalse() : base()
        {
            AnswerList[0] = new Answer(1, "True");
            AnswerList[1] = new Answer(2, "False");
        }

        public TrueOrFalse(string header, string body, float mark, bool correctAnswer) : this()
        {
            Header_of_the_question = header;
            Body_of_the_question = body;
            Mark = mark;
            RightAnswerIndex = correctAnswer ? 0 : 1;
        }
        #endregion

        #region Methods
        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Header_of_the_question}");
            Console.WriteLine($"{Body_of_the_question}");
            Console.WriteLine($"Mark: {Mark}");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }

        public override bool CheckAnswer(int userAnswer)
        {
            return userAnswer - 1 == RightAnswerIndex;
        }

        public override object Clone()
        {
            var cloned = new TrueOrFalse();
            cloned.Header_of_the_question = Header_of_the_question;
            cloned.Body_of_the_question = Body_of_the_question;
            cloned.Mark = Mark;
            cloned.RightAnswerIndex = RightAnswerIndex;
            return cloned;
        } 
        #endregion
    }
}
