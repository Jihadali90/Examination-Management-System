using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_Management_System
{
    internal class Student
    {
        public string Name { get; init; }
        public string ClassName { get; init; }

        public List<string> Answers { get; set; } = new List<string>();

        public Student(string name, string className)
        {
            this.Name = name;
            this.ClassName = className;
        }

        public void TakeExam(List<Questions> questions)
        {
            double totalScore = 0;
            double maxScore = 0;

            Console.WriteLine($"\nWelcome {Name} from class {ClassName}! Your exam is starting now...\n");

            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                Console.WriteLine($"Question {i + 1}: {q.Thequesion}");
                Console.Write("Your Answer: ");

                string studentAnswer = Console.ReadLine();
                Answers.Add(studentAnswer);

                if (!string.IsNullOrEmpty(q.Answer) && studentAnswer.Trim().ToLower() == q.Answer.Trim().ToLower())
                {
                    Console.WriteLine("Correct!\n");
                    totalScore += q.Degree;
                }
                else
                {
                    Console.WriteLine($"Wrong! The correct answer was: {q.Answer}\n");
                }

                maxScore += q.Degree;
            }

            Console.WriteLine($"Exam finished!\nYour total score: {totalScore}/{maxScore}");
        }
    }
}
