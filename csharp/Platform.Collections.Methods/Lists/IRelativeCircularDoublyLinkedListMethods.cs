using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Marks a structure that stores a relative circular doubly linked list, where the last element of each list links forward to its first one and the first element links back to the last one; the methods of <see cref="RelativeCircularDoublyLinkedListExtensions"/> attach and detach its elements.</para>
    /// <para>Отмечает структуру, которая хранит элементы относительного кольцевого двусвязного списка, где последний элемент каждого списка ссылается вперёд на его первый, а первый — назад на последний; методы <see cref="RelativeCircularDoublyLinkedListExtensions"/> присоединяют и отсоединяют его элементы.</para>
    /// </summary>
    /// <remarks>
    /// <para>The interface adds no members: like the choice of a base class in C++, it chooses which algorithm serves the accessors of <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>. The abstract class <see cref="RelativeCircularDoublyLinkedListMethods{TElement}"/> is the same list with dynamic polymorphism.</para>
    /// <para>Интерфейс не добавляет членов: как выбор базового класса в C++, он выбирает, какой алгоритм обслуживает методы доступа <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>. Абстрактный класс <see cref="RelativeCircularDoublyLinkedListMethods{TElement}"/> — тот же список с динамическим полиморфизмом.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element and head indices and of the list sizes; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public interface IRelativeCircularDoublyLinkedListMethods<TElement> : IRelativeDoublyLinkedListMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
    }
}
