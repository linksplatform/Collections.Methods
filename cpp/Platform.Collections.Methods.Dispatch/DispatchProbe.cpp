// Compiled by check-dispatch.sh twice, with DISPATCH_DYNAMIC 0 and 1, to count the
// indirect (virtual) calls that the compiler emits for every tree and list operation.
// Each operation is an exported function, so that it is compiled on its own and can
// be found in the disassembly by its name.
//
// A dynamic operation reaches most of its work through its virtual calls, whose
// targets the compiler emits only with the virtual table, and only a constructor
// needs that table. So every structure also has an exported "<Structure>Vtable"
// function that constructs it: check-dispatch.sh finds the virtual tables of the
// structure through it and follows each virtual call of an operation to the
// function in the called slot. In the static build these functions construct
// storages without virtual tables.
#include <cstddef>
#include <cstdint>
#include <new>
#include <Platform.Collections.Methods.h>
#include "../Platform.Collections.Methods.Tests/Trees.h"

namespace Probe
{
    using namespace Platform::Collections::Methods::Tests;

    constexpr std::size_t N = 1024;

#if DISPATCH_DYNAMIC
    using SBT = DynamicSizeBalancedTree<N, std::uint32_t>;
    using RSBT = DynamicRecursionlessSizeBalancedTree<N, std::uint32_t>;
    using AVL = DynamicSizedAndThreadedAVLBalancedTree<N, std::uint32_t>;
    using ACL = DynamicAbsoluteCircularDoublyLinkedList<N>;
    using AOL = DynamicAbsoluteOpenDoublyLinkedList<N>;
    using RCL = DynamicRelativeCircularDoublyLinkedList<N, 1>;
    using ROL = DynamicRelativeOpenDoublyLinkedList<N, 1>;
#else
    using SBT = SizeBalancedTree<N, std::uint32_t>;
    using RSBT = RecursionlessSizeBalancedTree<N, std::uint32_t>;
    using AVL = SizedAndThreadedAVLBalancedTree<N, std::uint32_t>;
    using ACL = AbsoluteCircularDoublyLinkedList<N>;
    using AOL = AbsoluteOpenDoublyLinkedList<N>;
    using RCL = RelativeCircularDoublyLinkedList<N, 1>;
    using ROL = RelativeOpenDoublyLinkedList<N, 1>;
#endif
}

extern "C"
{
    void SizeBalancedTreeAttach(Probe::SBT* tree, std::uint32_t node) { tree->Attach(&tree->Root, node); }
    void SizeBalancedTreeDetach(Probe::SBT* tree, std::uint32_t node) { tree->Detach(&tree->Root, node); }
    bool SizeBalancedTreeContains(Probe::SBT* tree, std::uint32_t node) { return tree->Contains(node, tree->Root); }
    void RecursionlessSizeBalancedTreeAttach(Probe::RSBT* tree, std::uint32_t node) { tree->Attach(&tree->Root, node); }
    void RecursionlessSizeBalancedTreeDetach(Probe::RSBT* tree, std::uint32_t node) { tree->Detach(&tree->Root, node); }
    bool RecursionlessSizeBalancedTreeContains(Probe::RSBT* tree, std::uint32_t node) { return tree->Contains(node, tree->Root); }
    void SizedAndThreadedAVLBalancedTreeAttach(Probe::AVL* tree, std::uint32_t node) { tree->Attach(&tree->Root, node); }
    void SizedAndThreadedAVLBalancedTreeDetach(Probe::AVL* tree, std::uint32_t node) { tree->Detach(&tree->Root, node); }
    bool SizedAndThreadedAVLBalancedTreeContains(Probe::AVL* tree, std::uint32_t node) { return tree->Contains(node, tree->Root); }
    void AbsoluteCircularDoublyLinkedListAttachAsLast(Probe::ACL* list, std::uint32_t element) { list->AttachAsLast(element); }
    void AbsoluteCircularDoublyLinkedListDetach(Probe::ACL* list, std::uint32_t element) { list->Detach(element); }
    void AbsoluteOpenDoublyLinkedListAttachAsLast(Probe::AOL* list, std::uint32_t element) { list->AttachAsLast(element); }
    void AbsoluteOpenDoublyLinkedListDetach(Probe::AOL* list, std::uint32_t element) { list->Detach(element); }
    void RelativeCircularDoublyLinkedListAttachAsLast(Probe::RCL* list, std::uint32_t element) { list->AttachAsLast(0, element); }
    void RelativeCircularDoublyLinkedListDetach(Probe::RCL* list, std::uint32_t element) { list->Detach(0, element); }
    void RelativeOpenDoublyLinkedListAttachAsLast(Probe::ROL* list, std::uint32_t element) { list->AttachAsLast(0, element); }
    void RelativeOpenDoublyLinkedListDetach(Probe::ROL* list, std::uint32_t element) { list->Detach(0, element); }
}

// Not operations: check-dispatch.sh reads the operations from the indented lines above.
extern "C" void* SizeBalancedTreeVtable(void* memory) { return new (memory) Probe::SBT(); }
extern "C" void* RecursionlessSizeBalancedTreeVtable(void* memory) { return new (memory) Probe::RSBT(); }
extern "C" void* SizedAndThreadedAVLBalancedTreeVtable(void* memory) { return new (memory) Probe::AVL(); }
extern "C" void* AbsoluteCircularDoublyLinkedListVtable(void* memory) { return new (memory) Probe::ACL(); }
extern "C" void* AbsoluteOpenDoublyLinkedListVtable(void* memory) { return new (memory) Probe::AOL(); }
extern "C" void* RelativeCircularDoublyLinkedListVtable(void* memory) { return new (memory) Probe::RCL(); }
extern "C" void* RelativeOpenDoublyLinkedListVtable(void* memory) { return new (memory) Probe::ROL(); }
