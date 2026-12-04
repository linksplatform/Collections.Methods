// Counts the bytes that the code of an executable allocates on the heap, like
// GC.GetAllocatedBytesForCurrentThread in the C# tests and the MemoryDiagnoser
// of BenchmarkDotNet in the C# benchmarks. The executable that includes this
// file (once) gets a global operator new that counts.
namespace Platform::Collections::Methods::Tests
{
    namespace
    {
        /// <summary>
        /// <para>The total number of bytes requested from the counting operator new since the start of the process.</para>
        /// <para>Общее число байт, запрошенных у считающего operator new с начала работы процесса.</para>
        /// </summary>
        std::atomic<std::uint64_t> AllocatedBytes { 0 };
    }

    /// <summary>
    /// <para>Returns the total number of bytes allocated by operator new since the start of the process.</para>
    /// <para>Возвращает общее число байт, выделенных operator new с начала работы процесса.</para>
    /// </summary>
    /// <returns>
    /// <para>The number of bytes allocated so far.</para>
    /// <para>Число байт, выделенных к этому моменту.</para>
    /// </returns>
    std::uint64_t GetAllocatedBytes() noexcept { return AllocatedBytes.load(std::memory_order_relaxed); }

    /// <summary>
    /// <para>Adds the size to AllocatedBytes and allocates the memory with std::malloc.</para>
    /// <para>Добавляет размер к AllocatedBytes и выделяет память через std::malloc.</para>
    /// </summary>
    /// <param name="size">
    /// <para>The number of bytes to allocate; 0 allocates 1 byte.</para>
    /// <para>Число выделяемых байт; при 0 выделяется 1 байт.</para>
    /// </param>
    /// <returns>
    /// <para>The allocated memory.</para>
    /// <para>Выделенная память.</para>
    /// </returns>
    /// <exception cref="std::bad_alloc">
    /// <para>The memory cannot be allocated.</para>
    /// <para>Память не может быть выделена.</para>
    /// </exception>
    void* AllocateCounted(std::size_t size)
    {
        AllocatedBytes.fetch_add(size, std::memory_order_relaxed);
        if (auto memory = std::malloc(size == 0 ? 1 : size))
        {
            return memory;
        }
        throw std::bad_alloc();
    }
}

/// <summary>
/// <para>Allocates memory for an object and counts its bytes.</para>
/// <para>Выделяет память для объекта и учитывает её байты.</para>
/// </summary>
/// <param name="size">
/// <para>The number of bytes to allocate.</para>
/// <para>Число выделяемых байт.</para>
/// </param>
/// <returns>
/// <para>The allocated memory.</para>
/// <para>Выделенная память.</para>
/// </returns>
/// <exception cref="std::bad_alloc">
/// <para>The memory cannot be allocated.</para>
/// <para>Память не может быть выделена.</para>
/// </exception>
void* operator new(std::size_t size) { return Platform::Collections::Methods::Tests::AllocateCounted(size); }

/// <summary>
/// <para>Allocates memory for an array and counts its bytes.</para>
/// <para>Выделяет память для массива и учитывает её байты.</para>
/// </summary>
/// <param name="size">
/// <para>The number of bytes to allocate.</para>
/// <para>Число выделяемых байт.</para>
/// </param>
/// <returns>
/// <para>The allocated memory.</para>
/// <para>Выделенная память.</para>
/// </returns>
/// <exception cref="std::bad_alloc">
/// <para>The memory cannot be allocated.</para>
/// <para>Память не может быть выделена.</para>
/// </exception>
void* operator new[](std::size_t size) { return Platform::Collections::Methods::Tests::AllocateCounted(size); }

/// <summary>
/// <para>Allocates memory for an object and counts its bytes without throwing.</para>
/// <para>Выделяет память для объекта и учитывает её байты, не выбрасывая исключений.</para>
/// </summary>
/// <remarks>
/// <para>The standard library also allocates with the nothrow forms (std::stable_sort in GoogleTest does), and frees that memory with the operator delete below, so they have to come from malloc too or AddressSanitizer reports a mismatch.</para>
/// <para>Стандартная библиотека тоже выделяет память формами nothrow (так делает std::stable_sort в GoogleTest) и освобождает эту память operator delete ниже, поэтому они тоже должны брать память из malloc, иначе AddressSanitizer сообщит о несоответствии.</para>
/// </remarks>
/// <param name="size">
/// <para>The number of bytes to allocate.</para>
/// <para>Число выделяемых байт.</para>
/// </param>
/// <param name="tag">
/// <para>The std::nothrow tag.</para>
/// <para>Тег std::nothrow.</para>
/// </param>
/// <returns>
/// <para>The allocated memory, or nullptr if it cannot be allocated.</para>
/// <para>Выделенная память или nullptr, если её не удаётся выделить.</para>
/// </returns>
void* operator new(std::size_t size, const std::nothrow_t&) noexcept
{
    try
    {
        return Platform::Collections::Methods::Tests::AllocateCounted(size);
    }
    catch (const std::bad_alloc&)
    {
        return nullptr;
    }
}

/// <summary>
/// <para>Allocates memory for an array and counts its bytes without throwing.</para>
/// <para>Выделяет память для массива и учитывает её байты, не выбрасывая исключений.</para>
/// </summary>
/// <param name="size">
/// <para>The number of bytes to allocate.</para>
/// <para>Число выделяемых байт.</para>
/// </param>
/// <param name="tag">
/// <para>The std::nothrow tag.</para>
/// <para>Тег std::nothrow.</para>
/// </param>
/// <returns>
/// <para>The allocated memory, or nullptr if it cannot be allocated.</para>
/// <para>Выделенная память или nullptr, если её не удаётся выделить.</para>
/// </returns>
void* operator new[](std::size_t size, const std::nothrow_t& tag) noexcept { return operator new(size, tag); }

/// <summary>
/// <para>Frees the memory of an object with std::free.</para>
/// <para>Освобождает память объекта через std::free.</para>
/// </summary>
/// <param name="memory">
/// <para>The memory to free, or nullptr.</para>
/// <para>Освобождаемая память или nullptr.</para>
/// </param>
void operator delete(void* memory) noexcept { std::free(memory); }

/// <summary>
/// <para>Frees the memory of an array with std::free.</para>
/// <para>Освобождает память массива через std::free.</para>
/// </summary>
/// <param name="memory">
/// <para>The memory to free, or nullptr.</para>
/// <para>Освобождаемая память или nullptr.</para>
/// </param>
void operator delete[](void* memory) noexcept { std::free(memory); }

/// <summary>
/// <para>Frees the memory of an object of a known size with std::free.</para>
/// <para>Освобождает память объекта известного размера через std::free.</para>
/// </summary>
/// <param name="memory">
/// <para>The memory to free, or nullptr.</para>
/// <para>Освобождаемая память или nullptr.</para>
/// </param>
void operator delete(void* memory, std::size_t) noexcept { std::free(memory); }

/// <summary>
/// <para>Frees the memory of an array of a known size with std::free.</para>
/// <para>Освобождает память массива известного размера через std::free.</para>
/// </summary>
/// <param name="memory">
/// <para>The memory to free, or nullptr.</para>
/// <para>Освобождаемая память или nullptr.</para>
/// </param>
void operator delete[](void* memory, std::size_t) noexcept { std::free(memory); }

/// <summary>
/// <para>Frees the memory of an object allocated by the nothrow operator new with std::free.</para>
/// <para>Освобождает память объекта, выделенную формой nothrow operator new через std::free.</para>
/// </summary>
/// <param name="memory">
/// <para>The memory to free, or nullptr.</para>
/// <para>Освобождаемая память или nullptr.</para>
/// </param>
void operator delete(void* memory, const std::nothrow_t&) noexcept { std::free(memory); }

/// <summary>
/// <para>Frees the memory of an array allocated by the nothrow operator new[] with std::free.</para>
/// <para>Освобождает память массива, выделенную формой nothrow operator new[] через std::free.</para>
/// </summary>
/// <param name="memory">
/// <para>The memory to free, or nullptr.</para>
/// <para>Освобождаемая память или nullptr.</para>
/// </param>
void operator delete[](void* memory, const std::nothrow_t&) noexcept { std::free(memory); }
