using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the base for the methods of relative doubly linked lists: many lists share one storage of elements, and each list keeps its first element, last element and size at its head element (for example, the record that owns the list), so every operation takes the head that identifies the list.</para>
    /// <para>Предоставляет основу для методов относительных двусвязных списков: множество списков используют одно хранилище элементов, и каждый список хранит свой первый элемент, последний элемент и размер в своём головном элементе (например, в записи, которой принадлежит список), поэтому каждая операция принимает головной элемент, обозначающий список.</para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element and head indices and of the list sizes; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.</para>
    /// </typeparam>
    /// <seealso cref="DoublyLinkedListMethodsBase{TElement}"/>
    public abstract class RelativeDoublyLinkedListMethodsBase<TElement> : DoublyLinkedListMethodsBase<TElement> where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Gets the first element of the list that belongs to the specified head element.</para>
        /// <para>Возвращает первый элемент списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the first element of the list, or zero if the list is empty.</para>
        /// <para>Индекс первого элемента списка или ноль, если список пуст.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetFirst(TElement headElement);

        /// <summary>
        /// <para>Gets the last element of the list that belongs to the specified head element.</para>
        /// <para>Возвращает последний элемент списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the last element of the list, or zero if the list is empty.</para>
        /// <para>Индекс последнего элемента списка или ноль, если список пуст.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetLast(TElement headElement);

        /// <summary>
        /// <para>Gets the number of elements in the list that belongs to the specified head element.</para>
        /// <para>Возвращает количество элементов в списке, принадлежащем указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <returns>
        /// <para>The number of elements stored for the list of the head element.</para>
        /// <para>Количество элементов, сохранённое для списка головного элемента.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetSize(TElement headElement);

        /// <summary>
        /// <para>Stores the first element of the list that belongs to the specified head element.</para>
        /// <para>Сохраняет первый элемент списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the new first element, or zero when the list becomes empty.</para>
        /// <para>Индекс нового первого элемента или ноль, когда список становится пустым.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetFirst(TElement headElement, TElement element);

        /// <summary>
        /// <para>Stores the last element of the list that belongs to the specified head element.</para>
        /// <para>Сохраняет последний элемент списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The index of the new last element, or zero when the list becomes empty.</para>
        /// <para>Индекс нового последнего элемента или ноль, когда список становится пустым.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetLast(TElement headElement, TElement element);

        /// <summary>
        /// <para>Stores the number of elements in the list that belongs to the specified head element.</para>
        /// <para>Сохраняет количество элементов в списке, принадлежащем указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        /// <param name="size">
        /// <para>The new number of elements in the list.</para>
        /// <para>Новое количество элементов в списке.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetSize(TElement headElement, TElement size);

        /// <summary>
        /// <para>Increases the stored size of the list that belongs to the specified head element by one.</para>
        /// <para>Увеличивает на единицу сохранённый размер списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void IncrementSize(TElement headElement) => SetSize(headElement, (GetSize(headElement)) + TElement.One);

        /// <summary>
        /// <para>Decreases the stored size of the list that belongs to the specified head element by one.</para>
        /// <para>Уменьшает на единицу сохранённый размер списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void DecrementSize(TElement headElement) => SetSize(headElement, (GetSize(headElement)) - TElement.One);
    }
}
