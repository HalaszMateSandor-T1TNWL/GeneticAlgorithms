using TravellingSalesmanProblem;
using TSPHelper;

namespace Program
{
    public class Runnable
    {
        public static void Main(string[] args)
        {

            var tspProblem = new List<Tuple<int, int>>();
            tspProblem.Add(Tuple.Create(1, 2));
            tspProblem.Add(Tuple.Create(4, 2));
            tspProblem.Add(Tuple.Create(5, 2));
            tspProblem.Add(Tuple.Create(6, 4));
            tspProblem.Add(Tuple.Create(4, 4));
            tspProblem.Add(Tuple.Create(3, 8));
            tspProblem.Add(Tuple.Create(1, 5));
            tspProblem.Add(Tuple.Create(2, 3));
            tspProblem.Add(Tuple.Create(3, 8));
            tspProblem.Add(Tuple.Create(8, 1));

            Dictionary<Tuple<int, int>, int> tspDict = TSPHelp.TSPTransformer(tspProblem);

            List<int> s = new List<int> { 0, 4, 2, 6, 5, 3, 7, 1, 8, 3 };
            List<int> sOpt = TSP.GeneticAlgorithm(
                                                tspDict: tspDict, 
                                                start: s, 
                                                populationSize: 100, 
                                                generationCount: 100, 
                                                mutationCount: 50, 
                                                crossoverCount: 50
                                            );

            string route = string.Empty;
            foreach(var v in sOpt)
            {
                route += v + ", ";
            }

            route += "Fitness: " + TSP.Fitness(tspDict, sOpt).ToString();
            Console.WriteLine(route);



        }
    }
}