using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Marks a structure that stores a size balanced tree (Chen Qifeng, "Size Balanced Tree", 2006) and gives access to the storage of its nodes; the methods of <see cref="SizedBinaryTreeExtensions"/> attach and detach the nodes with <see cref="SizeBalancedTreeAlgorithms"/>.</para>
    /// <para>Отмечает структуру, которая хранит дерево, сбалансированное по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006), и предоставляет доступ к хранилищу его узлов; методы <see cref="SizedBinaryTreeExtensions"/> присоединяют и отсоединяют узлы с помощью <see cref="SizeBalancedTreeAlgorithms"/>.</para>
    /// </summary>
    /// <typeparam name="TSelf">
    /// <para>The structure that stores the tree and implements <see cref="ISizeBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
    /// <para>Структура, которая хранит дерево и реализует <see cref="ISizeBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
    /// </typeparam>
    /// <remarks>
    /// <para>Like the choice of a base class in C++, the interface chooses the algorithm: it implements the static members <c>AttachCore</c>, <c>DetachCore</c> and <c>ValidateTree</c> of <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>. The abstract class <see cref="SizeBalancedTreeMethods{TElement}"/> is the same tree with dynamic polymorphism.</para>
    /// <para>Как выбор базового класса в C++, интерфейс выбирает алгоритм: он реализует статические члены <c>AttachCore</c>, <c>DetachCore</c> и <c>ValidateTree</c> интерфейса <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>. Абстрактный класс <see cref="SizeBalancedTreeMethods{TElement}"/> — то же дерево с динамическим полиморфизмом.</para>
    /// </remarks>
    public interface ISizeBalancedTreeMethods<TSelf, TElement> : ISizedBinaryTreeMethods<TSelf, TElement>
        where TSelf : struct, ISizeBalancedTreeMethods<TSelf, TElement>
        where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        // Doxygen misreads the explicit implementations of the static members of the base interface,
        // so they are hidden from it; they are documented by ISizedBinaryTreeMethods{TSelf, TElement} and by SizeBalancedTreeAlgorithms.
        //! \cond
        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.ValidateTree(ref TSelf tree, TElement root) => SizeBalancedTreeAlgorithms.ValidateTree<TSelf, TElement>(ref tree, root);

        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.AttachCore(ref TSelf tree, ref TElement root, TElement node) => SizeBalancedTreeAlgorithms.AttachCore<TSelf, TElement>(ref tree, ref root, node);

        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.DetachCore(ref TSelf tree, ref TElement root, TElement node) => SizeBalancedTreeAlgorithms.DetachCore<TSelf, TElement>(ref tree, ref root, node);
        //! \endcond
    }
}
