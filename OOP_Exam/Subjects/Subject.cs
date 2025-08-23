using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Subjects
{
    internal class Subject : IComparable<Subject>, ICloneable
    {
        #region Properties
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Exam.Exam? ExamOfTheSubject { get; set; }
        #endregion

        #region Constructors
        public Subject() { }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }
        #endregion

        #region Methods
        public void CreateExam(Exam.Exam exam)
        {
            ExamOfTheSubject = exam;
            Console.WriteLine($"Exam created for subject: {SubjectName}");
        }

        public void StartExam()
        {
            if (ExamOfTheSubject != null)
            {
                ExamOfTheSubject.ShowExam();
                ExamOfTheSubject.ShowResults();
            }
            else
                Console.WriteLine("No exam has been created for this subject.");
        }

        public object Clone()
        {
            var cloned = new Subject(SubjectId, SubjectName ?? "");
            if (ExamOfTheSubject != null)
                cloned.ExamOfTheSubject = (Exam.Exam)ExamOfTheSubject.Clone();
            return cloned;
        }

        public int CompareTo(Subject? other)
        {
            if (other == null) return 1;
            return SubjectId.CompareTo(other.SubjectId);
        }

        public override string ToString()
        {
            return $"Subject ID: {SubjectId}, Name: {SubjectName}";
        } 
        #endregion
    }
}