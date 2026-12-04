namespace Platform::Collections::Methods::Lists
{
    template <class TSelf, typename ...> class RelativeCircularDoublyLinkedListMethods;

    /// <summary>
    /// <para>Provides the methods that attach elements to and detach them from a relative circular doubly linked list.</para>
    /// <para>Предоставляет методы, которые присоединяют элементы к относительному кольцевому двусвязному списку и отсоединяют их от него.</para>
    /// </summary>
    /// <remarks>
    /// <para>The list is circular: the next element of the last element is the first element, and the previous element of the first element is the last element. The methods only relink the elements: an attached element must not belong to any list, and a detached element must belong to the list that belongs to the head element.</para>
    /// <para>Список кольцевой: следующим элементом последнего элемента является первый элемент, а предыдущим элементом первого элемента является последний элемент. Методы только меняют ссылки элементов: присоединяемый элемент не должен принадлежать ни одному списку, а отсоединяемый элемент должен принадлежать списку, принадлежащему головному элементу.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the links of the elements and, for every head element, the first element, last element and size of its list.</para>
    /// <para>Самый производный класс, который хранит ссылки элементов и для каждого головного элемента первый элемент, последний элемент и размер его списка.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element and head indices and of the list sizes; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов и головных элементов, а также размеров списков; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <class TSelf, typename TElement> class RelativeCircularDoublyLinkedListMethods<TSelf, TElement> : public RelativeDoublyLinkedListMethodsBase<TSelf, TElement>
    {
        /// <summary>
        /// <para>Inserts the new element into the list that belongs to the head element, immediately before the base element, makes the new element the first element if the base element was the first one, and increases the size of the list by one.</para>
        /// <para>Вставляет новый элемент в список, принадлежащий головному элементу, непосредственно перед базовым элементом, делает новый элемент первым, если базовый элемент был первым, и увеличивает размер списка на единицу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, обозначающий список.</para>
        /// </param>
        /// <param name="baseElement">
        /// <para>The element of the list before which the new element is inserted.</para>
        /// <para>Элемент списка, перед которым вставляется новый элемент.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The element to insert; it must not belong to any list.</para>
        /// <para>Вставляемый элемент; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public: void AttachBefore(TElement headElement, TElement baseElement, TElement newElement)
        {
            auto baseElementPrevious = this->object().GetPrevious(baseElement);
            this->object().SetPrevious(newElement, baseElementPrevious);
            this->object().SetNext(newElement, baseElement);
            if (baseElement == this->object().GetFirst(headElement))
            {
                this->object().SetFirst(headElement, newElement);
            }
            this->object().SetNext(baseElementPrevious, newElement);
            this->object().SetPrevious(baseElement, newElement);
            this->object().IncrementSize(headElement);
        }

        /// <summary>
        /// <para>Inserts the new element into the list that belongs to the head element, immediately after the base element, makes the new element the last element if the base element was the last one, and increases the size of the list by one.</para>
        /// <para>Вставляет новый элемент в список, принадлежащий головному элементу, непосредственно после базового элемента, делает новый элемент последним, если базовый элемент был последним, и увеличивает размер списка на единицу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, обозначающий список.</para>
        /// </param>
        /// <param name="baseElement">
        /// <para>The element of the list after which the new element is inserted.</para>
        /// <para>Элемент списка, после которого вставляется новый элемент.</para>
        /// </param>
        /// <param name="newElement">
        /// <para>The element to insert; it must not belong to any list.</para>
        /// <para>Вставляемый элемент; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public: void AttachAfter(TElement headElement, TElement baseElement, TElement newElement)
        {
            auto baseElementNext = this->object().GetNext(baseElement);
            this->object().SetPrevious(newElement, baseElement);
            this->object().SetNext(newElement, baseElementNext);
            if (baseElement == this->object().GetLast(headElement))
            {
                this->object().SetLast(headElement, newElement);
            }
            this->object().SetPrevious(baseElementNext, newElement);
            this->object().SetNext(baseElement, newElement);
            this->object().IncrementSize(headElement);
        }

        /// <summary>
        /// <para>Attaches the element as the first element of the list that belongs to the head element. If the list is empty, the element becomes its first and last element and links to itself in both directions; otherwise the element is inserted before the current first element. The size of the list increases by one.</para>
        /// <para>Присоединяет элемент в качестве первого элемента списка, принадлежащего головному элементу. Если список пуст, элемент становится его первым и последним элементом и ссылается на себя в обоих направлениях; иначе элемент вставляется перед текущим первым элементом. Размер списка увеличивается на единицу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, обозначающий список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The element to attach; it must not belong to any list.</para>
        /// <para>Присоединяемый элемент; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public: void AttachAsFirst(TElement headElement, TElement element)
        {
            auto first = this->object().GetFirst(headElement);
            if (first == 0)
            {
                this->object().SetFirst(headElement, element);
                this->object().SetLast(headElement, element);
                this->object().SetPrevious(element, element);
                this->object().SetNext(element, element);
                this->object().IncrementSize(headElement);
            }
            else
            {
                this->object().AttachBefore(headElement, first, element);
            }
        }

        /// <summary>
        /// <para>Attaches the element as the last element of the list that belongs to the head element: into an empty list as with AttachAsFirst, otherwise after the current last element. The size of the list increases by one.</para>
        /// <para>Присоединяет элемент в качестве последнего элемента списка, принадлежащего головному элементу: к пустому списку так же, как AttachAsFirst, иначе после текущего последнего элемента. Размер списка увеличивается на единицу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, обозначающий список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The element to attach; it must not belong to any list.</para>
        /// <para>Присоединяемый элемент; он не должен принадлежать ни одному списку.</para>
        /// </param>
        public: void AttachAsLast(TElement headElement, TElement element)
        {
            auto last = this->object().GetLast(headElement);
            if (last == 0)
            {
                this->object().AttachAsFirst(headElement, element);
            }
            else
            {
                this->object().AttachAfter(headElement, last, element);
            }
        }

        /// <summary>
        /// <para>Detaches the element from the list that belongs to the head element: links its previous and next elements to each other, updates the first and the last element of the list when the element was one of them (the list becomes empty when the element was its only element), resets both links of the element to zero and decreases the size of the list by one.</para>
        /// <para>Отсоединяет элемент от списка, принадлежащего головному элементу: связывает его предыдущий и следующий элементы друг с другом, обновляет первый и последний элементы списка, если элемент был одним из них (список становится пустым, если элемент был его единственным элементом), обнуляет обе ссылки элемента и уменьшает размер списка на единицу.</para>
        /// </summary>
        /// <param name="headElement">
        /// <para>The head element that identifies the list.</para>
        /// <para>Головной элемент, обозначающий список.</para>
        /// </param>
        /// <param name="element">
        /// <para>The element to detach; it must belong to the list that belongs to the head element.</para>
        /// <para>Отсоединяемый элемент; он должен принадлежать списку, принадлежащему головному элементу.</para>
        /// </param>
        public: void Detach(TElement headElement, TElement element)
        {
            auto elementPrevious = this->object().GetPrevious(element);
            auto elementNext = this->object().GetNext(element);
            if (elementNext == element)
            {
                this->object().SetFirst(headElement, 0);
                this->object().SetLast(headElement, 0);
            }
            else
            {
                this->object().SetNext(elementPrevious, elementNext);
                this->object().SetPrevious(elementNext, elementPrevious);
                if (element == this->object().GetFirst(headElement))
                {
                    this->object().SetFirst(headElement, elementNext);
                }
                if (element == this->object().GetLast(headElement))
                {
                    this->object().SetLast(headElement, elementPrevious);
                }
            }
            this->object().SetPrevious(element, 0);
            this->object().SetNext(element, 0);
            this->object().DecrementSize(headElement);
        }
    };
}
