using OOP_Exam.Answers;
using OOP_Exam.Exam;
using OOP_Exam.Questions;
using OOP_Exam.Subjects;
using System.Buffers.Text;
using System.Data;
using System.Runtime.Intrinsics.X86;

namespace OOP_Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Note: Implement Icloneable, IComparable, consider overriding ToString, 
            //use constructor chaining(If needed).

            #region  Design a Class to represent the Question Object, Question is 
            //consisting of:  
            //a.Header of the question
            //b.Body of the question
            //c.Mark

            #endregion

            #region 2. System has two types of exams (Final and Practical) 

            #endregion

            #region 3. We want the application to accept different Question Types:
            //For Final Exam: 
            //            a.True or False
            //            b.MCQ(Choose one answer)
            //For Practical Exam:
            //            a.MCQ
            //Note: We need to define a Base Question class and every type as an inherited one.
            #endregion

            #region 4. We need to define a class for the answers (AnswerId, AnswerText). 

            #endregion

            #region 5. Question is associated with an Array of answers and its right answer(Answers[ ] AnswerList).


            #endregion

            #region 6. Design a Base class Exam describe the common attributes 
            //concerning the exam:
            //a. Time of exam 
            //b.Number of Questions
            //c.Show Exam Functionality that its implementations will be
            //different for each exam based on its type. ???

            #endregion

            #region 7. Every Exam object is Associated to a Subject. 
            //Note: The Subject is a class that contains the following members: 
            //a.Subject Id. 
            //b.Subject Name. 
            //c.Exam of the subject. 
            //d.We need to implement functionality to create the exam of
            //the subject. 
            #endregion

            #region 8- Practical Exam Shows the right answer after finishing the Exam. 

            #endregion

            #region 9- Final Exam Shows the Questions, Answers and Grade. 

            #endregion

            #region 10- In the Main you need to declare a subject object to create one type  of exam. 

            Console.WriteLine("Enter Your Exam Subject: ");
            string? input = Console.ReadLine();
            Subject subject = new Subject(1, input);

            Console.WriteLine("Choose exam type:");
            Console.WriteLine("1. Final Exam");
            Console.WriteLine("2. Practical Exam");
            Console.Write("Enter your choice: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        
                        FinalExam finalExam = new FinalExam();
                        Console.WriteLine("Enter your Exam Time Between 30min to 120min");
                        finalExam.TimeOfTheExam = Console.ReadLine();

                        Console.WriteLine("How Many Questions In Your Exam?");
                        int.TryParse(Console.ReadLine(), out int result);
                        
                        finalExam.NumberOfQuestions = result;
                        finalExam.InitializeArrays(); 

                        for (int i = 0; i < finalExam.NumberOfQuestions; i++)
                        {
                            Console.WriteLine($"Enter Question {i} Type:\n 1. MCQ \n 2. True&False");
                            if (int.TryParse(Console.ReadLine(), out int questionChoice))
                            {
                                switch (questionChoice)
                                {
                                    case 1:
                                        string header = $"MCQ Question {i + 1}";

                                        Console.WriteLine($"Enter question {i + 1} body: ");
                                        string? body = Console.ReadLine();

                                        Console.WriteLine($"Enter question {i + 1} mark: ");
                                        float.TryParse(Console.ReadLine(), out float mark);

                                        MCQ mcq = new MCQ(header, body, mark);
                                        for (int j = 0; j < 4; j++)
                                        {
                                            Console.WriteLine($"Enter answer {j + 1} text: ");
                                            string? answerText = Console.ReadLine();
                                            mcq.AnswerList[j] = new Answer(j + 1, answerText);
                                        }

                                        Console.WriteLine("Enter the right answer index (1-4): ");
                                        int.TryParse(Console.ReadLine(), out int rightAnswerIndex);
                                        mcq.RightAnswerIndex = rightAnswerIndex - 1;

                                        finalExam.Questions[i] = mcq;
                                        break;
                                    case 2:
                                        string tfHeader = $"T/F Question {i + 1}";

                                        Console.WriteLine($"Enter question {i + 1} body: ");
                                        string? tfBody = Console.ReadLine();

                                        Console.WriteLine($"Enter question {i + 1} mark: ");
                                        float.TryParse(Console.ReadLine(), out float tfMark);

                                        Console.WriteLine("Enter the correct answer (true/false): ");
                                        bool.TryParse(Console.ReadLine(), out bool correctAnswer);
                                        TrueOrFalse tf = new TrueOrFalse(tfHeader, tfBody, tfMark, correctAnswer);

                                        finalExam.Questions[i] = tf;
                                        break;
                                    default:
                                        Console.WriteLine("Invalid choice!");
                                        i--; 
                                        break;
                                }
                            }
                        }
                        subject.CreateExam(finalExam);
                        break;
                    case 2:
                        PracticalExam practicalExam = new PracticalExam();
                        
                        Console.WriteLine("Enter your Exam Time Between 30min to 120min");
                        practicalExam.TimeOfTheExam = Console.ReadLine();
                        
                        Console.WriteLine("How Many Questions In Your Exam?");
                        int.TryParse(Console.ReadLine(), out int res);
                        
                        practicalExam.NumberOfQuestions = res;
                        practicalExam.InitializeArrays(); 

                        for (int i = 0; i < practicalExam.NumberOfQuestions; i++)
                        {
                            string header = $"MCQ Question {i + 1}";

                            Console.WriteLine($"Enter question {i + 1} body: ");
                            string? body = Console.ReadLine();

                            Console.WriteLine($"Enter question {i + 1} mark: ");
                            float.TryParse(Console.ReadLine(), out float mark);
                            MCQ mcq = new MCQ(header, body, mark);

                            for (int j = 0; j < 4; j++)
                            {
                                Console.WriteLine($"Enter answer {j + 1} text: ");
                                string? answerText = Console.ReadLine();
                                mcq.AnswerList[j] = new Answer(j + 1, answerText);
                            }

                            Console.WriteLine("Enter the right answer index (1-4): ");
                            int.TryParse(Console.ReadLine(), out int rightAnswerIndex);
                            mcq.RightAnswerIndex = rightAnswerIndex - 1;

                            practicalExam.Questions[i] = mcq;
                        }
                        subject.CreateExam(practicalExam);
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        return;
                }

                Console.WriteLine("Show Exam?? y/n: ");
                string? showExam = Console.ReadLine();
                if (showExam == "y" || showExam == "Y")
                {
                    subject.StartExam();
                }
                else
                {
                    Console.WriteLine("Exit");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }

            #endregion

        }
    }
}