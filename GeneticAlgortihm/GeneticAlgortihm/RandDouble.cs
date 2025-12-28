using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomDouble
{
    internal class RandDouble
    {
        public static double DoubleRand(double? bottom, double? top) 
        {
            if(bottom == null) throw new ArgumentNullException("Bottom value missing");
            if (top == null) throw new ArgumentException("Top value missing");

            Random random = new Random();

            double randomNumber = random.NextDouble();

            double final = (double)(randomNumber * (top - bottom) + bottom);

            return final;
        }



    }
}
