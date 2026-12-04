using System.Diagnostics.CodeAnalysis;

namespace Platform.Collections.Methods.Trees
{
    // Doxygen documents the public API of the library, and these types are an implementation detail of the abstract tree classes,
    // so they are hidden from it; the C# XML documentation stays complete.
    //! \cond
    /// <summary>
    /// <para>The operations whose calls to the generic algorithms the abstract tree classes keep apart. The forwarders of the classes take one of them as a type argument.</para>
    /// <para>Операции, вызовы обобщённых алгоритмов из которых абстрактные классы деревьев держат раздельно. Перенаправители классов принимают одну из них как аргумент типа.</para>
    /// </summary>
    /// <remarks>
    /// <para>
    /// The JIT compiles a generic method once for every structure that it is instantiated with, so each of these types gives its operation its own copy of the forwarder and of the algorithms that it runs.
    /// Dynamic PGO records which class a virtual call reaches in the method that makes the call, and the forwarder makes the virtual calls of all the algorithms.
    /// With one forwarder, a search would be optimized for the class that attached last rather than for the class that searches: when two classes that share a forwarder were used in one process, the search of one of them took twice as long as on the version without the shared algorithms.
    /// The sites follow the methods of that version, which kept a profile per method: each class attaches and detaches through its own copy, the size balanced trees search through one copy, as they shared the method <c>Contains</c>, and the other operations run through <see cref="Other"/>.
    /// </para>
    /// <para>
    /// JIT компилирует обобщённый метод один раз для каждой структуры, с которой он конкретизирован, поэтому каждый из этих типов даёт своей операции собственную копию перенаправителя и выполняемых им алгоритмов.
    /// Динамическая PGO записывает, какого класса достигает виртуальный вызов, в методе, который делает вызов, а виртуальные вызовы всех алгоритмов делает перенаправитель.
    /// С одним перенаправителем поиск был бы оптимизирован для класса, который присоединял последним, а не для класса, который ищет: когда два класса с общим перенаправителем использовались в одном процессе, поиск одного из них занимал вдвое больше времени, чем в версии без общих алгоритмов.
    /// Места вызова повторяют методы той версии, которая хранила профиль для каждого метода: каждый класс присоединяет и отсоединяет через собственную копию, деревья, сбалансированные по размеру, ищут через одну копию, так как у них был общий метод <c>Contains</c>, а остальные операции выполняются через <see cref="Other"/>.
    /// </para>
    /// </remarks>
    internal static class ForwarderSites
    {
        /// <summary>
        /// <para>The search for a node, <c>Contains</c>.</para>
        /// <para>Поиск узла, <c>Contains</c>.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct Search
        {
        }

        /// <summary>
        /// <para>The attaching of a node to a size balanced tree, <see cref="SizeBalancedTreeMethods{TElement}"/>.<c>AttachCore</c>.</para>
        /// <para>Присоединение узла к дереву, сбалансированному по размеру, <see cref="SizeBalancedTreeMethods{TElement}"/>.<c>AttachCore</c>.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct SizeBalancedAttach
        {
        }

        /// <summary>
        /// <para>The detaching of a node from a size balanced tree, <see cref="SizeBalancedTreeMethods{TElement}"/>.<c>DetachCore</c>.</para>
        /// <para>Отсоединение узла от дерева, сбалансированного по размеру, <see cref="SizeBalancedTreeMethods{TElement}"/>.<c>DetachCore</c>.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct SizeBalancedDetach
        {
        }

        /// <summary>
        /// <para>The attaching of a node to a recursionless size balanced tree, <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/>.<c>AttachCore</c>.</para>
        /// <para>Присоединение узла к дереву без рекурсии, сбалансированному по размеру, <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/>.<c>AttachCore</c>.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct RecursionlessAttach
        {
        }

        /// <summary>
        /// <para>The detaching of a node from a recursionless size balanced tree, <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/>.<c>DetachCore</c>.</para>
        /// <para>Отсоединение узла от дерева без рекурсии, сбалансированного по размеру, <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/>.<c>DetachCore</c>.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct RecursionlessDetach
        {
        }

        /// <summary>
        /// <para>The attaching of a node to an AVL tree, <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/>.<c>AttachCore</c>.</para>
        /// <para>Присоединение узла к АВЛ-дереву, <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/>.<c>AttachCore</c>.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct AvlAttach
        {
        }

        /// <summary>
        /// <para>The detaching of a node from an AVL tree, <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/>.<c>DetachCore</c>.</para>
        /// <para>Отсоединение узла от АВЛ-дерева, <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/>.<c>DetachCore</c>.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct AvlDetach
        {
        }

        /// <summary>
        /// <para>Every other operation: the protected helpers, the validation and the printing.</para>
        /// <para>Все остальные операции: защищённые вспомогательные методы, проверка и вывод.</para>
        /// </summary>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never created; it is only a type argument.")]
        internal struct Other
        {
        }
    }
    //! \endcond
}
