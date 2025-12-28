using ConsoleTables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GeneticAlgortihm
{
    internal class Chromosome
    {
        public List<float> Value { get; set; }
        public float Diversity { get; set; }
        public float Fitness { get; set; }

        public Chromosome(List<float> value, float diversity, float fitness)
        {
            Value = value;
            this.Diversity = diversity;
            Fitness = fitness;
        }
        public Chromosome(List<float> value)
        {
            Value = value;
            this.Diversity = 0;
        }
        public Chromosome()
        {
            Value = new List<float>();
        }

        public override string ToString()
        {
            string values = string.Empty;
            foreach (float value in this.Value)
            {
                values += value.ToString() + ", ";
            }
            string diversity = this.Diversity.ToString();
            string fitness = this.Fitness.ToString();

            return "Values:\n" + values + "\nDiversity: " + diversity + "\nFitness: " + fitness;
        }

        public static ConsoleTable ToTable(List<Chromosome> chromosomes)
        {
            var table = new ConsoleTable("Values", "Diversity", "Fitness");
            foreach (Chromosome chromosome in chromosomes)
            {
                string values = string.Empty;
                foreach (float v in chromosome.Value)
                {
                    values += v + ", ";
                }
                table.AddRow(values, chromosome.Diversity, chromosome.Fitness);
            }

            return table;
        }

        public float Manhattan(List<float> values)
        {
            float sum = 0.0f;
            for (int i = 0; i < values.Count; i++)
            {
                sum += Math.Abs(this.Value[i] - values[i]);
            }
            return sum;
        }

        public void Step(List<float> values, float stepSize)
        {
            Random random = new Random();

            for (int i = 0; i < values.Count; i++)
            {
                int randomSign = random.Next(-1, 1);
                if (randomSign < 0) values[i] -= stepSize;
                else if (randomSign > 0) values[i] += stepSize;
            }
        }

        public static float Rastrigin(List<float> values)
        {
            int A = 10;
            int n = 2;
            float fitness = 0.0f;

            for (int i = 0; i < n; i++)
            {
                fitness += (float)(Math.Pow(values[i], 2) - A * Math.Cos(Math.PI * 2 * values[i]));
            }
            fitness += A * n;

            return fitness;
        }

        public static float Booth(List<float> values)
        {
            float x = values[0];
            float y = values[1];
            return (float)(Math.Pow( (x + 2*y - 7) , 2) + Math.Pow( (2*x + y - 5) , 2));
        }

        public static float Levi(List<float> values)
        {
            float x = values[0];
            float y = values[1];

            return (float)(Math.Pow(
                Math.Sin(3 * Math.PI * x), 2) +
                Math.Pow((x - 1), 2) *
                (1 + Math.Pow(Math.Sin(3 * Math.PI * y), 2)) +
                Math.Pow((y - 1), 2) *
                (1 + Math.Pow(Math.Sin(2 * Math.PI * y), 2))
                );
        }
            
        public static void CalcDiversity(List<Chromosome> chromosomes)
        {
            for (int d = 0; d < chromosomes.Count; d++) 
            {
                float div = 0.0f;
                for(int i = 0; i < chromosomes.Count; i++)
                {
                    div += chromosomes[d].Manhattan(chromosomes[i].Value);
                }
                chromosomes[d].Diversity = div;
            }      
        }

        public void CalcFitness(int function)
        {
            switch (function)
            {
                case (int)Algorithm.Functions.Rastrigin:
                    this.Fitness = Rastrigin(this.Value);
                    break;
                case (int)Algorithm.Functions.Booth:
                    this.Fitness = Booth(this.Value);
                    break;
                case (int)Algorithm.Functions.Levi:
                    this.Fitness = Levi(this.Value);
                    break;
                default:
                    throw new Exception("Fitness Error >> Couldn't recognize function");
            }
        }
    }
}