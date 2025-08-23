using OOP_Exam.Answers;
using OOP_Exam.Questions.OOP_Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Questions
{
    internal class MCQ : Question
    {
        #region Constructors
        public MCQ() : base() { }

        public MCQ(string header, string body, float mark) : base(header, body, mark) { }
        #endregion

        #region Methods
        public override void DisplayQuestion()
        {
            Console.WriteLine($"\n{Header_of_the_question}");
            Console.WriteLine($"{Body_of_the_question}");
            Console.WriteLine($"Mark: {Mark}");

            for (int i = 0; i < AnswerList.Length && AnswerList[i] != null; i++)
            {
                Console.WriteLine($"{i + 1}. {AnswerList[i].AnswerText}");
            }
        }

        public override bool CheckAnswer(int userAnswer)
        {
            return userAnswer - 1 == RightAnswerIndex;
        }

        public override object Clone()
        {
            var cloned = new MCQ(Header_of_the_question ?? "", Body_of_the_question ?? "", Mark);
            cloned.AnswerList = new Answer[AnswerList.Length];
            for (int i = 0; i < AnswerList.Length; i++)
            {
                if (AnswerList[i] != null)
                    cloned.AnswerList[i] = (Answer)AnswerList[i].Clone();
            }
            cloned.RightAnswerIndex = RightAnswerIndex;
            return cloned;
        } 
        #endregion
    }
}
