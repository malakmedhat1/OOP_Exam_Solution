using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Answers
{
    internal class Answer : IComparable<Answer>, ICloneable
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

        public int CompareTo(Answer? other)
        {
            if (other == null) return 1;
            return AnswerId.CompareTo(other.AnswerId);
        }

        public override string ToString()
        {
            return $"{AnswerId}. {AnswerText}";
        } 
        #endregion
    }
}
