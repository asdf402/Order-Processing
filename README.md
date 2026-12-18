# Order Processing – Pattern Matching and Benchmarking

A C# learning project focused on refactoring an existing console application using modern pattern matching features and comparing their performance with traditional approaches.

## Pattern Matching Exercise

The console application demonstrates pattern matching through four examples:

- **Order processing:** Classifies orders and calculates fees for standard, express, bulk, international and super-fast orders.
- **Shape calculator:** Calculates and classifies the areas of geometric shapes.
- **Payment validation:** Applies payment-specific validation rules, including an additional Apple Pay example type.
- **Message handling:** Classifies text, images, videos, audio and files based on their properties.

The refactoring replaces repetitive type checks, explicit casts and conditional chains with switch expressions, type patterns, property patterns, relational patterns, logical patterns and list patterns. It also uses tuples and collection expressions.

## Performance Benchmark

The separate benchmark project uses **BenchmarkDotNet** to compare the pattern-matching payment validator with the traditional `if-else` implementation. It measures execution time and memory allocations across nine sample payments, including valid and invalid inputs.

The recorded results show that the traditional approach was faster in several scenarios, while other results were inconclusive. The absolute differences are small. Pattern matching is primarily used here to improve readability and maintainability, not to guarantee better performance.

The comparison covers the original payment types; Apple Pay is not included in the benchmark samples. The benchmarks measure performance rather than verify functional equivalence.

See [Benchmark Results](OrderProcessingBenchmark/Benchmark_Results.md) for the recorded measurements and [Discussion Questions](PatternMatchingExercise/Discussion-Questions.txt) for the evaluation of the refactoring.

## Running the Projects

Requires the .NET 10 SDK. Run the following commands from the repository root.

### Console application

```bash
dotnet run --project PatternMatchingExercise/OrderProcessing.csproj
```

The application automatically processes the built-in sample data and prints the results.

### Performance benchmark

```bash
dotnet run --project OrderProcessingBenchmark/OrderProcessingBenchmark.csproj -c Release
```

BenchmarkDotNet performs multiple measurements and produces a summary. The full benchmark may take several minutes; results depend on the runtime and hardware.
