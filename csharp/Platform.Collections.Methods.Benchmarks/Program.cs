using BenchmarkDotNet.Running;

namespace Platform.Collections.Methods.Benchmarks
{
    /// <summary>
    /// <para>The entry point of the benchmark application.</para>
    /// <para>Точка входа приложения тестов производительности.</para>
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// <para>Runs the benchmarks of this assembly that BenchmarkDotNet selects from the command line arguments, or asks which ones to run when no filter is given.</para>
        /// <para>Запускает тесты производительности этой сборки, которые BenchmarkDotNet выбирает по аргументам командной строки, или спрашивает, какие из них запустить, если фильтр не задан.</para>
        /// </summary>
        /// <param name="args">
        /// <para>The BenchmarkDotNet command line arguments, for example <c>--filter *TreeBenchmarks*</c>.</para>
        /// <para>Аргументы командной строки BenchmarkDotNet, например <c>--filter *TreeBenchmarks*</c>.</para>
        /// </param>
        public static void Main(string[] args) => BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
    }
}
