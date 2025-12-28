using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace TravellingSalesmanProblem
{
    internal class TSP
    {
        public static List<int> Mutate(List<int> chromosomes)
        {
            Random rand = new Random(100);

            List<int> mutant = chromosomes;

            int a = rand.Next(0, mutant.Count - 1);
            int b = rand.Next(0, mutant.Count - 1);

            int temp = mutant[a];
            mutant[a] = mutant[b];
            mutant[b] = temp;

            return mutant;
        }

        public static float Fitness(Dictionary<Tuple<int, int>, int> dict, List<int> s)
        {
            float dist = 0.0f;
            int prev = s[0];

            for(int i = 0; i < s.Count; i++) 
            {
                dist += dict[Tuple.Create(prev, i)];
                prev = i;
            }

            dist += dict[Tuple.Create(s[^1], s[0])];
            return dist;
        }

        public static List<int> Crossover(List<int> fromCity, List<int> toCity, int chunckSize)
        {
            Random random = new Random(100);

            List<int> newBreed = toCity;

            int fromStart = random.Next(0, fromCity.Count -  1 - chunckSize);
            int toStart = random.Next(0, newBreed.Count - 1 - chunckSize);

            for(int i = 0; i < chunckSize; i++)
            {
                int variationIndex = toCity.IndexOf(fromCity[i + fromStart]);
                int temp = newBreed[toStart + i];
                newBreed[toStart + i] = newBreed[variationIndex];
                newBreed[variationIndex] = temp;
            }

            return newBreed;
        }


        public static List<int> GeneticAlgorithm(
            Dictionary<Tuple<int, int>, int> tspDict,
            List<int> start,
            int populationSize,
            int generationCount,
            int mutationCount,
            int crossoverCount
            )
        {
            Random random = new Random(100);
            List<List<int>> population = new List<List<int>> { start };

            for(int p = 0; p < populationSize-1; p++)
            {
                population.Add(Mutate(start));
            }

            List<int> bestSolution = population.OrderBy(ch => Fitness(tspDict, ch)).First();
            float bestFitness = Fitness(tspDict, bestSolution);


            for(int g = 0; g < generationCount; g++)
            {
                for(int m = 0; m < mutationCount; m++)
                {
                    population.Add(Mutate(population[random.Next(0, population.Count - 1)]));
                }
            }

            population = population.OrderBy(ch => Fitness(tspDict, ch)).ToList();
            int midpoint = (int)((population.Count - 1) / 2);

            for(int c = 0; c < crossoverCount; c++)
            {
                int inferiorI = random.Next(midpoint, population.Count-1);
                int superiorI = random.Next(0, midpoint - 1);

                population.Add(Crossover(population[superiorI], population[inferiorI], 3));
            }

            population = population.OrderBy(ch => Fitness(tspDict, ch)).ToList();
            population = population.GetRange(0, populationSize);

            List<int> bestChromosome = population[0];
            float bestChromosomeFitness = Fitness(tspDict, bestSolution);

            if(bestChromosomeFitness < bestFitness)
            {
                bestFitness = bestChromosomeFitness;
                bestSolution = bestChromosome;
            }

            return bestSolution;
        }
    }
}
