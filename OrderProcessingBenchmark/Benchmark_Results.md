// * Summary *

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10248)
Snapdragon X 10-core X1P64100 3.40 GHz (Max: 3.42GHz), 1 CPU, 10 logical and 10 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a


| Method                  | payment              | Mean       | Error     | StdDev    | Ratio | Gen0   | Allocated | Alloc Ratio |
|------------------------ |--------------------- |-----------:|----------:|----------:|------:|-------:|----------:|------------:|
| ValidatePayment         | Order(...)yment [35] |  2.3746 ns | 0.0246 ns | 0.0205 ns |  1.49 |      - |         - |          NA |
| ValidatePaymentBaseline | Order(...)yment [35] |  1.5927 ns | 0.0081 ns | 0.0076 ns |  1.00 |      - |         - |          NA |
|                         |                      |            |           |           |       |        |           |             |
| ValidatePayment         | Order(...)yment [27] | 54.0955 ns | 0.1635 ns | 0.1450 ns |  1.11 | 0.0268 |     112 B |        1.75 |
| ValidatePayment         | Order(...)yment [27] | 54.8438 ns | 0.1002 ns | 0.0888 ns |  1.13 | 0.0153 |      64 B |        1.00 |
| ValidatePaymentBaseline | Order(...)yment [27] | 48.5303 ns | 0.0963 ns | 0.0853 ns |  1.00 | 0.0153 |      64 B |        1.00 |
| ValidatePaymentBaseline | Order(...)yment [27] | 55.1936 ns | 0.4519 ns | 0.3774 ns |  1.14 | 0.0268 |     112 B |        1.75 |
|                         |                      |            |           |           |       |        |           |             |
| ValidatePayment         | Order(...)yment [33] |  4.4797 ns | 0.0189 ns | 0.0177 ns |  1.90 |      - |         - |          NA |
| ValidatePayment         | Order(...)yment [33] |  4.4436 ns | 0.0039 ns | 0.0035 ns |  1.88 |      - |         - |          NA |
| ValidatePaymentBaseline | Order(...)yment [33] |  2.3578 ns | 0.0154 ns | 0.0144 ns |  1.00 |      - |         - |          NA |
| ValidatePaymentBaseline | Order(...)yment [33] |  2.3548 ns | 0.0136 ns | 0.0128 ns |  1.00 |      - |         - |          NA |
|                         |                      |            |           |           |       |        |           |             |
| ValidatePayment         | Order(...)yment [32] |  1.1822 ns | 0.0057 ns | 0.0050 ns |  0.18 |      - |         - |          NA |
| ValidatePayment         | Order(...)yment [32] |  4.7460 ns | 0.0079 ns | 0.0070 ns |  0.71 |      - |         - |          NA |
| ValidatePaymentBaseline | Order(...)yment [32] |  6.6382 ns | 0.0249 ns | 0.0233 ns |  1.00 |      - |         - |          NA |
| ValidatePaymentBaseline | Order(...)yment [32] |  0.8555 ns | 0.0043 ns | 0.0034 ns |  0.13 |      - |         - |          NA |
|                         |                      |            |           |           |       |        |           |             |
| ValidatePayment         | Order(...)yment [29] |  2.0837 ns | 0.0121 ns | 0.0107 ns |  1.01 |      - |         - |          NA |
| ValidatePayment         | Order(...)yment [29] |  2.6633 ns | 0.0176 ns | 0.0164 ns |  1.29 |      - |         - |          NA |
| ValidatePaymentBaseline | Order(...)yment [29] |  2.0644 ns | 0.0086 ns | 0.0076 ns |  1.00 |      - |         - |          NA |
| ValidatePaymentBaseline | Order(...)yment [29] |  1.7755 ns | 0.0156 ns | 0.0138 ns |  0.86 |      - |         - |          NA |

// * Hints *
Outliers
  PaymentValidator.ValidatePayment: Default         -> 2 outliers were removed (5.46 ns, 5.47 ns)
  PaymentValidator.ValidatePayment: Default         -> 1 outlier  was  removed (57.51 ns)
  PaymentValidator.ValidatePayment: Default         -> 1 outlier  was  removed, 2 outliers were detected (57.59 ns, 58.01 ns)
  PaymentValidator.ValidatePaymentBaseline: Default -> 1 outlier  was  removed (51.93 ns)
  PaymentValidator.ValidatePaymentBaseline: Default -> 2 outliers were removed (59.11 ns, 60.06 ns)
  PaymentValidator.ValidatePayment: Default         -> 1 outlier  was  removed (7.45 ns)
  PaymentValidator.ValidatePayment: Default         -> 1 outlier  was  removed (4.20 ns)
  PaymentValidator.ValidatePayment: Default         -> 1 outlier  was  removed (7.79 ns)
  PaymentValidator.ValidatePaymentBaseline: Default -> 3 outliers were removed (3.88 ns..3.88 ns)
  PaymentValidator.ValidatePayment: Default         -> 1 outlier  was  removed (5.11 ns)
  PaymentValidator.ValidatePaymentBaseline: Default -> 1 outlier  was  removed (5.13 ns)
  PaymentValidator.ValidatePaymentBaseline: Default -> 1 outlier  was  removed (4.91 ns)

// * Legends *
  payment     : Value of the 'payment' parameter
  Mean        : Arithmetic mean of all measurements
  Error       : Half of 99.9% confidence interval
  StdDev      : Standard deviation of all measurements
  Ratio       : Mean of the ratio distribution ([Current]/[Baseline])
  Gen0        : GC Generation 0 collects per 1000 operations
  Allocated   : Allocated memory per single operation (managed only, inclusive, 1KB = 1024B)
  Alloc Ratio : Allocated memory ratio distribution ([Current]/[Baseline])
  1 ns        : 1 Nanosecond (0.000000001 sec)

// * Diagnostic Output - MemoryDiagnoser *


// ***** BenchmarkRunner: End *****
Run time: 00:07:25 (445.47 sec), executed benchmarks: 18

Global total time: 00:07:33 (453.61 sec), executed benchmarks: 18




| Payment Method | Pattern Matching (ns) | Traditional (ns) | Result |
|---|---:|---:|---|
| Bank Transfer | 2.37 | 1.59 | Traditional faster |
| Cash | 54.10–54.84 | 48.53–55.19 | Inconclusive |
| Credit Card | 4.44–4.48 | 2.35–2.36 | Traditional faster |
| Debit Card | 1.18–4.75 | 0.86–6.64 | Inconclusive |
| PayPal | 2.08–2.66 | 1.78–2.06 | Traditional slightly faster |