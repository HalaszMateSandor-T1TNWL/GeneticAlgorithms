using GeneticAlgortihm;
using ChoETL;

namespace Program
{
    public class Runnable
    {
        public static void Main(string[] args)
        {
            List<Chromosome> solutions = GeneticAlgortihm.Algorithm.GeneticAlgorithm(
                dimension: 10,
                generationCount: 20,
                function: (int)Algorithm.Functions.Rastrigin,
                crossoverPointCount: 10,
                useDiversity: false
                );
            Chromosome best = solutions.OrderBy(c => c.Fitness).First();

            Console.WriteLine("The best solution is: \n");

            Console.WriteLine(best.ToString());
            if(best.Value.Count > 2)
            {
                Console.WriteLine("With a winning Value of: " + best.Value.Select(v => v).Where(v => v >= 0).Min());
            }
        }
    }
}