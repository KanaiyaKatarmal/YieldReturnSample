
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using Perfolizer.Horology;
using Perfolizer.Metrology;

namespace YieldReturnSample
{
    public class MinimalConfig : ManualConfig
    {
        public MinimalConfig()
        {
            // ====== Memory Diagnostics ======
            AddDiagnoser(MemoryDiagnoser.Default); // ← Uncommented and required

            // ====== Essential Columns ======
            AddColumn(TargetMethodColumn.Method);
            AddColumn(StatisticColumn.Mean);
            AddColumn(StatisticColumn.Error);
            AddColumn(StatisticColumn.StdDev);



            // ====== Display Settings ======
            AddLogger(ConsoleLogger.Default);
            AddExporter(MarkdownExporter.Console);

            SummaryStyle = new SummaryStyle(
                cultureInfo: System.Globalization.CultureInfo.InvariantCulture,
                printUnitsInHeader: true,
                printUnitsInContent: true,
                timeUnit: TimeUnit.Nanosecond,
                sizeUnit: SizeUnit.KB // ← Changed to KB for better readability
            );
        }
    }
}
