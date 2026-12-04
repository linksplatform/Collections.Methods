using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Marks a structure that stores an absolute circular doubly linked list, where the last element links forward to the first one and the first element links back to the last one; the methods of <see cref="AbsoluteCircularDoublyLinkedListExtensions"/> attach and detach its elements.</para>
    /// <para>Отмечает структуру, которая хранит элементы абсолютного кольцевого двусвязного списка, где последний элемент ссылается вперёд на первый, а первый — назад на последний; методы <see cref="AbsoluteCircularDoublyLinkedListExtensions"/> присоединяют и отсоединяют его элементы.</para>
    /// </summary>
    /// <remarks>
    /// <para>The interface adds no members: like the choice of a base class in C++, it chooses which algorithm serves the accessors of <see cref="IAbsoluteDoublyLinkedListMethods{TElement}"/>. The abstract class <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/> is the same list with dynamic polymorphism.</para>
    /// <para>Интерфейс не добавляет членов: как выбор базового класса в C++, он выбирает, какой алгоритм обслуживает методы доступа <see cref="IAbsoluteDoublyLinkedListMethods{TElement}"/>. Абстрактный класс <see cref="AbsoluteCircularDoublyLinkedListMethods{TElement}"/> — тот же список с динамическим полиморфизмом.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public interface IAbsoluteCircularDoublyLinkedListMethods<TElement> : IAbsoluteDoublyLinkedListMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
    }
}
