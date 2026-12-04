using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Marks a structure that stores an absolute open doubly linked list, where the first element has no previous element and the last element has no next one; the methods of <see cref="AbsoluteOpenDoublyLinkedListExtensions"/> attach and detach its elements.</para>
    /// <para>Отмечает структуру, которая хранит элементы абсолютного незамкнутого двусвязного списка, где у первого элемента нет предыдущего, а у последнего — следующего; методы <see cref="AbsoluteOpenDoublyLinkedListExtensions"/> присоединяют и отсоединяют его элементы.</para>
    /// </summary>
    /// <remarks>
    /// <para>The interface adds no members: like the choice of a base class in C++, it chooses which algorithm serves the accessors of <see cref="IAbsoluteDoublyLinkedListMethods{TElement}"/>. The abstract class <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/> is the same list with dynamic polymorphism.</para>
    /// <para>Интерфейс не добавляет членов: как выбор базового класса в C++, он выбирает, какой алгоритм обслуживает методы доступа <see cref="IAbsoluteDoublyLinkedListMethods{TElement}"/>. Абстрактный класс <see cref="AbsoluteOpenDoublyLinkedListMethods{TElement}"/> — тот же список с динамическим полиморфизмом.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public interface IAbsoluteOpenDoublyLinkedListMethods<TElement> : IAbsoluteDoublyLinkedListMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
    }
}
