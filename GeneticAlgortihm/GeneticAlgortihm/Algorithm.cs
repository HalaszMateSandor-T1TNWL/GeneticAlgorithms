using RandomDouble;
using SuperConvert.Extensions;
using System.Text.Json;


namespace GeneticAlgortihm
{
    internal class Algorithm
    {
        public enum Functions
        { 
            Rastrigin,
            Booth,
            Levi
        }


        public static List<Chromosome> GeneticAlgorithm(
                                int generationCount = 10,
                                int populationSize = 10,
                                int dimension = 10,
                                int recombinationCount = 2,
                                int mutationCount = 10,
                                int crossoverPointCount = 1,
                                float stepSize = 0.1f,
                                int function = (int)Algorithm.Functions.Rastrigin,
                                bool useDiversity = false
                               )
        {
            float bottom = 0.0f;
            float top = 0.0f;
            int crossPoints = 1;

            switch(function)
            {
                case (int)Algorithm.Functions.Rastrigin:
                    bottom = -5.12f;
                    top = 5.12f;
                    crossPoints = crossoverPointCount;
                    break;
                case (int)Algorithm.Functions.Booth:
                    bottom = -10;
                    top = 10;
                    dimension = 2;
                    break;
                case (int)Algorithm.Functions.Levi:
                    bottom = -10;
                    top = 10;
                    dimension = 2;
                    break;
                default:
                    bottom = 0.0f;
                    top = 10.0f;
                    dimension = 2;
                    break;
            }

            List<Chromosome> population = new List<Chromosome>();
            for (int i = 0; i < populationSize; i++)
            {
                Random random = new Random();
                population.Add(new Chromosome(
                    new List<float>(new float[dimension].Select(p => (float)RandDouble.DoubleRand(bottom, top)))
                        )
                    );
            }

            List<Chromosome> best = new List<Chromosome>();
            for (int i = 0; i < populationSize; i++)
            {
                Random random = new Random();
                best.Add(new Chromosome(
                    new List<float>(new float[dimension].Select(p => (float)(RandDouble.DoubleRand(bottom, top))))
                        )
                  );
            }
            foreach(Chromosome c in best)
            {
                c.CalcFitness(function);
            }
            Chromosome.CalcDiversity(best);

            for (int g = 0; g < generationCount; g++)
            {
                foreach (Chromosome c in population)
                {
                    c.CalcFitness(function);
                }
                Chromosome.CalcDiversity(population);

                for (int m = 0; m < mutationCount; m++)
                {
                    Random rand = new Random();

                    int candidate = rand.Next(1, population.Count - 1);

                    population[candidate] = Mutate(population[candidate], stepSize, function);
                }

                for (int r = 0; r < recombinationCount; r++)
                {
                    Random random = new Random();

                    int parentA = random.Next(population.Count - 1);
                    int parentB = random.Next(population.Count);

                    population[parentA] = Crossover(population[parentA], population[parentB], function, crossPoints);
                     
                    Chromosome chosen = population.Concat(best)
                                        .OrderBy(p => p.Fitness)
                                        .First();

                    if(!best.Contains(chosen))
                    {
                        best.Add(chosen);
                    }

                    population = Selection(population, populationSize, useDiversity);
                }

            }

            string json = JsonSerializer.Serialize(best);

            string mainName = Enum.GetName(typeof(Functions), function);
            string generationName = generationCount.ToString();
            string populationName = populationSize.ToString();
            string dimensionName = dimension.ToString();
            string stepSizeName = stepSize.ToString();
            string diversityName = useDiversity.ToString();

            string fileName = mainName + "_" + generationName + "_" + populationName + "_" + stepSizeName + "_" + dimensionName + "_" + diversityName;

            json.ToCsv(@"..\..\..\", fileName);

            return best;
        }

        private static Chromosome Mutate(Chromosome chromosome, float stepSize, int function)
        {
            Chromosome mutant = new Chromosome();
            mutant = chromosome;

            Random rand = new Random();
            int mutationIndex = rand.Next(0, chromosome.Value.Count);

            chromosome.Step(chromosome.Value, stepSize);
            float newValue = chromosome.Value[mutationIndex];

            mutant.Value[mutationIndex] = newValue;

            mutant.CalcFitness(function);

            if (mutant.Fitness < chromosome.Fitness) return mutant;
            else return chromosome;    
        }

        private static Chromosome Crossover(Chromosome parentA, Chromosome parentB, int function, int crossPointCount)
        {
            Random random = new Random();
            int crossoverPoint = 0;
            if (function == (int)Functions.Rastrigin)
            {
                for (int c = 0; c < crossPointCount; c++)
                {
                    crossoverPoint = random.Next(0, parentA.Value.Count);
                    Chromosome child = new Chromosome();
                    for (int i = 0; i < crossoverPoint; i++) child.Value.Add(parentA.Value[i]);
                    for (int i = crossoverPoint; i < parentB.Value.Count; i++) child.Value.Add(parentB.Value[i]);

                    child.CalcFitness(function);

                    if (child.Fitness < parentA.Fitness) return child;
                    else return parentA;
                }
            }
            else
            {
                crossoverPoint = random.Next(1, parentA.Value.Count);

                Chromosome child = new Chromosome();
                for (int i = 0; i < crossoverPoint; i++) child.Value.Add(parentA.Value[i]);
                for (int i = crossoverPoint; i < parentB.Value.Count; i++) child.Value.Add(parentB.Value[i]);

                child.CalcFitness(function);

                if (child.Fitness < parentA.Fitness) return child;
                else return parentA;
            }

            throw new Exception("Crossover Error >> Something went wrong");
        }

        private static List<Chromosome> Selection(List<Chromosome> population, int populationSize, bool useDiversity)
        {
            Random random = new Random();
            List<Chromosome> newPopulation = new List<Chromosome>();

            for (int i = 0; i < populationSize; i++)
            {
                Chromosome candidateA = population[random.Next(0, population.Count)];
                Chromosome candidateB = population[random.Next(0, population.Count)];
                if (useDiversity)
                {
                    if (candidateA.Fitness < candidateB.Fitness && candidateA.Diversity > candidateB.Diversity)
                        newPopulation.Add(candidateA);
                    else
                        newPopulation.Add(candidateB);
                }
                else
                {
                    if (candidateA.Fitness < candidateB.Fitness)
                        newPopulation.Add(candidateA);
                    else
                        newPopulation.Add(candidateB);
                }
            }
            
            return newPopulation;
        }
    }
}