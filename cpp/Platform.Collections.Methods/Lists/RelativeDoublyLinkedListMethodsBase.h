namespace Platform::Collections::Methods::Lists
{
    template <class TSelf, typename ...> class RelativeDoublyLinkedListMethodsBase;

    /// <summary>
    /// <para>Provides the base for the methods of relative doubly linked lists: many lists share one storage of elements, and each list keeps its first element, last element and size at its head element, so every operation takes the head element that identifies the list.</para>
    /// <para>Предоставляет основу для методов относительных двусвязных списков: множество списков используют одно хранилище элементов, и каждый список хранит свой первый элемент, последний элемент и размер в своём головном элементе, поэтому каждая операция принимает головной элемент, обозначающий список.</para>
    /// </summary>
    /// <remarks>
    /// <para>In addition to the links of the elements, the derived class <typeparamref name="TSelf"/> implements GetFirst(headElement), SetFirst(headElement, element), GetLast(headElement), SetLast(headElement, element), GetSize(headElement) and SetSize(headElement, size). An empty list has the first and the last element equal to zero.</para>
    /// <para>Помимо ссылок элементов производный класс <typeparamref name="TSelf"/> реализует GetFirst(headElement), SetFirst(headElement, element), GetLast(headElement), SetLast(headElement, element), GetSize(headElement) и SetSize(headElement, size). У пустого списка первый и последний элементы равны нулю.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the links of the elements and, for every head element, the first element, last element and size of its list.</para>
    /// <para>Самый производный класс, который хранит ссылки элементов и для каждого головного элемента первый элемент, последний элемент и размер его списка.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element and head indices and of the list sizes; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <class TSelf, typename TElement> class RelativeDoublyLinkedListMethodsBase<TSelf, TElement> : public DoublyLinkedListMethodsBase<TSelf, TElement>
    {
        /// <summary>
        /// <para>Increases the stored size of the list that belongs to the specified head element by one.</para>
        /// <para>Увеличивает на единицу сохранённый размер списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, обозначающий список.</para>
        /// </param>
        protected: void IncrementSize(TElement headElement) { this->object().SetSize(headElement, this->object().GetSize(headElement) + 1); }

        /// <summary>
        /// <para>Decreases the stored size of the list that belongs to the specified head element by one.</para>
        /// <para>Уменьшает на единицу сохранённый размер списка, принадлежащего указанному головному элементу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, обозначающий список.</para>
        /// </param>
        protected: void DecrementSize(TElement headElement) { this->object().SetSize(headElement, this->object().GetSize(headElement) - 1); }
    };
}
