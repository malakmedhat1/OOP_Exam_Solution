using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Answers
{
    internal class Answer : ICloneable
    {
        #region Properties
        public int AnswerId { get; set; }
        public string? AnswerText { get; set; }
        #endregion

        #region Constructors
        public Answer() { }

        public Answer(int answerId, string answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;
        }
        #endregion

        #region Methods
        public object Clone()
        {
            return new Answer(AnswerId, AnswerText ?? "");
        }

        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        } 
        #endregion
    }
}
