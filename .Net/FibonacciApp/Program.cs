using Fibonacci.Calculators;
using System.Diagnostics;
using System.Numerics;

UInt128 index = 50_000;

Console.WriteLine($"Get Fibonacci {index}th term start...");

Stopwatch watcher = new();
watcher.Start();
BigInteger result = MatrixFibonacciCalulator.GetValue(index);
watcher.Stop();

Console.WriteLine($"Fibonacci Matrix {index}th");
Console.WriteLine($"Result : {result}");

if (watcher.ElapsedMilliseconds > 10000)
    Console.WriteLine($"Elapsed time {((double)watcher.ElapsedMilliseconds / 1000)} s");
else
    Console.WriteLine($"Elapsed time {watcher.ElapsedMilliseconds} ms");
