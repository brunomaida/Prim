using BenchmarkDotNet.Attributes;
using Prim.Text;

namespace Prim.Benchmarks.Text;

/// <summary>
/// Spec § 5.5 budget: <see cref="FixedString16.Length"/> ≤ 3 ns, 0 B/op. Each op reads a different array
/// element, so the JIT cannot hoist the call out of the loop.
/// </summary>
[MemoryDiagnoser]
public class FixedStringBench
{
    private const int SubNsOps = 1024; // short ops loop per invoke so the timer resolves them
    private const int Mask = 63;       // 64 elements: at most 4 KB per array, stays in L1

    private FixedString16[] _values16 = null!;
    private FixedString16[] _others16 = null!;
    private FixedString32[] _values32 = null!;

    [Params(0, 8, 16)]
    public int Chars;

    [GlobalSetup]
    public void GlobalSetup()
    {
        string text = new('A', Chars);
        _values16 = new FixedString16[Mask + 1];
        _others16 = new FixedString16[Mask + 1];
        _values32 = new FixedString32[Mask + 1];
        for (int i = 0; i <= Mask; i++)
        {
            _values16[i].Write(text);
            _others16[i].Write(text);
            _values32[i].Write(text);
        }
    }

    [Benchmark(OperationsPerInvoke = SubNsOps)]
    public int Length16()
    {
        FixedString16[] values = _values16;
        int sum = 0;
        for (int i = 0; i < SubNsOps; i++)
            sum += values[i & Mask].Length;
        return sum;
    }

    /// <summary>Record only.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps)]
    public int Length32()
    {
        FixedString32[] values = _values32;
        int sum = 0;
        for (int i = 0; i < SubNsOps; i++)
            sum += values[i & Mask].Length;
        return sum;
    }

    /// <summary>Equal contents, so every compare reads all 32 bytes. Record only.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps)]
    public int Equals16()
    {
        FixedString16[] values = _values16;
        FixedString16[] others = _others16;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (values[i & Mask].Equals(others[i & Mask])) hits++;
        return hits;
    }
}
