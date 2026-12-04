using System.Numerics;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Read-only view of a test tree that balance checks use to walk its shape.</para>
    /// <para>Представление тестового дерева только для чтения, используемое проверками балансировки для обхода его формы.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the nodes.</para>
    /// <para>Беззнаковый целочисленный тип узлов.</para>
    /// </typeparam>
    public interface IInspectableTree<TElement> where TElement : IUnsignedNumber<TElement>
    {
        /// <summary>
        /// <para>Returns the left child of the node.</para>
        /// <para>Возвращает левого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose left child is returned.</para>
        /// <para>Узел, левый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Левый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        TElement LeftOf(TElement node);

        /// <summary>
        /// <para>Returns the right child of the node.</para>
        /// <para>Возвращает правого потомка узла.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The node whose right child is returned.</para>
        /// <para>Узел, правый потомок которого возвращается.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of <paramref name="node"/>, or zero when it has none.</para>
        /// <para>Правый потомок узла <paramref name="node"/> или ноль, если его нет.</para>
        /// </returns>
        TElement RightOf(TElement node);

        /// <summary>
        /// <para>Returns the size stored in the node.</para>
        /// <para>Возвращает размер, хранящийся в узле.</para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of a subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The number of nodes in the subtree that starts at <paramref name="node"/>, or zero when <paramref name="node"/> is zero.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла <paramref name="node"/>, или ноль, если <paramref name="node"/> равен нулю.</para>
        /// </returns>
        TElement SizeOf(TElement node);
    }
}
