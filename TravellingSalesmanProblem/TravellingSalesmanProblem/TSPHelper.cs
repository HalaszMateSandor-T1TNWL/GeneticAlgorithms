using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSPHelper
{
    internal class TSPHelp
    {
        public static Dictionary<Tuple<int, int>, int> TSPTransformer(List<Tuple<int, int>> tsp)
        {
            Dictionary<Tuple<int, int>, int> tspDict =  new Dictionary<Tuple<int, int>, int>();

            for (int i = 0; i < tsp.Count; i++)
            {
                for (int j = 0; j < tsp.Count; j++)
                {
                    tspDict[Tuple.Create(i, j)] = Distance(tsp[i], tsp[j]);
                }
            }

            return tspDict;
        }

        private static int Distance(Tuple<int, int> tuple1, Tuple<int, int> tuple2)
        {
            int dx = Math.Abs(tuple1.Item2 - tuple1.Item1);
            int dy = Math.Abs(tuple2.Item2 - tuple2.Item2);

            return dx + dy;
        }
    }
}
