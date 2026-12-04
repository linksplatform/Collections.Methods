using System.Numerics;

namespace Platform.Collections.Methods.Tests
{
    /// <summary>
    /// <para>Read-only view of a test tree that balance checks use to walk its shape.</para>
    /// <para>Представление тестового дерева только для чтения, используемое проверками балансировки для обхода его формы.</para>
    /// </summary>
    public interface IInspectableTree<TElement> where TElement : IUnsignedNumber<TElement>
    {
        TElement LeftOf(TElement node);

        TElement RightOf(TElement node);

        TElement SizeOf(TElement node);
    }
}
