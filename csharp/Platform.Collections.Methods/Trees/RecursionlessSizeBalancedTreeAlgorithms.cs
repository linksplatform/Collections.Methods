using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>Provides the attach, detach and validation of the size balanced tree without recursion for a structure that implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; the structure gets them through the static members that <see cref="IRecursionlessSizeBalancedTreeMethods{TSelf, TElement}"/> implements.</para>
    /// <para>Предоставляет присоединение, отсоединение и проверку дерева, сбалансированного по размеру, без рекурсии для структуры, реализующей <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; структура получает их через статические члены, которые реализует <see cref="IRecursionlessSizeBalancedTreeMethods{TSelf, TElement}"/>.</para>
    /// </summary>
    /// <remarks>
    /// <para>The abstract class <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/> calls the same methods through a structure that forwards to its abstract and virtual members, so both kinds of polymorphism share one implementation.</para>
    /// <para>Абстрактный класс <see cref="RecursionlessSizeBalancedTreeMethods{TElement}"/> вызывает эти же методы через структуру, которая перенаправляет вызовы его абстрактным и виртуальным членам, поэтому оба вида полиморфизма используют одну реализацию.</para>
    /// <para>The explicit stacks of the operations of the structures belong to the current thread and are reused, so the operations allocate nothing after the stacks have grown to the height of the tree.</para>
    /// <para>Явные стеки операций структур принадлежат текущему потоку и используются повторно, поэтому операции ничего не выделяют после того, как стеки выросли до высоты дерева.</para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class RecursionlessSizeBalancedTreeAlgorithms
    {
        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node, the order of the nodes and the size balanced tree properties.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла, порядок узлов и свойства дерева, сбалансированного по размеру.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        public static void ValidateTree<TSelf, TElement>(ref TSelf tree, TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            SizedBinaryTreeAlgorithms.ValidateTree<TSelf, TElement>(ref tree, root);
            SizedBinaryTreeAlgorithms.ValidateSizeBalance<TSelf, TElement>(ref tree, root);
        }

        /// <summary>
        /// <para>
        /// Attaches the node to the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Присоединяет узел к поддереву с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        public static void AttachCore<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var state = StateCache<TElement>.Value ?? new State<TElement>();
            // A nested call, for example from an accessor, gets its own buffer; after an exception the buffer is simply dropped.
            StateCache<TElement>.Value = null;
            AttachCore(ref tree, state, ref root, node);
            StateCache<TElement>.Value = state;
        }

        /// <summary>
        /// <para>
        /// Attaches the node to the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Присоединяет узел к поддереву с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="state">
        /// <para>The stacks of the operation.</para>
        /// <para>Стеки операции.</para>
        /// </param>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach.</para>
        /// <para>Присоединяемый узел.</para>
        /// </param>
        internal static void AttachCore<TSelf, TElement>(ref TSelf tree, State<TElement> state, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var size = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, root);
            state.PathLength = 0;
            var parent = TElement.Zero;
            var isLeft = false;
            ref TElement current = ref root;
            while (current != TElement.Zero)
            {
                SizedBinaryTreeAlgorithms.IncrementSize<TSelf, TElement>(ref tree, current);
                var goLeft = tree.FirstIsToTheLeftOfSecond(node, current);
                // The subtree that grows may become too heavy.
                PushPath(state, new Step<TElement>(parent, isLeft, goLeft));
                parent = current;
                isLeft = goLeft;
                current = ref goLeft ? ref tree.GetLeftReference(current) : ref tree.GetRightReference(current);
            }
            tree.SetSize(node, TElement.One);
            current = node;
            var passed = state.PathLength;
            MaintainAttachPath<TSelf, TElement>(ref tree, state, ref root);
            RebuildIfDeeperThanBalanced<TSelf, TElement>(ref tree, ref root, passed, size);
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Отсоединяет узел от поддерева с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        public static void DetachCore<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var state = StateCache<TElement>.Value ?? new State<TElement>();
            // A nested call, for example from an accessor, gets its own buffer; after an exception the buffer is simply dropped.
            StateCache<TElement>.Value = null;
            DetachCore(ref tree, state, ref root, node);
            StateCache<TElement>.Value = state;
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the subtree with the specified root and restores the size balanced tree properties on the way back up.
        /// </para>
        /// <para>
        /// Отсоединяет узел от поддерева с указанным корнем и восстанавливает свойства дерева, сбалансированного по размеру, на обратном пути.
        /// </para>
        /// </summary>
        /// <param name="state">
        /// <para>The stacks of the operation.</para>
        /// <para>Стеки операции.</para>
        /// </param>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The reference to the root of the subtree.</para>
        /// <para>Ссылка на корень поддерева.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach.</para>
        /// <para>Отсоединяемый узел.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The node is not in the tree, or another node has the same key.</para>
        /// <para>Узла нет в дереве, или другой узел имеет такой же ключ.</para>
        /// </exception>
        internal static void DetachCore<TSelf, TElement>(ref TSelf tree, State<TElement> state, ref TElement root, TElement node)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var size = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, root);
            state.PathLength = 0;
            var parent = TElement.Zero;
            var isLeft = false;
            while (true)
            {
                var current = Position<TSelf, TElement>(ref tree, ref root, parent, isLeft);
                if (current == TElement.Zero)
                {
                    throw new InvalidOperationException($"The node {node} is not in the tree.");
                }
                bool goLeft;
                if (tree.FirstIsToTheLeftOfSecond(node, current))
                {
                    goLeft = true;
                }
                else if (tree.FirstIsToTheRightOfSecond(node, current))
                {
                    goLeft = false;
                }
                else if (current != node)
                {
                    throw new InvalidOperationException("Duplicate link found in the tree.");
                }
                else
                {
                    break;
                }
                // The other subtree may become too heavy when this one shrinks.
                PushPath(state, new Step<TElement>(parent, isLeft, !goLeft));
                parent = current;
                isLeft = goLeft;
            }
            // Sizes are decremented only after the node is found, so a failed search leaves the tree intact.
            for (var i = 0; i < state.PathLength; i++)
            {
                SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, Position<TSelf, TElement>(ref tree, ref root, state.Path[i].Parent, state.Path[i].IsLeft));
            }
            var ancestors = state.PathLength;
            // The node itself and, if it has two children, its replacement.
            var passed = ancestors + 1;
            var left = tree.GetLeft(node);
            var right = tree.GetRight(node);
            if (left != TElement.Zero && right != TElement.Zero)
            {
                // Replace the node with its neighbour from the larger subtree, so that the smaller subtree does not shrink.
                var fromLeft = tree.GetSize(left) > tree.GetSize(right);
                var replacementParent = node;
                var replacementIsLeft = fromLeft;
                var replacement = fromLeft ? left : right;
                while (true)
                {
                    var next = fromLeft ? tree.GetRight(replacement) : tree.GetLeft(replacement);
                    if (next == TElement.Zero)
                    {
                        break;
                    }
                    SizedBinaryTreeAlgorithms.DecrementSize<TSelf, TElement>(ref tree, replacement);
                    PushPath(state, new Step<TElement>(replacementParent, replacementIsLeft, fromLeft));
                    replacementParent = replacement;
                    replacementIsLeft = !fromLeft;
                    replacement = next;
                }
                passed = state.PathLength + 2;
                Position<TSelf, TElement>(ref tree, ref root, replacementParent, replacementIsLeft) = fromLeft ? tree.GetLeft(replacement) : tree.GetRight(replacement);
                MaintainPath<TSelf, TElement>(ref tree, state, ref root, ancestors);
                tree.SetLeft(replacement, tree.GetLeft(node));
                tree.SetRight(replacement, tree.GetRight(node));
                tree.SetSize(replacement, tree.GetSize(node) - TElement.One);
                Position<TSelf, TElement>(ref tree, ref root, parent, isLeft) = replacement;
                TSelf.ClearNode(ref tree, node);
                Maintain<TSelf, TElement>(ref tree, state, ref root, new Step<TElement>(parent, isLeft, !fromLeft));
            }
            else
            {
                Position<TSelf, TElement>(ref tree, ref root, parent, isLeft) = left != TElement.Zero ? left : right;
                TSelf.ClearNode(ref tree, node);
            }
            MaintainPath<TSelf, TElement>(ref tree, state, ref root, 0);
            RebuildIfDeeperThanBalanced<TSelf, TElement>(ref tree, ref root, passed, size);
        }

        /// <summary>
        /// <para>
        /// Rebuilds the tree if the path of an operation passed more nodes than any size balanced tree of the size before the operation has levels.
        /// Only trees built by other code, for example by older versions of this class, have such paths.
        /// </para>
        /// <para>
        /// Перестраивает дерево, если путь операции прошёл больше узлов, чем уровней в любом дереве, сбалансированном по размеру, с размером до операции.
        /// Такие пути есть только у деревьев, построенных другим кодом, например старыми версиями этого класса.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static void RebuildIfDeeperThanBalanced<TSelf, TElement>(ref TSelf tree, ref TElement root, int passed, TElement size)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (passed > SizedBinaryTreeAlgorithms.GetMaximumBalancedHeight(size))
            {
                root = SizedBinaryTreeAlgorithms.RebuildComplete<TSelf, TElement>(ref tree, root);
            }
        }

        /// <summary>
        /// <para>Returns the reference to the specified position: the root reference or the child reference of the parent.</para>
        /// <para>Возвращает ссылку на указанную позицию: ссылку на корень или ссылку на потомка родителя.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static ref TElement Position<TSelf, TElement>(ref TSelf tree, ref TElement root, TElement parent, bool isLeft)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (parent == TElement.Zero)
            {
                return ref root;
            }
            return ref isLeft ? ref tree.GetLeftReference(parent) : ref tree.GetRightReference(parent);
        }

        private static void PushPath<TElement>(State<TElement> state, Step<TElement> step)
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (state.PathLength == state.Path.Length)
            {
                Array.Resize(ref state.Path, state.Path.Length * 2);
            }
            state.Path[state.PathLength++] = step;
        }

        /// <summary>
        /// <para>Maintains the positions of the path from the deepest one up to (but not including) the specified path length.</para>
        /// <para>Поддерживает позиции пути, начиная с самой глубокой и до указанной длины пути (не включая её).</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static void MaintainPath<TSelf, TElement>(ref TSelf tree, State<TElement> state, ref TElement root, int length)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            while (state.PathLength > length)
            {
                Maintain<TSelf, TElement>(ref tree, state, ref root, state.Path[--state.PathLength]);
            }
        }

        /// <summary>
        /// <para>
        /// Maintains the path of an attach from the deepest position up to the root, using the directions that the attach took.
        /// </para>
        /// <para>
        /// Поддерживает путь присоединения от самой глубокой позиции до корня, используя направления, по которым шло присоединение.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <remarks>
        /// <para>
        /// Before the attach the tree was size balanced, and the attach made only one grandchild of each position on the path larger: the one on the path.
        /// So while the child on the path has not been rotated, <c>Maintain</c> in the paper can rotate only because of that grandchild,
        /// and checking only it gives the same rotations with half of the size comparisons.
        /// After a rotation of the child its children are other nodes, so the position is checked fully.
        /// The parent of the attached node is skipped: the attached node has no children, so it cannot be too heavy there.
        /// </para>
        /// <para>
        /// До присоединения дерево было сбалансировано по размеру, а присоединение увеличило только одного внука каждой позиции пути: того, что на пути.
        /// Поэтому, пока потомок на пути не повёрнут, <c>Maintain</c> из статьи может сделать поворот только из-за этого внука,
        /// и проверка только его даёт те же повороты за половину сравнений размеров.
        /// После поворота потомка его потомками становятся другие узлы, поэтому позиция проверяется полностью.
        /// Родитель присоединённого узла пропускается: у присоединённого узла нет потомков, поэтому он не может быть там слишком тяжёлым.
        /// </para>
        /// </remarks>
        private static void MaintainAttachPath<TSelf, TElement>(ref TSelf tree, State<TElement> state, ref TElement root)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var childRotated = false;
            for (var i = state.PathLength - 2; i >= 0; i--)
            {
                var step = state.Path[i];
                ref var position = ref Position<TSelf, TElement>(ref tree, ref root, step.Parent, step.IsLeft);
                var rotated = childRotated ? Rotate<TSelf, TElement>(ref tree, ref position, step.LeftMayBeHeavy) : RotateIfGrandchildIsHeavy<TSelf, TElement>(ref tree, ref position, step.LeftMayBeHeavy, state.Path[i + 1].LeftMayBeHeavy);
                if (rotated)
                {
                    MaintainRotated<TSelf, TElement>(ref tree, state, ref root, step);
                }
                childRotated = rotated;
            }
            state.PathLength = 0;
        }

        /// <summary>
        /// <para>
        /// Restores the size balanced tree properties at the position (<c>Maintain</c> in the paper).
        /// </para>
        /// <para>
        /// Восстанавливает свойства дерева, сбалансированного по размеру, в позиции (<c>Maintain</c> в статье).
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static void Maintain<TSelf, TElement>(ref TSelf tree, State<TElement> state, ref TElement root, Step<TElement> step)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (Rotate<TSelf, TElement>(ref tree, ref Position<TSelf, TElement>(ref tree, ref root, step.Parent, step.IsLeft), step.LeftMayBeHeavy))
            {
                MaintainRotated<TSelf, TElement>(ref tree, state, ref root, step);
            }
        }

        /// <summary>
        /// <para>
        /// Finishes <c>Maintain</c> in the paper after the subtree at the position was rotated.
        /// The pending steps run in the same order as the recursive calls of <see cref="SizeBalancedTreeMethods{TElement}"/>.
        /// </para>
        /// <para>
        /// Завершает <c>Maintain</c> из статьи после того, как поддерево в позиции было повёрнуто.
        /// Отложенные шаги выполняются в том же порядке, что и рекурсивные вызовы в <see cref="SizeBalancedTreeMethods{TElement}"/>.
        /// </para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static void MaintainRotated<TSelf, TElement>(ref TSelf tree, State<TElement> state, ref TElement root, Step<TElement> step)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            var count = 0;
            while (true)
            {
                if (count + 4 > state.Maintenance.Length)
                {
                    Array.Resize(ref state.Maintenance, state.Maintenance.Length * 2);
                }
                var top = Position<TSelf, TElement>(ref tree, ref root, step.Parent, step.IsLeft);
                // Pushed in reverse order: maintain the left child, then the right child, then the position for each side.
                state.Maintenance[count++] = step with { LeftMayBeHeavy = true };
                state.Maintenance[count++] = step with { LeftMayBeHeavy = false };
                state.Maintenance[count++] = new Step<TElement>(top, false, false);
                state.Maintenance[count++] = new Step<TElement>(top, true, true);
                do
                {
                    if (count == 0)
                    {
                        return;
                    }
                    step = state.Maintenance[--count];
                }
                while (!Rotate<TSelf, TElement>(ref tree, ref Position<TSelf, TElement>(ref tree, ref root, step.Parent, step.IsLeft), step.LeftMayBeHeavy));
            }
        }

        /// <summary>
        /// <para>Rotates the subtree at the position if the grandchild on the side of the attach is heavier than the other child.</para>
        /// <para>Поворачивает поддерево в позиции, если внук на стороне присоединения тяжелее другого потомка.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The position, which is not empty and whose child on the specified side is not empty.</para>
        /// <para>Позиция, которая не пуста и потомок которой с указанной стороны не пуст.</para>
        /// </param>
        /// <param name="leftMayBeHeavy">
        /// <para>Whether the attach went to the left child; otherwise to the right child.</para>
        /// <para>Шло ли присоединение в левого потомка; иначе в правого.</para>
        /// </param>
        /// <param name="grandchildIsLeft">
        /// <para>Whether the attach went from the child to its left child; otherwise to its right child.</para>
        /// <para>Шло ли присоединение от потомка в его левого потомка; иначе в правого.</para>
        /// </param>
        /// <returns>
        /// <para>Whether the subtree was rotated.</para>
        /// <para>Было ли поддерево повёрнуто.</para>
        /// </returns>
        private static bool RotateIfGrandchildIsHeavy<TSelf, TElement>(ref TSelf tree, ref TElement root, bool leftMayBeHeavy, bool grandchildIsLeft)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (leftMayBeHeavy)
            {
                var left = tree.GetLeft(root);
                var rightSize = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, tree.GetRight(root));
                if (grandchildIsLeft)
                {
                    if (tree.GetSize(tree.GetLeft(left)) > rightSize)
                    {
                        SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref root);
                        return true;
                    }
                }
                else if (tree.GetSize(tree.GetRight(left)) > rightSize)
                {
                    SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref tree.GetLeftReference(root));
                    SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref root);
                    return true;
                }
                return false;
            }
            var right = tree.GetRight(root);
            var leftSize = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, tree.GetLeft(root));
            if (grandchildIsLeft)
            {
                if (tree.GetSize(tree.GetLeft(right)) > leftSize)
                {
                    SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref tree.GetRightReference(root));
                    SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref root);
                    return true;
                }
            }
            else if (tree.GetSize(tree.GetRight(right)) > leftSize)
            {
                SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref root);
                return true;
            }
            return false;
        }

        /// <summary>
        /// <para>Rotates the subtree at the position if the specified side is too heavy.</para>
        /// <para>Поворачивает поддерево в позиции, если указанная сторона слишком тяжёлая.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the tree and implements <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; its accessors and static members are called directly and can be inlined.</para>
        /// <para>Структура, которая хранит дерево и реализует <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/>; её методы доступа и статические члены вызываются напрямую и могут быть встроены.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="tree">
        /// <para>The structure of the tree; it is passed by reference, so a structure that keeps a state in its own fields sees the changes.</para>
        /// <para>Структура дерева; она передаётся по ссылке, поэтому структура, хранящая состояние в своих полях, видит изменения.</para>
        /// </param>
        /// <param name="root">
        /// <para>The position, which is not empty: positions on a path and children of a rotated node always hold nodes.</para>
        /// <para>Позиция, которая не пуста: позиции на пути и потомки повёрнутого узла всегда содержат узлы.</para>
        /// </param>
        /// <param name="leftMayBeHeavy">
        /// <para>Whether the left side may be too heavy; otherwise the right side.</para>
        /// <para>Может ли левая сторона быть слишком тяжёлой; иначе правая сторона.</para>
        /// </param>
        /// <returns>
        /// <para>Whether the subtree was rotated.</para>
        /// <para>Было ли поддерево повёрнуто.</para>
        /// </returns>
        private static bool Rotate<TSelf, TElement>(ref TSelf tree, ref TElement root, bool leftMayBeHeavy)
            where TSelf : struct, ISizedBinaryTreeMethods<TSelf, TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
        {
            if (leftMayBeHeavy)
            {
                var left = tree.GetLeft(root);
                if (left == TElement.Zero)
                {
                    return false;
                }
                var rightSize = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, tree.GetRight(root));
                var leftLeft = tree.GetLeft(left);
                if (leftLeft != TElement.Zero && tree.GetSize(leftLeft) > rightSize)
                {
                    SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref root);
                    return true;
                }
                var leftRight = tree.GetRight(left);
                if (leftRight != TElement.Zero && tree.GetSize(leftRight) > rightSize)
                {
                    SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref tree.GetLeftReference(root));
                    SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref root);
                    return true;
                }
                return false;
            }
            var right = tree.GetRight(root);
            if (right == TElement.Zero)
            {
                return false;
            }
            var leftSize = SizedBinaryTreeAlgorithms.GetSizeOrZero<TSelf, TElement>(ref tree, tree.GetLeft(root));
            var rightRight = tree.GetRight(right);
            if (rightRight != TElement.Zero && tree.GetSize(rightRight) > leftSize)
            {
                SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref root);
                return true;
            }
            var rightLeft = tree.GetLeft(right);
            if (rightLeft != TElement.Zero && tree.GetSize(rightLeft) > leftSize)
            {
                SizedBinaryTreeAlgorithms.RightRotate<TSelf, TElement>(ref tree, ref tree.GetRightReference(root));
                SizedBinaryTreeAlgorithms.LeftRotate<TSelf, TElement>(ref tree, ref root);
                return true;
            }
            return false;
        }

        /// <summary>
        /// <para>A position in the tree and the side to check there.</para>
        /// <para>Позиция в дереве и сторона, которую нужно там проверить.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        /// <param name="Parent">
        /// <para>The parent of the position, or zero for the root position.</para>
        /// <para>Родитель позиции или ноль для позиции корня.</para>
        /// </param>
        /// <param name="IsLeft">
        /// <para>Whether the position is the left child of the parent.</para>
        /// <para>Является ли позиция левым потомком родителя.</para>
        /// </param>
        /// <param name="LeftMayBeHeavy">
        /// <para>Whether the left side of the subtree at the position may have become too heavy; otherwise the right side.</para>
        /// <para>Могла ли левая сторона поддерева в этой позиции стать слишком тяжёлой; иначе правая сторона.</para>
        /// </param>
        internal readonly record struct Step<TElement>(TElement Parent, bool IsLeft, bool LeftMayBeHeavy);

        /// <summary>
        /// <para>The explicit stacks of an attach or a detach; they are reused, so the operations allocate nothing after the stacks have grown to the height of the tree.</para>
        /// <para>Явные стеки присоединения или отсоединения; они используются повторно, поэтому операции ничего не выделяют после того, как стеки выросли до высоты дерева.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        internal sealed class State<TElement>
        {
            /// <summary>
            /// <para>The path from the root: the positions that the operation passed and the sides to check there.</para>
            /// <para>Путь от корня: позиции, которые прошла операция, и стороны, которые там нужно проверить.</para>
            /// </summary>
            public Step<TElement>[] Path = new Step<TElement>[64];

            /// <summary>
            /// <para>The number of the steps in <see cref="Path"/>.</para>
            /// <para>Число шагов в <see cref="Path"/>.</para>
            /// </summary>
            public int PathLength;

            /// <summary>
            /// <para>The pending <c>Maintain</c> steps. Usually only a few are pending at once (at most 11 in the tests), so this stack starts small and grows when needed.</para>
            /// <para>Ожидающие шаги <c>Maintain</c>. Обычно одновременно ожидают лишь несколько шагов (не более 11 в тестах), поэтому этот стек начинается маленьким и растёт при необходимости.</para>
            /// </summary>
            public Step<TElement>[] Maintenance = new Step<TElement>[8];
        }

        /// <summary>
        /// <para>Keeps the stacks of the current thread between the operations of the structures.</para>
        /// <para>Хранит стеки текущего потока между операциями структур.</para>
        /// </summary>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the node indices; zero means no node.</para>
        /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
        /// </typeparam>
        private static class StateCache<TElement>
        {
            /// <summary>
            /// <para>The stacks that no operation of the current thread uses now, or <see langword="null"/>.</para>
            /// <para>Стеки, которые сейчас не использует ни одна операция текущего потока, или <see langword="null"/>.</para>
            /// </summary>
            [ThreadStatic]
            internal static State<TElement>? Value;
        }
    }
}
