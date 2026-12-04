using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Marks a structure that stores a threaded AVL tree that keeps the sizes of its subtrees, and gives access to the storage of its nodes, including the balances and the flags that tell children from threads; the methods of <see cref="SizedBinaryTreeExtensions"/> attach and detach the nodes with <see cref="SizedAndThreadedAVLBalancedTreeAlgorithms"/>.</para>
    /// <para>Отмечает структуру, которая хранит прошитое АВЛ-дерево, хранящее размеры своих поддеревьев, и предоставляет доступ к хранилищу его узлов, включая балансы и флаги, отличающие потомков от нитей; методы <see cref="SizedBinaryTreeExtensions"/> присоединяют и отсоединяют узлы с помощью <see cref="SizedAndThreadedAVLBalancedTreeAlgorithms"/>.</para>
    /// </summary>
    /// <typeparam name="TSelf">
    /// <para>The structure that stores the tree and implements <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
    /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedAndThreadedAVLBalancedTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
    /// </typeparam>
    /// <remarks>
    /// <para>Like the choice of a base class in C++, the interface chooses the algorithm: it implements the static members of <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/> that follow the threads. The abstract class <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> is the same tree with dynamic polymorphism.</para>
    /// <para>Как выбор базового класса в C++, интерфейс выбирает алгоритм: он реализует статические члены интерфейса <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>, которые следуют по нитям. Абстрактный класс <see cref="SizedAndThreadedAVLBalancedTreeMethods{TElement}"/> — то же дерево с динамическим полиморфизмом.</para>
    /// </remarks>
    public interface ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement> : ISizedBinaryTreeMethods<TSelf, TElement>
        where TSelf : struct, ISizedAndThreadedAVLBalancedTreeMethods<TSelf, TElement>
        where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>
        /// Determines whether the left link of the node points to its left child rather than being a thread to the previous node in key order (or zero).
        /// </para>
        /// <para>
        /// Определяет, указывает ли левая ссылка узла на его левого потомка, а не является нитью к предыдущему в порядке ключей узлу (или нулём).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the left link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если левая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </returns>
        bool GetLeftIsChild(TElement node);

        /// <summary>
        /// <para>
        /// Stores whether the left link of the node points to its left child or is a thread.
        /// </para>
        /// <para>
        /// Сохраняет, указывает ли левая ссылка узла на его левого потомка или является нитью.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the left link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если левая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </param>
        void SetLeftIsChild(TElement node, bool value);

        /// <summary>
        /// <para>
        /// Determines whether the right link of the node points to its right child rather than being a thread to the next node in key order (or zero).
        /// </para>
        /// <para>
        /// Определяет, указывает ли правая ссылка узла на его правого потомка, а не является нитью к следующему в порядке ключей узлу (или нулём).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the right link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если правая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </returns>
        bool GetRightIsChild(TElement node);

        /// <summary>
        /// <para>
        /// Stores whether the right link of the node points to its right child or is a thread.
        /// </para>
        /// <para>
        /// Сохраняет, указывает ли правая ссылка узла на его правого потомка или является нитью.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para><see langword="true"/> if the right link is a child; <see langword="false"/> if it is a thread.</para>
        /// <para><see langword="true"/>, если правая ссылка — потомок; <see langword="false"/>, если она — нить.</para>
        /// </param>
        void SetRightIsChild(TElement node, bool value);

        /// <summary>
        /// <para>
        /// Returns the balance of the node: the height of its right subtree minus the height of its left subtree.
        /// </para>
        /// <para>
        /// Возвращает баланс узла: высоту его правого поддерева минус высоту его левого поддерева.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The balance, from -1 to 1 between operations; -2 or 2 only for a short time while the tree is rebalanced.</para>
        /// <para>Баланс, от -1 до 1 между операциями; -2 или 2 лишь ненадолго, пока дерево перебалансируется.</para>
        /// </returns>
        sbyte GetBalance(TElement node);

        /// <summary>
        /// <para>
        /// Stores the balance of the node: the height of its right subtree minus the height of its left subtree.
        /// </para>
        /// <para>
        /// Сохраняет баланс узла: высоту его правого поддерева минус высоту его левого поддерева.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="value">
        /// <para>The new balance of the node.</para>
        /// <para>Новый баланс узла.</para>
        /// </param>
        void SetBalance(TElement node, sbyte value);

        // Doxygen misreads the explicit implementations of the static members of the base interface,
        // so they are hidden from it; they are documented by ISizedBinaryTreeMethods{TSelf, TElement} and by SizedAndThreadedAVLBalancedTreeAlgorithms.
        //! \cond
        /// <inheritdoc/>
        static TElement ISizedBinaryTreeMethods<TSelf, TElement>.GetRightest(ref TSelf tree, TElement current) => SizedAndThreadedAVLBalancedTreeAlgorithms.GetRightest<TSelf, TElement>(ref tree, current);

        /// <inheritdoc/>
        static TElement ISizedBinaryTreeMethods<TSelf, TElement>.GetLeftest(ref TSelf tree, TElement current) => SizedAndThreadedAVLBalancedTreeAlgorithms.GetLeftest<TSelf, TElement>(ref tree, current);

        /// <inheritdoc/>
        static bool ISizedBinaryTreeMethods<TSelf, TElement>.Contains(ref TSelf tree, TElement node, TElement root) => SizedAndThreadedAVLBalancedTreeAlgorithms.Contains<TSelf, TElement>(ref tree, node, root);

        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.PrintNode(ref TSelf tree, TElement node, StringBuilder sb, int level) => SizedAndThreadedAVLBalancedTreeAlgorithms.PrintNode<TSelf, TElement>(ref tree, node, sb, level);

        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.ValidateTree(ref TSelf tree, TElement root) => SizedAndThreadedAVLBalancedTreeAlgorithms.ValidateTree<TSelf, TElement>(ref tree, root);

        /// <inheritdoc/>
        static TElement ISizedBinaryTreeMethods<TSelf, TElement>.GetLeftOrDefault(ref TSelf tree, TElement node) => SizedAndThreadedAVLBalancedTreeAlgorithms.GetLeftOrDefault<TSelf, TElement>(ref tree, node);

        /// <inheritdoc/>
        static TElement ISizedBinaryTreeMethods<TSelf, TElement>.GetRightOrDefault(ref TSelf tree, TElement node) => SizedAndThreadedAVLBalancedTreeAlgorithms.GetRightOrDefault<TSelf, TElement>(ref tree, node);

        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.AttachCore(ref TSelf tree, ref TElement root, TElement node) => SizedAndThreadedAVLBalancedTreeAlgorithms.AttachCore<TSelf, TElement>(ref tree, ref root, node);

        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.DetachCore(ref TSelf tree, ref TElement root, TElement node) => SizedAndThreadedAVLBalancedTreeAlgorithms.DetachCore<TSelf, TElement>(ref tree, ref root, node);

        /// <inheritdoc/>
        static TElement ISizedBinaryTreeMethods<TSelf, TElement>.GetNext(ref TSelf tree, TElement node) => SizedAndThreadedAVLBalancedTreeAlgorithms.GetNext<TSelf, TElement>(ref tree, node);

        /// <inheritdoc/>
        static TElement ISizedBinaryTreeMethods<TSelf, TElement>.GetPrevious(ref TSelf tree, TElement node) => SizedAndThreadedAVLBalancedTreeAlgorithms.GetPrevious<TSelf, TElement>(ref tree, node);

        /// <inheritdoc/>
        static void ISizedBinaryTreeMethods<TSelf, TElement>.ClearNode(ref TSelf tree, TElement node) => SizedAndThreadedAVLBalancedTreeAlgorithms.ClearNode<TSelf, TElement>(ref tree, node);
        //! \endcond
    }
}
