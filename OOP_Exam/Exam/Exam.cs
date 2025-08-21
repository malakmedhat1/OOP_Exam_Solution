using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Exam
{
    internal class Exam
    {
        public TimeOnly TimeOfTheExam { get; set; }
        public int NumberOfQuestions { get; set; }

        public Exam() { }

        ////c.Show Exam Functionality that its implementations will be
        //different for each exam based on its type. ???

        public virtual void ShowExam()
        {
            Console.WriteLine($"Exam Time: {TimeOfTheExam}");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
        }
        public Exam(TimeOnly timeOfTheExam, int numberOfQuestions)
        {
            TimeOfTheExam = timeOfTheExam;
            NumberOfQuestions = numberOfQuestions;
        }
        public override string ToString()
        {
            return $"Exam Time: {TimeOfTheExam}, Number of Questions: {NumberOfQuestions}";
        }





        }
}
