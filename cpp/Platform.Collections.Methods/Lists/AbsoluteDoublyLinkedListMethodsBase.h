namespace Platform::Collections::Methods::Lists
{
    template <class TSelf, typename ...> class AbsoluteDoublyLinkedListMethodsBase;

    /// <summary>
    /// <para>Provides the base for the methods of an absolute doubly linked list: a single list whose first element, last element and size are stored once by the derived class, not at any element.</para>
    /// <para>Предоставляет основу для методов абсолютного двусвязного списка: единственного списка, первый элемент, последний элемент и размер которого хранятся производным классом в одном месте, а не в каком-либо элементе.</para>
    /// </summary>
    /// <remarks>
    /// <para>In addition to the links of the elements, the derived class <typeparamref name="TSelf"/> implements GetFirst(), SetFirst(element), GetLast(), SetLast(element), GetSize() and SetSize(size). An empty list has the first and the last element equal to zero.</para>
    /// <para>Помимо ссылок элементов производный класс <typeparamref name="TSelf"/> реализует GetFirst(), SetFirst(element), GetLast(), SetLast(element), GetSize() и SetSize(size). У пустого списка первый и последний элементы равны нулю.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the links of the elements and the first element, last element and size of the list.</para>
    /// <para>Самый производный класс, который хранит ссылки элементов, а также первый элемент, последний элемент и размер списка.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices and of the list size; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и размера списка; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <class TSelf, typename TElement> class AbsoluteDoublyLinkedListMethodsBase<TSelf, TElement> : public DoublyLinkedListMethodsBase<TSelf, TElement>
    {
        /// <summary>
        /// <para>Increases the stored size of the list by one.</para>
        /// <para>Увеличивает на единицу сохранённый размер списка.</para>
        /// </summary>
        protected: void IncrementSize() { this->object().SetSize(this->object().GetSize() + 1); }

        /// <summary>
        /// <para>Decreases the stored size of the list by one.</para>
        /// <para>Уменьшает на единицу сохранённый размер списка.</para>
        /// </summary>
        protected: void DecrementSize() { this->object().SetSize(this->object().GetSize() - 1); }
    };
}
