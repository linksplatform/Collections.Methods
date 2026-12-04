using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Defines the accessors of a single list whose first element, last element and size are stored by the structure itself, for the methods of the lists with static polymorphism.</para>
    /// <para>Определяет методы доступа единственного списка, первый элемент, последний элемент и размер которого хранит сама структура, для методов списков со статическим полиморфизмом.</para>
    /// </summary>
    /// <remarks>
    /// <para><see cref="AbsoluteDoublyLinkedListMethodsBase{TElement}"/> declares the same accessors as abstract methods for dynamic polymorphism.</para>
    /// <para><see cref="AbsoluteDoublyLinkedListMethodsBase{TElement}"/> объявляет те же методы доступа как абстрактные для динамического полиморфизма.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public interface IAbsoluteDoublyLinkedListMethods<TElement> : IDoublyLinkedListMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Gets the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The index of the first element, or zero if the list is empty.</para>
        /// <para>Индекс первого элемента или ноль, если список пуст.</para>
        /// </returns>
        TElement GetFirst();

        /// <summary>
        /// <para>Gets the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The index of the last element, or zero if the list is empty.</para>
        /// <para>Индекс последнего элемента или ноль, если список пуст.</para>
        /// </returns>
        TElement GetLast();

        /// <summary>
        /// <para>Gets the number of elements in the list.</para>
        /// <para>Возвращает количество элементов в списке.</para>
        /// </summary>
        /// <returns>
        /// <para>The stored number of elements in the list.</para>
        /// <para>Сохранённое количество элементов в списке.</para>
        /// </returns>
        TElement GetSize();

        /// <summary>
        /// <para>Stores the first element of the list.</para>
        /// <para>Сохраняет первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the new first element, or zero when the list becomes empty.</para>
        /// <para>Индекс нового первого элемента или ноль, когда список становится пустым.</para>
        /// </param>
        void SetFirst(TElement element);

        /// <summary>
        /// <para>Stores the last element of the list.</para>
        /// <para>Сохраняет последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the new last element, or zero when the list becomes empty.</para>
        /// <para>Индекс нового последнего элемента или ноль, когда список становится пустым.</para>
        /// </param>
        void SetLast(TElement element);

        /// <summary>
        /// <para>Stores the number of elements in the list.</para>
        /// <para>Сохраняет количество элементов в списке.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое количество элементов в списке.</para>
        /// </param>
        void SetSize(TElement size);
    }
}
