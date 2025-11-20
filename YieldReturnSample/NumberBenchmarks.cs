using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Engines;
using BenchmarkDotNet.Order;
using YieldReturnSample;

namespace YieldReturnSample
{

    [HideColumns(Column.Median, Column.Ratio, Column.RatioSD, Column.Gen0, Column.AllocRatio)]
    [MemoryDiagnoser] 
    public class NumberBenchmarks
    {
        private readonly Consumer consumer = new();
        private ConsumerBenchmarks consumerBenchmarks;
        int number = 10000;
        [GlobalSetup]
        public void Setup()
        {
            // Initialize list with 10,000 sample user IDs
            consumerBenchmarks = new ConsumerBenchmarks();
        }

        [Benchmark(Baseline = true)]
        public void GetEvenUsingListNumbers()
        {
            

             consumerBenchmarks.GetEvenUsingListNumbers(number).Consume(consumer);
        }

        [Benchmark]
        public void GetEvenUsingYieldNumbers()
        {
             consumerBenchmarks.GetEvenUsingYieldNumbers(number).Consume(consumer);
        }

        
    }
}
