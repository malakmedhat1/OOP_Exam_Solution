using OOP_Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Exam
{
    internal class FinalExam : Exam
    {
        #region Properties
        private int[] userAnswers;
        private float totalScore;
        #endregion

        #region Constructors
        public FinalExam() : base()
        {
            userAnswers = new int[0];
        }

        public FinalExam(string timeOfTheExam, int numberOfQuestions) : base(timeOfTheExam, numberOfQuestions)
        {
            userAnswers = new int[numberOfQuestions];
        }

        #endregion

        #region Methods

        public void InitializeArrays()
        {
            if (NumberOfQuestions > 0)
            {
                InitializeQuestions();
                userAnswers = new int[NumberOfQuestions];
            }
        }

        public override void ShowExam()
        {
            Console.WriteLine("\n=== FINAL EXAM ===");
            Console.WriteLine($"Exam Time: {TimeOfTheExam}");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");

            totalScore = 0;

            for (int i = 0; i < Questions.Length && Questions[i] != null; i++)
            {
                Questions[i].DisplayQuestion();
                Console.Write("Enter your answer: ");

                if (int.TryParse(Console.ReadLine(), out int answer))
                {
                    userAnswers[i] = answer;
                    if (Questions[i].CheckAnswer(answer))
                    {
                        totalScore += Questions[i].Mark;
                    }
                }
                else
                {
                    userAnswers[i] = 0;
                }
            }
        }

        public override void ShowResults()
        {
            Console.WriteLine("\n=== FINAL EXAM RESULTS ===");

            for (int i = 0; i < Questions.Length && Questions[i] != null; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1}:");
                Console.WriteLine($"Q: {Questions[i].Body_of_the_question}");

                Console.WriteLine("Answers:");
                for (int j = 0; j < Questions[i].AnswerList.Length && Questions[i].AnswerList[j] != null; j++)
                {
                    string marker = (j == Questions[i].RightAnswerIndex) ? " (Correct)" : "";
                    string userChoice = (userAnswers[i] - 1 == j) ? " (Your Choice)" : "";
                    Console.WriteLine($"  {j + 1}. {Questions[i].AnswerList[j].AnswerText}{marker}{userChoice}");
                }

                bool isCorrect = Questions[i].CheckAnswer(userAnswers[i]);
                Console.WriteLine($"Your Answer: {userAnswers[i]} - {(isCorrect ? "Correct" : "Incorrect")}");
                Console.WriteLine($"Points: {(isCorrect ? Questions[i].Mark : 0)}/{Questions[i].Mark}");
            }

            float maxScore = 0;
            foreach (var question in Questions)
            {
                if (question != null)
                    maxScore += question.Mark;
            }

            Console.WriteLine($"\nTotal Grade: {totalScore}/{maxScore} ({(totalScore / maxScore) * 100:F1}%)");
        }

        public override object Clone()
        {
            var cloned = (FinalExam)base.Clone();
            cloned.userAnswers = new int[userAnswers.Length];
            Array.Copy(userAnswers, cloned.userAnswers, userAnswers.Length);
            cloned.totalScore = totalScore;
            return cloned;
        } 
        #endregion
    }
}
