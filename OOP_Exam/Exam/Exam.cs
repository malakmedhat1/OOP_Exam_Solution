using OOP_Exam.Questions.OOP_Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Exam
{
    internal abstract class Exam : IComparable<Exam>, ICloneable
    {
        #region Properties
        public string TimeOfTheExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        #endregion

        #region Constructors
        public Exam()
        {
            Questions = new Question[0];
        }

        public Exam(string timeOfTheExam, int numberOfQuestions) : this()
        {
            TimeOfTheExam = timeOfTheExam;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[numberOfQuestions];
        }
        #endregion

        #region Methods

        public void InitializeQuestions()
        {
            if (NumberOfQuestions > 0)
            {
                Questions = new Question[NumberOfQuestions];
            }
        }

        public abstract void ShowExam();
        public abstract void ShowResults();

        public virtual object Clone()
        {
            var cloned = (Exam)MemberwiseClone();
            cloned.Questions = new Question[Questions.Length];
            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] != null)
                    cloned.Questions[i] = (Question)Questions[i].Clone();
            }
            return cloned;
        }

        public int CompareTo(Exam? other)
        {
            if (other == null) return 1;
            return TimeOfTheExam.CompareTo(other.TimeOfTheExam);
        }

        public override string ToString()
        {
            return $"Exam Time: {TimeOfTheExam}, Number of Questions: {NumberOfQuestions}";
        } 
        #endregion
    }

}
