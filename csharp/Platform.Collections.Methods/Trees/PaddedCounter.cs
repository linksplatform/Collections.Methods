using System.Runtime.InteropServices;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// A counter that occupies its own cache line (with a cache line of padding on both sides),
    /// so threads that update different counters of an array do not contend (no false sharing).
    /// It is a record struct, so its equality compares the values without reflection.
    /// </para>
    /// <para></para>
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 2 * CacheLineSize)]
    internal record struct PaddedCounter
    {
        private const int CacheLineSize = 64;

        /// <summary>
        /// <para>The value of the counter.</para>
        /// <para></para>
        /// </summary>
        [FieldOffset(CacheLineSize)]
        public int Value;
    }
}
