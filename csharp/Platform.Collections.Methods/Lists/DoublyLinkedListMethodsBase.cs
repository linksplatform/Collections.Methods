using System.Numerics;
using System.Runtime.CompilerServices;

namespace Platform.Collections.Methods.Lists
{
    /// <summary>
    /// <para>Provides the base for the methods of doubly linked lists whose elements are identified by unsigned integer indices and whose links to the previous and next elements are stored by a derived class.</para>
    /// <para>Предоставляет основу для методов двусвязных списков, элементы которых обозначаются беззнаковыми целочисленными индексами, а ссылки на предыдущий и следующий элементы хранит производный класс.</para>
    /// </summary>
    /// <remarks>
    /// <para>Based on <a href="https://en.wikipedia.org/wiki/Doubly_linked_list">doubly linked list</a> implementation. The methods do not allocate memory: a derived class maps every index to its own storage (for example, an array or a memory-mapped file) and implements the link accessors. The index zero is reserved and means "no element".</para>
    /// <para>Основано на реализации <a href="https://en.wikipedia.org/wiki/Doubly_linked_list">двусвязного списка</a>. Методы не выделяют память: производный класс сопоставляет каждый индекс своему хранилищу (например, массиву или отображаемому в память файлу) и реализует методы доступа к ссылкам. Индекс ноль зарезервирован и означает «нет элемента».</para>
    /// <para>Linked lists were developed in 1955–1956 by Allen Newell, Cliff Shaw and Herbert A. Simon for their Information Processing Language (IPL), see <a href="https://doi.org/10.1145/1455567.1455606">"Programming the logic theory machine"</a> by Allen Newell and J. C. Shaw, Proceedings of the Western Joint Computer Conference, 230–240 (1957).</para>
    /// <para>Связные списки разработали в 1955–1956 годах Аллен Ньюэлл, Клифф Шоу и Герберт Саймон для своего языка обработки информации (IPL), см. <a href="https://doi.org/10.1145/1455567.1455606">«Programming the logic theory machine»</a> Аллена Ньюэлла и Дж. К. Шоу, Proceedings of the Western Joint Computer Conference, 230–240 (1957).</para>
    /// </remarks>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the element indices; zero means that there is no element.</para>
    /// <para>Беззнаковый целочисленный тип индексов элементов; ноль означает, что элемента нет.</para>
    /// </typeparam>
    public abstract class DoublyLinkedListMethodsBase<TElement>  where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetPrevious(TElement element);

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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetNext(TElement element);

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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetPrevious(TElement element, TElement previous);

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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetNext(TElement element, TElement next);
    }
}
