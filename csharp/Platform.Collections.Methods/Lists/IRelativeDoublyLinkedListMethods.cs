using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Defines the accessors of many lists in one storage, each of which keeps its first element, last element and size at its head element, for the methods of the lists with static polymorphism.</para>
    /// <para>Определяет методы доступа множества списков в одном хранилище, каждый из которых хранит свой первый элемент, последний элемент и размер в своём головном элементе, для методов списков со статическим полиморфизмом.</para>
    /// </summary>
    /// <remarks>
    /// <para><see cref="RelativeDoublyLinkedListMethodsBase{TElement}"/> declares the same accessors as abstract methods for dynamic polymorphism.</para>
    /// <para><see cref="RelativeDoublyLinkedListMethodsBase{TElement}"/> объявляет те же методы доступа как абстрактные для динамического полиморфизма.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element and head indices and of the list sizes; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public interface IRelativeDoublyLinkedListMethods<TElement> : IDoublyLinkedListMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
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
        TElement GetFirst(TElement headElement);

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
        TElement GetLast(TElement headElement);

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
        TElement GetSize(TElement headElement);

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
        void SetFirst(TElement headElement, TElement element);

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
        void SetLast(TElement headElement, TElement element);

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
        void SetSize(TElement headElement, TElement size);
    }
}
