using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the helper methods that every kind of a relative doubly linked list stored by a structure uses, as <see cref="RelativeDoublyLinkedListMethodsBase{TElement}"/> provides them to its derived classes.</para>
    /// <para>Предоставляет вспомогательные методы, которые использует любой вид относительного двусвязного списка, хранимого структурой, как <see cref="RelativeDoublyLinkedListMethodsBase{TElement}"/> предоставляет их своим производным классам.</para>
    /// </summary>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public static class RelativeDoublyLinkedListExtensions
    {
        /// <summary>
        /// <para>Increases the stored size of the list of the head element by one.</para>
        /// <para>Увеличивает сохранённый размер списка головного элемента на единицу.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the list; it is passed by reference, so a structure that keeps the size in its own field sees the change.</para>
        /// <para>Структура списка; она передаётся по ссылке, поэтому структура, хранящая размер в своём поле, видит изменение.</para>
        /// </param>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void IncrementSize<TSelf, TElement>(ref this TSelf list, TElement headElement)
            where TSelf : struct, IRelativeDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => list.SetSize(headElement, list.GetSize(headElement) + TElement.One);

        /// <summary>
        /// <para>Decreases the stored size of the list of the head element by one.</para>
        /// <para>Уменьшает сохранённый размер списка головного элемента на единицу.</para>
        /// </summary>
        /// <typeparam name="TSelf">
        /// <para>The structure that stores the list and implements <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>.</para>
        /// <para>Структура, которая хранит список и реализует <see cref="IRelativeDoublyLinkedListMethods{TElement}"/>.</para>
        /// </typeparam>
        /// <typeparam name="TElement">
        /// <para>The unsigned integer type of the element indices and of the list size.</para>
        /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка.</para>
        /// </typeparam>
        /// <param name="list">
        /// <para>The structure of the list; it is passed by reference, so a structure that keeps the size in its own field sees the change.</para>
        /// <para>Структура списка; она передаётся по ссылке, поэтому структура, хранящая размер в своём поле, видит изменение.</para>
        /// </param>
        /// <param name="headElement">
        /// <para>The index of the head element that identifies the list.</para>
        /// <para>Индекс головного элемента, обозначающего список.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DecrementSize<TSelf, TElement>(ref this TSelf list, TElement headElement)
            where TSelf : struct, IRelativeDoublyLinkedListMethods<TElement>
            where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
            => list.SetSize(headElement, list.GetSize(headElement) - TElement.One);
    }
}
