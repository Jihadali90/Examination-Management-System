using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_Management_System
{
    public class Questions 
    {
        public string Thequesion { get; set; }

        public string Quesquality { get; set; }
        public double Degree{ get; init; }
        public string Answer { get; set; }




        public Questions(string thequesion, string Quesquality, double Degree, string answer)


        {


            this.Quesquality = Quesquality;
            this.Degree = Degree;
            this.Thequesion = thequesion;
            Answer = answer;
        }
    }
}
