using System.Text;
using Platform.Collections.Methods.Lists;
using Platform.Collections.Methods.Trees;
using MovedRoots = (uint SourceRoot, uint DestinationRoot);

/// <summary>
/// <para>Uses the public API of the Platform.Collections.Methods package the way a consumer does, so that a build of this example proves that the package exposes the trees and the lists.</para>
/// <para>Использует открытый API пакета Platform.Collections.Methods так, как это делает потребитель, чтобы сборка этого примера доказывала, что пакет предоставляет деревья и списки.</para>
/// </summary>
public static class CollectionMethods
{
    /// <summary>
    /// <para>Detaches the node from the source AVL tree and attaches it to the destination recursionless size balanced tree.</para>
    /// <para>Отсоединяет узел от исходного АВЛ-дерева и присоединяет его к целевому безрекурсивному дереву, сбалансированному по размеру.</para>
    /// </summary>
    /// <param name="source">
    /// <para>The methods of the sized and threaded AVL tree that holds the node.</para>
    /// <para>Методы прошитого АВЛ-дерева с размерами, которое содержит узел.</para>
    /// </param>
    /// <param name="sourceRoot">
    /// <para>The root of the source tree.</para>
    /// <para>Корень исходного дерева.</para>
    /// </param>
    /// <param name="destination">
    /// <para>The methods of the recursionless size balanced tree that receives the node.</para>
    /// <para>Методы безрекурсивного дерева, сбалансированного по размеру, которое получает узел.</para>
    /// </param>
    /// <param name="destinationRoot">
    /// <para>The root of the destination tree; 0 for an empty tree.</para>
    /// <para>Корень целевого дерева; 0 для пустого дерева.</para>
    /// </param>
    /// <param name="node">
    /// <para>The node to move; it must be in the source tree and not in the destination tree.</para>
    /// <para>Перемещаемый узел; он должен быть в исходном дереве и отсутствовать в целевом дереве.</para>
    /// </param>
    /// <returns>
    /// <para>The new roots of the source and the destination trees.</para>
    /// <para>Новые корни исходного и целевого деревьев.</para>
    /// </returns>
    public static MovedRoots MoveNode(
        SizedAndThreadedAVLBalancedTreeMethods<uint> source,
        uint sourceRoot,
        RecursionlessSizeBalancedTreeMethods<uint> destination,
        uint destinationRoot,
        uint node)
    {
        source.Detach(ref sourceRoot, node);
        destination.Attach(ref destinationRoot, node);
        return (sourceRoot, destinationRoot);
    }

    /// <summary>
    /// <para>Prints the tree that starts at the root with one line for each node in key order, indented by its depth.</para>
    /// <para>Выводит дерево, которое начинается с корня, по одной строке на узел в порядке ключей с отступом по его глубине.</para>
    /// </summary>
    /// <param name="tree">
    /// <para>The methods of the tree.</para>
    /// <para>Методы дерева.</para>
    /// </param>
    /// <param name="root">
    /// <para>The root of the tree; 0 for an empty tree.</para>
    /// <para>Корень дерева; 0 для пустого дерева.</para>
    /// </param>
    /// <returns>
    /// <para>The printed tree; an empty string for an empty tree.</para>
    /// <para>Выведенное дерево; пустая строка для пустого дерева.</para>
    /// </returns>
    public static string FormatTree(SizedBinaryTreeMethodsBase<uint> tree, uint root)
    {
        var output = new StringBuilder();
        tree.PrintNodes(node: root, sb: output);
        return output.ToString();
    }

    /// <summary>
    /// <para>Attaches the node as the last element to each of the four kinds of doubly linked lists.</para>
    /// <para>Присоединяет узел как последний элемент к каждому из четырёх видов двусвязных списков.</para>
    /// </summary>
    /// <param name="absoluteCircular">
    /// <para>The methods of the absolute circular doubly linked list.</para>
    /// <para>Методы абсолютного кольцевого двусвязного списка.</para>
    /// </param>
    /// <param name="absoluteOpen">
    /// <para>The methods of the absolute open doubly linked list.</para>
    /// <para>Методы абсолютного открытого двусвязного списка.</para>
    /// </param>
    /// <param name="relativeCircular">
    /// <para>The methods of the relative circular doubly linked lists.</para>
    /// <para>Методы относительных кольцевых двусвязных списков.</para>
    /// </param>
    /// <param name="relativeOpen">
    /// <para>The methods of the relative open doubly linked lists.</para>
    /// <para>Методы относительных открытых двусвязных списков.</para>
    /// </param>
    /// <param name="list">
    /// <para>The head of the relative lists that receive the node.</para>
    /// <para>Голова относительных списков, которые получают узел.</para>
    /// </param>
    /// <param name="node">
    /// <para>The node to attach; it must not be in any of the lists yet.</para>
    /// <para>Присоединяемый узел; его ещё не должно быть ни в одном из списков.</para>
    /// </param>
    public static void AppendToLists(
        AbsoluteCircularDoublyLinkedListMethods<uint> absoluteCircular,
        AbsoluteOpenDoublyLinkedListMethods<uint> absoluteOpen,
        RelativeCircularDoublyLinkedListMethods<uint> relativeCircular,
        RelativeOpenDoublyLinkedListMethods<uint> relativeOpen,
        uint list,
        uint node)
    {
        absoluteCircular.AttachAsLast(node);
        absoluteOpen.AttachAsLast(node);
        relativeCircular.AttachAsLast(list, node);
        relativeOpen.AttachAsLast(list, node);
    }
}

/// <summary>
/// <para>A size balanced tree derived outside the package, which proves that derived trees can still read the protected attach counter.</para>
/// <para>Дерево, сбалансированное по размеру, производное вне пакета, которое доказывает, что производные деревья всё ещё могут читать защищённый счётчик присоединений.</para>
/// </summary>
internal abstract class SizeBalancedTreeConsumer : SizeBalancedTreeMethods<uint>
{
    /// <summary>
    /// <para>The attach counter of the base tree.</para>
    /// <para>Счётчик присоединений базового дерева.</para>
    /// </summary>
    /// <value>
    /// <para>1 after an odd number of attaches and 0 after an even number of attaches.</para>
    /// <para>1 после нечётного числа присоединений и 0 после чётного числа присоединений.</para>
    /// </value>
    protected int AttachCount => attachCount;
}
