namespace Platform::Collections::Methods::Lists
{
    template <class TSelf, typename ...> class DoublyLinkedListMethodsBase;

    /// <summary>
    /// <para>Provides operations on the links of a doubly linked list stored by a derived class.</para>
    /// <para>Предоставляет операции над связями двусвязного списка, который хранит производный класс.</para>
    /// </summary>
    /// <remarks>
    /// <para>Based on doubly linked list implementation, https://en.wikipedia.org/wiki/Doubly_linked_list. Linked lists were developed in 1955–1956 by Allen Newell, Cliff Shaw and Herbert A. Simon for their Information Processing Language (IPL), see "Programming the logic theory machine" by Allen Newell and J. C. Shaw, Proceedings of the Western Joint Computer Conference, 230–240 (1957), https://doi.org/10.1145/1455567.1455606.</para>
    /// <para>Связные списки разработали в 1955–1956 годах Аллен Ньюэлл, Клифф Шоу и Герберт Саймон для своего языка обработки информации (IPL).</para>
    /// </remarks>
    template <class TSelf, typename TElement> class DoublyLinkedListMethodsBase<TSelf, TElement> : public GenericCollectionMethodsBase<TSelf, TElement> 
    {
    };
}
