using BenchmarkDotNet.Running;
using OrderProcessing;

Console.WriteLine("\n=== Payment Validator Benchmark ===\n");

BenchmarkRunner.Run<PaymentValidator>();