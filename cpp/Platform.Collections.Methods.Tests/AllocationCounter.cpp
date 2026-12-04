// Counts the bytes that the code of an executable allocates on the heap, like
// GC.GetAllocatedBytesForCurrentThread in the C# tests and the MemoryDiagnoser
// of BenchmarkDotNet in the C# benchmarks. The executable that includes this
// file (once) gets a global operator new that counts.
namespace Platform::Collections::Methods::Tests
{
    namespace
    {
        std::atomic<std::uint64_t> AllocatedBytes { 0 };
    }

    /// <summary>
    /// <para>Returns the total number of bytes allocated by operator new since the start of the process.</para>
    /// <para>Возвращает общее число байт, выделенных operator new с начала работы процесса.</para>
    /// </summary>
    std::uint64_t GetAllocatedBytes() noexcept { return AllocatedBytes.load(std::memory_order_relaxed); }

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

void* operator new(std::size_t size) { return Platform::Collections::Methods::Tests::AllocateCounted(size); }

void* operator new[](std::size_t size) { return Platform::Collections::Methods::Tests::AllocateCounted(size); }

// The standard library also allocates with the nothrow forms (std::stable_sort
// in GoogleTest does), and frees that memory with the operator delete below,
// so they have to come from malloc too or AddressSanitizer reports a mismatch.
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

void* operator new[](std::size_t size, const std::nothrow_t& tag) noexcept { return operator new(size, tag); }

void operator delete(void* memory) noexcept { std::free(memory); }

void operator delete[](void* memory) noexcept { std::free(memory); }

void operator delete(void* memory, std::size_t) noexcept { std::free(memory); }

void operator delete[](void* memory, std::size_t) noexcept { std::free(memory); }

void operator delete(void* memory, const std::nothrow_t&) noexcept { std::free(memory); }

void operator delete[](void* memory, const std::nothrow_t&) noexcept { std::free(memory); }
