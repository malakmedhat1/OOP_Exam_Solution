using OOP_Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Exam
{
    internal class PracticalExam : Exam
    {
        public PracticalExam() : base() { }

        public PracticalExam(TimeOnly timeOfTheExam, int numberOfQuestions) : base(timeOfTheExam, numberOfQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("\n=== PRACTICAL EXAM ===");
            Console.WriteLine($"Exam Time: {TimeOfTheExam}");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");

            for (int i = 0; i < Questions.Length && Questions[i] != null; i++)
            {
                Questions[i].DisplayQuestion();
                Console.Write("Enter your answer: ");

                if (int.TryParse(Console.ReadLine(), out int answer))
                {
                    // For practical exam, we don't need to store answers
                    // Just acknowledge the input
                    Console.WriteLine($"Answer recorded: {answer}");
                }
            }
        }

        public override void ShowResults()
        {
            Console.WriteLine("\n=== PRACTICAL EXAM - CORRECT ANSWERS ===");

            for (int i = 0; i < Questions.Length && Questions[i] != null; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1}: {Questions[i].Body_of_the_question}");
                Console.WriteLine($"Correct Answer: {Questions[i].AnswerList[Questions[i].RightAnswerIndex].AnswerText}");
            }
        }
    }
}

