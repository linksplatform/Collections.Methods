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
    /// <para>
    /// Предоставляет атомарные операции над элементами — обобщёнными беззнаковыми числами.
    /// 32- и 64-битные элементы используют аппаратные атомарные инструкции (<see cref="Interlocked"/> и <see cref="Volatile"/>),
    /// элементы любого другого размера используют вместо них глобальную блокировку (это корректно, но не lock-free).
    /// </para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the elements.</para>
    /// <para>Беззнаковый целочисленный тип элементов.</para>
    /// </typeparam>
    internal static class AtomicElement<TElement> where TElement : IUnsignedNumber<TElement>
    {
        /// <summary>
        /// <para>Gets a value indicating whether the operations are lock-free for <typeparamref name="TElement"/>.</para>
        /// <para>Возвращает значение, указывающее, являются ли операции lock-free для <typeparamref name="TElement"/>.</para>
        /// </summary>
        /// <value>
        /// <para>True for 32- and 64-bit elements; false for elements that use the fallback lock.</para>
        /// <para>True для 32- и 64-битных элементов; false для элементов, которые используют резервную блокировку.</para>
        /// </value>
        public static bool IsLockFree => Unsafe.SizeOf<TElement>() == sizeof(uint) || Unsafe.SizeOf<TElement>() == sizeof(ulong);

        /// <summary>
        /// <para>Reads the value of the location with acquire semantics.</para>
        /// <para>Читает значение ячейки с семантикой захвата (acquire).</para>
        /// </summary>
        /// <param name="location">
        /// <para>The location to read.</para>
        /// <para>Читаемая ячейка.</para>
        /// </param>
        /// <returns>
        /// <para>The value of the location.</para>
        /// <para>Значение ячейки.</para>
        /// </returns>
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
            lock (AtomicElementFallbackLock.Instance)
            {
                return location;
            }
        }

        /// <summary>
        /// <para>Atomically replaces the value of the location with <paramref name="value"/> if it is equal to <paramref name="comparand"/>.</para>
        /// <para>Атомарно заменяет значение ячейки на <paramref name="value"/>, если оно равно <paramref name="comparand"/>.</para>
        /// </summary>
        /// <param name="location">
        /// <para>The location to replace the value of.</para>
        /// <para>Ячейка, значение которой заменяется.</para>
        /// </param>
        /// <param name="value">
        /// <para>The new value of the location.</para>
        /// <para>Новое значение ячейки.</para>
        /// </param>
        /// <param name="comparand">
        /// <para>The value the location must have to be replaced.</para>
        /// <para>Значение, которое должно быть в ячейке, чтобы его заменить.</para>
        /// </param>
        /// <returns>
        /// <para>The original value of the location; the replacement happened if it is equal to <paramref name="comparand"/>.</para>
        /// <para>Исходное значение ячейки; замена произошла, если оно равно <paramref name="comparand"/>.</para>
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
            lock (AtomicElementFallbackLock.Instance)
            {
                var original = location;
                if (original == comparand)
                {
                    location = value;
                }
                return original;
            }
        }
    }

    /// <summary>
    /// <para>
    /// The lock of the <see cref="AtomicElement{TElement}"/> fallback. It is declared outside of the generic class,
    /// so a single lock is shared by all the element types.
    /// </para>
    /// <para>
    /// Блокировка резервного пути <see cref="AtomicElement{TElement}"/>. Она объявлена вне обобщённого класса,
    /// поэтому одна блокировка общая для всех типов элементов.
    /// </para>
    /// </summary>
    internal static class AtomicElementFallbackLock
    {
        /// <summary>
        /// <para>The object that the fallback operations lock.</para>
        /// <para>Объект, который блокируют резервные операции.</para>
        /// </summary>
        internal static readonly object Instance = new();
    }
}
