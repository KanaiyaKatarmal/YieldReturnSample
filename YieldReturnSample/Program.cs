// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;
using YieldReturnSample;

Console.WriteLine("Hello, World!");

var summary = BenchmarkRunner.Run<NumberBenchmarks>();