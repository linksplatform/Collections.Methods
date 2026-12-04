namespace Platform::Collections::Methods
{
    using namespace Platform::Interfaces;

    template <typename TSelf, typename ...> class GenericCollectionMethodsBase;

    /// <summary>
    /// <para>Provides the common base for the methods of the collections (doubly linked lists and binary trees) whose elements are identified by unsigned integer indices and whose storage belongs to a derived class.</para>
    /// <para>Предоставляет общую основу для методов коллекций (двусвязных списков и двоичных деревьев), элементы которых обозначаются беззнаковыми целочисленными индексами, а хранилище принадлежит производному классу.</para>
    /// </summary>
    /// <remarks>
    /// <para>The methods use the curiously recurring template pattern: the class inherits Polymorph&lt;TSelf&gt;, whose object() returns this object as <typeparamref name="TSelf"/>, so the methods call the storage accessors of the derived class without virtual calls. The methods do not allocate memory, and the index zero is reserved and means that there is no element.</para>
    /// <para>Методы используют идиому рекурсивного шаблона (CRTP, curiously recurring template pattern): класс наследует Polymorph&lt;TSelf&gt;, метод object() которого возвращает этот объект как <typeparamref name="TSelf"/>, поэтому методы вызывают методы доступа к хранилищу производного класса без виртуальных вызовов. Методы не выделяют память, а индекс ноль зарезервирован и означает, что элемента нет.</para>
    /// </remarks>
    /// <typeparam name="TSelf">
    /// <para>The most derived class, which stores the elements and implements their accessors.</para>
    /// <para>Самый производный класс, который хранит элементы и реализует методы доступа к ним.</para>
    /// </typeparam>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов; ноль означает, что элемента нет.</para>
    /// </typeparam>
    template <typename TSelf, typename TElement> class GenericCollectionMethodsBase<TSelf, TElement> : public Polymorph<TSelf>
    {
    };
}
