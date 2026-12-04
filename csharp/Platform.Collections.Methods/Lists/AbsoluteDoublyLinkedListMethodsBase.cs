using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the base for the methods of an absolute doubly linked list: a single list whose first element, last element and size are stored by the derived class itself (for example, in its fields or in a storage header) rather than by any element.</para>
    /// <para>Предоставляет основу для методов абсолютного двусвязного списка: единственного списка, первый элемент, последний элемент и размер которого хранит сам производный класс (например, в своих полях или в заголовке хранилища), а не какой-либо элемент.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
    /// </typeparam>
    /// <seealso cref="DoublyLinkedListMethodsBase{TElement}"/>
    public abstract class AbsoluteDoublyLinkedListMethodsBase<TElement> : DoublyLinkedListMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Gets the first element of the list.</para>
        /// <para>Возвращает первый элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The index of the first element, or zero if the list is empty.</para>
        /// <para>Индекс первого элемента или ноль, если список пуст.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetFirst();

        /// <summary>
        /// <para>Gets the last element of the list.</para>
        /// <para>Возвращает последний элемент списка.</para>
        /// </summary>
        /// <returns>
        /// <para>The index of the last element, or zero if the list is empty.</para>
        /// <para>Индекс последнего элемента или ноль, если список пуст.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetLast();

        /// <summary>
        /// <para>Gets the number of elements in the list.</para>
        /// <para>Возвращает количество элементов в списке.</para>
        /// </summary>
        /// <returns>
        /// <para>The stored number of elements in the list.</para>
        /// <para>Сохранённое количество элементов в списке.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetSize();

        /// <summary>
        /// <para>Stores the first element of the list.</para>
        /// <para>Сохраняет первый элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the new first element, or zero when the list becomes empty.</para>
        /// <para>Индекс нового первого элемента или ноль, когда список становится пустым.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetFirst(TElement element);

        /// <summary>
        /// <para>Stores the last element of the list.</para>
        /// <para>Сохраняет последний элемент списка.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the new last element, or zero when the list becomes empty.</para>
        /// <para>Индекс нового последнего элемента или ноль, когда список становится пустым.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetLast(TElement element);

        /// <summary>
        /// <para>Stores the number of elements in the list.</para>
        /// <para>Сохраняет количество элементов в списке.</para>
        /// </summary>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое количество элементов в списке.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetSize(TElement size);

        /// <summary>
        /// <para>Increases the stored size of the list by one.</para>
        /// <para>Увеличивает сохранённый размер списка на единицу.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void IncrementSize() => SetSize((GetSize()) + TElement.One);

        /// <summary>
        /// <para>Decreases the stored size of the list by one.</para>
        /// <para>Уменьшает сохранённый размер списка на единицу.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void DecrementSize() => SetSize((GetSize()) - TElement.One);
    }
}
