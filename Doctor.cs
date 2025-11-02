using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_Management_System
{
    public class Doctor
    {
        public string Name { get; init; }

        public int Id { get; init; }
        public List<Questions> QuestionsList { get; set; } = new List<Questions>();


        public Doctor(int Id, string name)
        {
            this.Id = Id;
            this.Name = name;
        }

        public void AddQuestion(Questions q)
        {
            QuestionsList.Add(q);
        }

        public List<Questions> DoctorMode()
        {
            int I;
            int qeus;
            int Typeofquestions;
            int Num1;
            int Num2;
            int Num3;

            Console.WriteLine("How many Questions you want?");
            I = Convert.ToInt32(Console.ReadLine());

            for (qeus = 0; qeus < I; qeus++)
            {
                Console.WriteLine("Enter the type(s) of questions separated by space (1 for Choose, 2 for True/False, 3 for Multiple Choice):");
                string allInput = Console.ReadLine();

             
                string[] inputStrings = allInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);

              
                Num1 = inputStrings.Contains("1") ? 1 : 0;
                Num2 = inputStrings.Contains("2") ? 2 : 0;
                Num3 = inputStrings.Contains("3") ? 3 : 0;

                


                if (Num1 == 1)
                {
                    SavingQuestion();
                }

                else if (Num2 == 2)
                {
                    SavingQuestion();
                }
                else if (Num3 == 3)
                {
                    SavingQuestion();
                }


            }

            bool Choose = false;
            //while (!Choose)
            //{
            //
            //};

            return QuestionsList;
        }



        public void SavingQuestion()
        {
            double Degree1, quesMark1;
            string Thequestion1, Answer1, Quesquality1;

            Console.WriteLine("Enter the question level?");
            Quesquality1 = Console.ReadLine();

            Console.WriteLine("Enter the question...");
            Thequestion1 = Console.ReadLine();

            
            Console.WriteLine("Enter the question Degree?");
            while (!double.TryParse(Console.ReadLine(), out Degree1))
            {
                Console.WriteLine("Invalid input! Please enter a number for degree:");
            }

          
           

            Console.WriteLine("Answer is ...");
            Answer1 = Console.ReadLine();

            Questions newQuestion1 = new Questions(Thequestion1, Quesquality1, Degree1, Answer1);
            QuestionsList.Add(newQuestion1);



        }


        public static Doctor LoginDoctor(List<Doctor> doctors)
        {
            Console.WriteLine("Enter your ID:");
            int enteredId;


            while (!int.TryParse(Console.ReadLine(), out enteredId))
            {
                Console.WriteLine("Invalid ID. Please enter a valid number:");
            }

            foreach (var doc in doctors)
            {
                if (doc.Id == enteredId)
                {
                    Console.WriteLine($"Welcome, Dr. {doc.Name}!");
                    return doc;
                }
            }

            Console.WriteLine("Doctor not found. Please try again.\n");
            return null;
        }

       
    }



}

