using OOP_Exam.Answers;
using OOP_Exam.Exam;
using OOP_Exam.Questions;
using OOP_Exam.Subjects;
using System.Buffers.Text;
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

            Subject mathSubject = new Subject(1, "Mathematics");

            Console.WriteLine("Choose exam type:");
            Console.WriteLine("1. Final Exam");
            Console.WriteLine("2. Practical Exam");
            Console.Write("Enter your choice: ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                if (choice == 1)
                {
                    // Create Final Exam
                    FinalExam finalExam = new FinalExam(new TimeOnly(10, 0), 3);

                    // Create True/False Question
                    TrueOrFalse tfQuestion = new TrueOrFalse(
                        "Question 1",
                        "Is 2 + 2 = 4?",
                        5.0f,
                        true
                    );

                    // Create MCQ Question 1
                    MCQ mcqQuestion1 = new MCQ("Question 2", "What is 5 + 3?", 10.0f);
                    mcqQuestion1.AnswerList[0] = new Answer(1, "6");
                    mcqQuestion1.AnswerList[1] = new Answer(2, "8");
                    mcqQuestion1.AnswerList[2] = new Answer(3, "7");
                    mcqQuestion1.AnswerList[3] = new Answer(4, "9");
                    mcqQuestion1.RightAnswerIndex = 1; // Answer "8"

                    // Create MCQ Question 2
                    MCQ mcqQuestion2 = new MCQ("Question 3", "What is 10 / 2?", 10.0f);
                    mcqQuestion2.AnswerList[0] = new Answer(1, "4");
                    mcqQuestion2.AnswerList[1] = new Answer(2, "5");
                    mcqQuestion2.AnswerList[2] = new Answer(3, "6");
                    mcqQuestion2.AnswerList[3] = new Answer(4, "3");
                    mcqQuestion2.RightAnswerIndex = 1; // Answer "5"

                    finalExam.Questions[0] = tfQuestion;
                    finalExam.Questions[1] = mcqQuestion1;
                    finalExam.Questions[2] = mcqQuestion2;

                    mathSubject.CreateExam(finalExam);
                }
                else if (choice == 2)
                {
                    // Create Practical Exam
                    PracticalExam practicalExam = new PracticalExam(new TimeOnly(14, 0), 2);

                    // Create MCQ Questions for practical exam
                    MCQ mcqQuestion1 = new MCQ("Practical Question 1", "Write a function to add two numbers. What would be the return type?", 15.0f);
                    mcqQuestion1.AnswerList[0] = new Answer(1, "void");
                    mcqQuestion1.AnswerList[1] = new Answer(2, "int");
                    mcqQuestion1.AnswerList[2] = new Answer(3, "string");
                    mcqQuestion1.AnswerList[3] = new Answer(4, "float");
                    mcqQuestion1.RightAnswerIndex = 1; // Answer "int"

                    MCQ mcqQuestion2 = new MCQ("Practical Question 2", "Which access modifier allows access from anywhere?", 15.0f);
                    mcqQuestion2.AnswerList[0] = new Answer(1, "private");
                    mcqQuestion2.AnswerList[1] = new Answer(2, "protected");
                    mcqQuestion2.AnswerList[2] = new Answer(3, "public");
                    mcqQuestion2.AnswerList[3] = new Answer(4, "internal");
                    mcqQuestion2.RightAnswerIndex = 2; // Answer "public"

                    practicalExam.Questions[0] = mcqQuestion1;
                    practicalExam.Questions[1] = mcqQuestion2;

                    mathSubject.CreateExam(practicalExam);
                }
                else
                {
                    Console.WriteLine("Invalid choice!");
                    return;
                }

                // Start the exam
                Console.WriteLine($"\nStarting exam for: {mathSubject}");
                mathSubject.StartExam();

                // Demonstrate ICloneable
                Console.WriteLine("\n=== Demonstrating ICloneable ===");
                Subject clonedSubject = (Subject)mathSubject.Clone();
                Console.WriteLine($"Original: {mathSubject}");
                Console.WriteLine($"Cloned: {clonedSubject}");
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        
            #endregion
        }
    }
}
