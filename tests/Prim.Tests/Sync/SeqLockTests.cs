using System;
using System.Reflection;
using System.Threading;
using FluentAssertions;
using Prim.Sync;
using Xunit;

namespace Prim.Tests.Sync;

public sealed class SeqLockTests
{
    private static readonly TimeSpan HandshakeTimeout = TimeSpan.FromSeconds(5);

    // The lock lives in a mutable class field: a readonly field or a by-value copy would lock a copy.
    private sealed class Holder
    {
        public SeqLock Lock;
    }

    [Fact]
    public void SeqLock_BeginRead_NoWriter_ReturnsEven()
    {
        var holder = new Holder();

        long sequence = holder.Lock.BeginRead();

        (sequence & 1).Should().Be(0);
    }

    [Fact]
    public void SeqLock_TryEndRead_NoWriteBetween_ReturnsTrue()
    {
        var holder = new Holder();

        long sequence = holder.Lock.BeginRead();

        holder.Lock.TryEndRead(sequence).Should().BeTrue();
    }

    [Fact]
    public void SeqLock_TryEndRead_WriteBetween_ReturnsFalse()
    {
        var holder = new Holder();

        long sequence = holder.Lock.BeginRead();
        holder.Lock.BeginWrite();
        holder.Lock.EndWrite();

        holder.Lock.TryEndRead(sequence).Should().BeFalse();
    }

    [Fact]
    public void SeqLock_BeginWrite_MakesSequenceOdd_EndWriteEven()
    {
        var holder = new Holder();
        long before = holder.Lock.BeginRead();
        using var started = new ManualResetEventSlim();
        using var done = new ManualResetEventSlim();
        long observed = -1;

        holder.Lock.BeginWrite();
        var reader = new Thread(() =>
        {
            started.Set();
            observed = holder.Lock.BeginRead();
            done.Set();
        }) { IsBackground = true };
        reader.Start();

        started.Wait(HandshakeTimeout).Should().BeTrue();
        done.Wait(TimeSpan.FromMilliseconds(100)).Should().BeFalse("BeginRead must wait while a write is in progress");
        holder.Lock.EndWrite();
        done.Wait(HandshakeTimeout).Should().BeTrue();

        // An early return would have seen before + 1 (odd); only the post-EndWrite value is accepted.
        observed.Should().Be(before + 2);
        (observed & 1).Should().Be(0);
    }

    [Fact]
    public void SeqLock_HasNoStaticFields()
    {
        typeof(SeqLock).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
            .Should().BeEmpty();
    }
}
