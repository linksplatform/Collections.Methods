using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Provides atomic operations over generic unsigned number elements.
    /// 32-bit and 64-bit elements use hardware atomic instructions (<see cref="Interlocked"/> and <see cref="Volatile"/>),
    /// elements of any other size fall back to a global lock (correct, but not lock-free).
    /// </para>
    /// <para></para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The element type.</para>
    /// <para></para>
    /// </typeparam>
    internal static class AtomicElement<TElement> where TElement : IUnsignedNumber<TElement>
    {
        private static readonly object _fallbackLock = new();

        /// <summary>
        /// <para>Gets a value indicating whether the operations are lock-free for <typeparamref name="TElement"/>.</para>
        /// <para></para>
        /// </summary>
        public static bool IsLockFree => Unsafe.SizeOf<TElement>() == sizeof(uint) || Unsafe.SizeOf<TElement>() == sizeof(ulong);

        /// <summary>
        /// <para>Reads the value of the location with acquire semantics.</para>
        /// <para></para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement Read(ref TElement location)
        {
            if (Unsafe.SizeOf<TElement>() == sizeof(uint))
            {
                var value = Volatile.Read(ref Unsafe.As<TElement, uint>(ref location));
                return Unsafe.As<uint, TElement>(ref value);
            }
            if (Unsafe.SizeOf<TElement>() == sizeof(ulong))
            {
                var value = Volatile.Read(ref Unsafe.As<TElement, ulong>(ref location));
                return Unsafe.As<ulong, TElement>(ref value);
            }
            lock (_fallbackLock)
            {
                return location;
            }
        }

        /// <summary>
        /// <para>Atomically replaces the value of the location with <paramref name="value"/> if it is equal to <paramref name="comparand"/>.</para>
        /// <para></para>
        /// </summary>
        /// <returns>
        /// <para>The original value of the location.</para>
        /// <para></para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TElement CompareExchange(ref TElement location, TElement value, TElement comparand)
        {
            if (Unsafe.SizeOf<TElement>() == sizeof(uint))
            {
                var original = Interlocked.CompareExchange(ref Unsafe.As<TElement, uint>(ref location), Unsafe.As<TElement, uint>(ref value), Unsafe.As<TElement, uint>(ref comparand));
                return Unsafe.As<uint, TElement>(ref original);
            }
            if (Unsafe.SizeOf<TElement>() == sizeof(ulong))
            {
                var original = Interlocked.CompareExchange(ref Unsafe.As<TElement, ulong>(ref location), Unsafe.As<TElement, ulong>(ref value), Unsafe.As<TElement, ulong>(ref comparand));
                return Unsafe.As<ulong, TElement>(ref original);
            }
            lock (_fallbackLock)
            {
                var original = location;
                if (original == comparand)
                {
                    location = value;
                }
                return original;
            }
        }

        /// <summary>
        /// <para>Atomically increments the value of the location by one.</para>
        /// <para></para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Increment(ref TElement location)
        {
            if (Unsafe.SizeOf<TElement>() == sizeof(uint))
            {
                Interlocked.Increment(ref Unsafe.As<TElement, uint>(ref location));
                return;
            }
            if (Unsafe.SizeOf<TElement>() == sizeof(ulong))
            {
                Interlocked.Increment(ref Unsafe.As<TElement, ulong>(ref location));
                return;
            }
            lock (_fallbackLock)
            {
                location = location + TElement.One;
            }
        }

        /// <summary>
        /// <para>Atomically decrements the value of the location by one.</para>
        /// <para></para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Decrement(ref TElement location)
        {
            if (Unsafe.SizeOf<TElement>() == sizeof(uint))
            {
                Interlocked.Decrement(ref Unsafe.As<TElement, uint>(ref location));
                return;
            }
            if (Unsafe.SizeOf<TElement>() == sizeof(ulong))
            {
                Interlocked.Decrement(ref Unsafe.As<TElement, ulong>(ref location));
                return;
            }
            lock (_fallbackLock)
            {
                location = location - TElement.One;
            }
        }
    }
}
