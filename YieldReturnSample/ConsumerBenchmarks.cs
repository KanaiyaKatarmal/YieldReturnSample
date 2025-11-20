using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;

namespace YieldReturnSample
{

    public class ConsumerBenchmarks
    {

       

        public IEnumerable<int> GetEvenUsingListNumbers(int number)
        {
            List<int> evenNumbers = new();

            for (int i = 0; i <= number; i += 2)
            {
                evenNumbers.Add(i);
            }

            return evenNumbers;
        }

        public IEnumerable<int> GetEvenUsingYieldNumbers(int number)
        {
            for (int i = 0; i <= number; i += 2)
            {
                yield return i;
            }
        }

        
    }
}
