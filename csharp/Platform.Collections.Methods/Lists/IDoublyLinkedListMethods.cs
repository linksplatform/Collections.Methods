using System.Numerics;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Defines the accessors of the links of a doubly linked list stored by a structure, for the methods of the lists with static polymorphism.</para>
    /// <para>Определяет методы доступа к ссылкам двусвязного списка, который хранит структура, для методов списков со статическим полиморфизмом.</para>
    /// </summary>
    /// <remarks>
    /// <para>A structure implements the accessors as public methods, and the generic extension methods call them directly, so they can be inlined; <see cref="DoublyLinkedListMethodsBase{TElement}"/> declares the same accessors as abstract methods for dynamic polymorphism.</para>
    /// <para>Структура реализует методы доступа как открытые методы, а обобщённые методы расширения вызывают их напрямую, поэтому они могут быть встроены; <see cref="DoublyLinkedListMethodsBase{TElement}"/> объявляет те же методы доступа как абстрактные для динамического полиморфизма.</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public interface IDoublyLinkedListMethods<TElement> where TElement : IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>Gets the element that is linked as the previous one to the specified element.</para>
        /// <para>Возвращает элемент, связанный с указанным элементом как предыдущий.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the element whose link to the previous element is read.</para>
        /// <para>Индекс элемента, ссылка которого на предыдущий элемент считывается.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the previous element; zero if there is none (the element is the first one of an open list or is not attached to a list). In a circular list the first element returns the last one.</para>
        /// <para>Индекс предыдущего элемента; ноль, если его нет (элемент является первым в незамкнутом списке или не присоединён к списку). В кольцевом списке для первого элемента возвращается последний.</para>
        /// </returns>
        TElement GetPrevious(TElement element);

        /// <summary>
        /// <para>Gets the element that is linked as the next one to the specified element.</para>
        /// <para>Возвращает элемент, связанный с указанным элементом как следующий.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the element whose link to the next element is read.</para>
        /// <para>Индекс элемента, ссылка которого на следующий элемент считывается.</para>
        /// </param>
        /// <returns>
        /// <para>The index of the next element; zero if there is none (the element is the last one of an open list or is not attached to a list). In a circular list the last element returns the first one.</para>
        /// <para>Индекс следующего элемента; ноль, если его нет (элемент является последним в незамкнутом списке или не присоединён к списку). В кольцевом списке для последнего элемента возвращается первый.</para>
        /// </returns>
        TElement GetNext(TElement element);

        /// <summary>
        /// <para>Stores the link from the specified element to its previous element. Only the link of <paramref name="element"/> changes; the links of <paramref name="previous"/> are not updated.</para>
        /// <para>Сохраняет ссылку указанного элемента на его предыдущий элемент. Изменяется только ссылка <paramref name="element"/>; ссылки <paramref name="previous"/> не обновляются.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the element whose link to the previous element is written.</para>
        /// <para>Индекс элемента, ссылка которого на предыдущий элемент записывается.</para>
        /// </param>
        /// <param name="previous">
        /// <para>The index of the new previous element, or zero to clear the link.</para>
        /// <para>Индекс нового предыдущего элемента или ноль, чтобы очистить ссылку.</para>
        /// </param>
        void SetPrevious(TElement element, TElement previous);

        /// <summary>
        /// <para>Stores the link from the specified element to its next element. Only the link of <paramref name="element"/> changes; the links of <paramref name="next"/> are not updated.</para>
        /// <para>Сохраняет ссылку указанного элемента на его следующий элемент. Изменяется только ссылка <paramref name="element"/>; ссылки <paramref name="next"/> не обновляются.</para>
        /// </summary>
        /// <param name="element">
        /// <para>The index of the element whose link to the next element is written.</para>
        /// <para>Индекс элемента, ссылка которого на следующий элемент записывается.</para>
        /// </param>
        /// <param name="next">
        /// <para>The index of the new next element, or zero to clear the link.</para>
        /// <para>Индекс нового следующего элемента или ноль, чтобы очистить ссылку.</para>
        /// </param>
        void SetNext(TElement element, TElement next);
    }
}
