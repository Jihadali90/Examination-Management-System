

using System;

namespace Examination_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Doctor> doctors = new List<Doctor>
        {
            new Doctor(50020, "ahmed nasser"),
            new Doctor(50200, "gehan mohamed"),
            new Doctor(81000, "sameh wael"),
            new Doctor(10920, "mohamed saleh"),
            new Doctor(15660, "michal farid")
        };

            Doctor currentDoctor = null; 
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("Choose the mode you want:");
                Console.WriteLine("S - Student");
                Console.WriteLine("D - Doctor");
                Console.WriteLine("E - Exit");
                Console.Write("Your choice: ");

                string choice = Console.ReadLine().ToUpper();

                switch (choice)
                {
                    case "S":
                        Console.WriteLine("You chose Student mode\n");

                        if (currentDoctor == null || currentDoctor.QuestionsList.Count == 0)
                        {
                            Console.WriteLine("No questions available. Please ask a doctor to add questions first.");
                            break;
                        }

                        Console.Write("Enter your name: ");
                        string studentName = Console.ReadLine();

                        Console.Write("Enter your class: ");
                        string studentClass = Console.ReadLine();

                        Student student = new Student(studentName, studentClass);

                        student.TakeExam(currentDoctor.QuestionsList);

                        break;

                    case "D":
                        Console.WriteLine("You chose Doctor mode\n");

                        currentDoctor = Doctor.LoginDoctor(doctors);

                        if (currentDoctor != null)
                        {
                            List<Questions> myQuestions = currentDoctor.DoctorMode();

                            Console.WriteLine($"\nYou added {myQuestions.Count} questions.\n");
                        }
                        else
                        {
                            Console.WriteLine("Access denied.\n");
                        }
                        break;

                    case "E":
                        Console.WriteLine("Exiting program...");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice, please try again.\n");
                        break;
                }
            }
        }
    }




}
    



