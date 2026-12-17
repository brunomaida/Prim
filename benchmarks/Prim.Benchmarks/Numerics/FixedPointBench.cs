using BenchmarkDotNet.Attributes;
using Prim.Numerics;

namespace Prim.Benchmarks.Numerics;

/// <summary>Record only: <c>FixedPoint</c> multiply and divide on the 64-bit and <c>Int128</c> paths; 0 B/op.</summary>
[MemoryDiagnoser]
public class FixedPointBench
{
    private const int Ops = 1024;

    // Instance fields, scale included, so the JIT cannot fold the operands or the divisor.
    private long _scale = FixedPoint.Scale8;
    private long _mulFastA = 150_000_000;           // 1.5
    private long _mulFastB = 250_000_000;           // 2.5
    private long _mulWideA = 5_000_000_000_000;     // 50,000
    private long _mulWideB = 2_000_000_000_000;     // 20,000
    private long _divFastA = 150_000_000;           // 1.5
    private long _divWideA = 100_000_000_000_000;   // 1,000,000
    private long _divB = 300_000_000;               // 3

    // Each loop adds i to one operand, so the call is not loop-invariant and cannot be hoisted.
    [Benchmark(OperationsPerInvoke = Ops)]
    public long Multiply_FastPath()
    {
        long a = _mulFastA, b = _mulFastB, scale = _scale, acc = 0;
        for (int i = 0; i < Ops; i++)
            acc ^= FixedPoint.Multiply(a + i, b, scale);
        return acc;
    }

    [Benchmark(OperationsPerInvoke = Ops)]
    public long Multiply_Int128Path()
    {
        long a = _mulWideA, b = _mulWideB, scale = _scale, acc = 0;
        for (int i = 0; i < Ops; i++)
            acc ^= FixedPoint.Multiply(a + i, b, scale);
        return acc;
    }

    [Benchmark(OperationsPerInvoke = Ops)]
    public long Divide_FastPath()
    {
        long a = _divFastA, b = _divB, scale = _scale, acc = 0;
        for (int i = 0; i < Ops; i++)
            acc ^= FixedPoint.Divide(a + i, b, scale);
        return acc;
    }

    [Benchmark(OperationsPerInvoke = Ops)]
    public long Divide_Int128Path()
    {
        long a = _divWideA, b = _divB, scale = _scale, acc = 0;
        for (int i = 0; i < Ops; i++)
            acc ^= FixedPoint.Divide(a + i, b, scale);
        return acc;
    }
}
