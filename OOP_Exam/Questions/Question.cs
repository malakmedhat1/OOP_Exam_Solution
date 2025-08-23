using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP_Exam.Answers;

namespace OOP_Exam.Questions
{
    namespace OOP_Exam.Questions
    {
        internal abstract class Question : IComparable<Question>, ICloneable
        {
            #region Properties
            public string? Header_of_the_question { get; set; }
            public string? Body_of_the_question { get; set; }
            public float Mark { get; set; }
            public Answer[] AnswerList { get; set; }
            public int RightAnswerIndex { get; set; }
            #endregion

            #region Constructors
            public Question()
            {
                AnswerList = new Answer[4];
            }

            public Question(string header, string body, float mark) : this()
            {
                Header_of_the_question = header;
                Body_of_the_question = body;
                Mark = mark;
            }
            #endregion

            #region Methods
            public abstract void DisplayQuestion();
            public abstract bool CheckAnswer(int userAnswer);

            public virtual object Clone()
            {
                var cloned = (Question)MemberwiseClone();
                cloned.AnswerList = new Answer[AnswerList.Length];
                for (int i = 0; i < AnswerList.Length; i++)
                {
                    if (AnswerList[i] != null)
                        cloned.AnswerList[i] = (Answer)AnswerList[i].Clone();
                }
                return cloned;
            }

            public int CompareTo(Question? other)
            {
                if (other == null) return 1;
                return Mark.CompareTo(other.Mark);
            }

            public override string ToString()
            {
                return $"Header: {Header_of_the_question}\n Body: {Body_of_the_question}\n Mark: {Mark}";
            } 
            #endregion
        }
    }
}
