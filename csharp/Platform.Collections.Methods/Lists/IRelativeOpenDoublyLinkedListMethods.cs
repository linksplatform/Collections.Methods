using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Marks a structure that stores a relative open doubly linked list, where the first element of each list has no previous element and the last element has no next one; the methods of <see cref="RelativeOpenDoublyLinkedListExtensions"/> attach and detach its elements.</para>
    /// <para>Отмечает структуру, которая хранит элементы относительного незамкнутого двусвязного списка, где у первого элемента каждого списка нет предыдущего, а у последнего — следующего; методы <see cref="RelativeOpenDoublyLinkedListExtensions"/> присоединяют и отсоединяют его элементы.</para>
    /// </summary>
    /// <remarks>
    /// <para>The interface adds no members: like the choice of a base class in C++, it chooses which algorithm serves the accessors of <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>. The abstract class <see cref="RelativeOpenDoublyLinkedListMethods{TElement}"/> is the same list with dynamic polymorphism.</para>
    /// <para>Интерфейс не добавляет членов: как выбор базового класса в C++, он выбирает, какой алгоритм обслуживает методы доступа <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>. Абстрактный класс <see cref="RelativeOpenDoublyLinkedListMethods{TElement}"/> — тот же список с динамическим полиморфизмом.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element and head indices and of the list sizes; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public interface IRelativeOpenDoublyLinkedListMethods<TElement> : IRelativeDoublyLinkedListMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
    }
}
