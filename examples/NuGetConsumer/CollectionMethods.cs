using System.Text;
using Platform.Collections.Methods.Lists;
using Platform.Collections.Methods.Trees;

public static class CollectionMethods
{
    public static (uint SourceRoot, uint DestinationRoot) MoveNode(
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

    public static string FormatTree(SizedBinaryTreeMethodsBase<uint> tree, uint root)
    {
        var output = new StringBuilder();
        tree.PrintNodes(node: root, sb: output);
        return output.ToString();
    }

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

internal abstract class SizeBalancedTreeConsumer : SizeBalancedTreeMethods<uint>
{
    protected int AttachCount => attachCount;
}
