using System.Numerics;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Recognizes the rotations of a size balanced tree in the changes of its links, so the library does not have to make its rotations virtual.</para>
    /// <para>Распознаёт повороты дерева, сбалансированного по размеру, по изменениям его ссылок, чтобы библиотеке не приходилось делать повороты виртуальными.</para>
    /// </summary>
    /// <remarks>
    /// <para>LeftRotate(root) sets the right link of root, which held its right child, and right after it makes root the left child of that child; RightRotate is the mirror image. No other change of links moves a node below its former child, so every rotation is recognized once.</para>
    /// <para>LeftRotate(root) задаёт правую ссылку root, которая указывала на его правого потомка, и сразу после этого делает root левым потомком этого потомка; RightRotate — зеркальный случай. Никакое другое изменение ссылок не опускает узел под его бывшего потомка, поэтому каждый поворот распознаётся один раз.</para>
    /// </remarks>
    public sealed class RotationDetector<TElement> where TElement : IUnsignedNumber<TElement>
    {
        private TElement _parent = TElement.Zero;
        private TElement _formerChild = TElement.Zero;
        private bool _isRight;

        /// <summary>
        /// <para>Records that a link of the node changes from the former child to the child; returns the node that a rotation moved down, or zero.</para>
        /// <para>Записывает, что ссылка узла меняется с бывшего потомка на потомка; возвращает узел, который поворот опустил вниз, или ноль.</para>
        /// </summary>
        public TElement OnLink(TElement node, TElement formerChild, TElement child, bool isRight)
        {
            var completesRotation = !TElement.IsZero(child) && _parent == child && _formerChild == node && _isRight != isRight;
            (_parent, _formerChild, _isRight) = (node, formerChild, isRight);
            return completesRotation ? child : TElement.Zero;
        }

        /// <summary>
        /// <para>Records that a size changes, which separates the changes of links that cannot form one rotation.</para>
        /// <para>Записывает изменение размера, которое разделяет изменения ссылок, не способные образовать один поворот.</para>
        /// </summary>
        public void OnSize() => _parent = TElement.Zero;
    }
}
