namespace Platform::Collections::Methods::Lists
{
    template <class TSelf, typename ...> class DoublyLinkedListMethodsBase;

    /// <summary>
    /// <para>Provides the base for the methods of doubly linked lists whose elements are identified by unsigned integer indices and whose links to the previous and next elements are stored by the derived class.</para>
    /// <para>Предоставляет основу для методов двусвязных списков, элементы которых обозначаются беззнаковыми целочисленными индексами, а ссылки на предыдущий и следующий элементы хранит производный класс.</para>
    /// </summary>
    /// <remarks>
    /// <para>Based on the <a href="https://en.wikipedia.org/wiki/Doubly_linked_list">doubly linked list</a>. The derived class <typeparamref name="TSelf"/> implements GetPrevious(element), GetNext(element), SetPrevious(element, previous) and SetNext(element, next), which read and write only the links of the specified element; the methods call them through this->object(). The index zero is reserved and means "no element".</para>
    /// <para>Основано на <a href="https://en.wikipedia.org/wiki/Doubly_linked_list">двусвязном списке</a>. Производный класс <typeparamref name="TSelf"/> реализует GetPrevious(element), GetNext(element), SetPrevious(element, previous) и SetNext(element, next), которые читают и записывают только ссылки указанного элемента; методы вызывают их через this->object(). Индекс ноль зарезервирован и означает «нет элемента».</para>
    /// <para>Linked lists were developed in 1955–1956 by Allen Newell, Cliff Shaw and Herbert A. Simon for their Information Processing Language (IPL), see <a href="https://doi.org/10.1145/1455567.1455606">"Programming the logic theory machine"</a> by Allen Newell and J. C. Shaw, Proceedings of the Western Joint Computer Conference, 230–240 (1957).</para>
    /// <para>Связные списки разработали в 1955–1956 годах Аллен Ньюэлл, Клифф Шоу и Герберт Саймон для своего языка обработки информации (IPL), см. <a href="https://doi.org/10.1145/1455567.1455606">«Programming the logic theory machine»</a> Аллена Ньюэлла и Дж. К. Шоу, Proceedings of the Western Joint Computer Conference, 230–240 (1957).</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the links of the elements and implements their accessors.</para>
    /// <para>Самый производный класс, который хранит ссылки элементов и реализует методы доступа к ним.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <class TSelf, typename TElement> class DoublyLinkedListMethodsBase<TSelf, TElement> : public GenericCollectionMethodsBase<TSelf, TElement> 
    {
    };
}
