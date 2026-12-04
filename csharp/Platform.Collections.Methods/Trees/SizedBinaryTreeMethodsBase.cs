//#define ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Platform.Numbers;

namespace Platform.Collections.Methods.Trees
{
    /// <summary>
    /// <para>
    /// Represents the base of the methods of binary search trees whose nodes are stored outside of the methods, are identified by indices and keep the sizes of their subtrees.
    /// </para>
    /// <para>
    /// Представляет основу методов двоичных деревьев поиска, узлы которых хранятся вне методов, обозначаются индексами и хранят размеры своих поддеревьев.
    /// </para>
    /// </summary>
    /// <typeparam name="TElement">
    /// <para>The unsigned integer type of the node indices; zero means no node.</para>
    /// <para>Беззнаковый целочисленный тип индексов узлов; ноль означает отсутствие узла.</para>
    /// </typeparam>
    /// <remarks>
    /// <para>
    /// A derived class gives access to the storage of the nodes (the left and the right links and the size) and compares the keys of the nodes.
    /// A tree is passed to the methods as the index of its root, and the methods that change the tree take a reference to it, because the root can change.
    /// The size of a node is the number of nodes in the subtree that starts at it, including the node itself.
    /// </para>
    /// <para>
    /// Производный класс предоставляет доступ к хранилищу узлов (левой и правой ссылкам и размеру) и сравнивает ключи узлов.
    /// Дерево передаётся в методы как индекс его корня, а методы, изменяющие дерево, принимают ссылку на него, потому что корень может измениться.
    /// Размер узла — это число узлов в поддереве, которое начинается с него, включая сам узел.
    /// </para>
    /// </remarks>
    [SuppressMessage("Major Code Smell", "S3874:\"out\" and \"ref\" parameters should not be used", Justification = "The trees and the lists are updated in place: a structure that stores one is passed by reference to keep the changes to its fields, and a root by reference to wherever its owner keeps it.")]
    public abstract class SizedBinaryTreeMethodsBase<TElement>   where TElement: IUnsignedNumber<TElement>, IComparisonOperators<TElement, TElement, bool>
    {
        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the left link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения левой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the left link of the node.</para>
        /// <para>Ссылка на левую ссылку узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract ref TElement GetLeftReference(TElement node);

        /// <summary>
        /// <para>
        /// Returns a reference to the storage of the right link of the node, so that the link can be read and replaced in place, for example by a rotation.
        /// </para>
        /// <para>
        /// Возвращает ссылку на место хранения правой ссылки узла, чтобы её можно было прочитать и заменить на месте, например при повороте.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The reference to the right link of the node.</para>
        /// <para>Ссылка на правую ссылку узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract ref TElement GetRightReference(TElement node);

        /// <summary>
        /// <para>
        /// Returns the value of the left link of the node: the left child, or zero if the node has no left child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="GetLeftOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение левой ссылки узла: левого потомка или ноль, если у узла нет левого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="GetLeftOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the left link of the node.</para>
        /// <para>Индекс, хранящийся в левой ссылке узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetLeft(TElement node);

        /// <summary>
        /// <para>
        /// Returns the value of the right link of the node: the right child, or zero if the node has no right child.
        /// In threaded trees the link can hold a thread instead of a child (see <see cref="GetRightOrDefault"/>).
        /// </para>
        /// <para>
        /// Возвращает значение правой ссылки узла: правого потомка или ноль, если у узла нет правого потомка.
        /// В прошитых деревьях ссылка может содержать нить вместо потомка (см. <see cref="GetRightOrDefault"/>).
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The index stored in the right link of the node.</para>
        /// <para>Индекс, хранящийся в правой ссылке узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetRight(TElement node);

        /// <summary>
        /// <para>
        /// Returns the stored size of the node: the number of nodes in the subtree that starts at it, including the node itself.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла: число узлов в поддереве, которое начинается с него, включая сам узел.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero (use <see cref="GetSizeOrZero"/> otherwise).</para>
        /// <para>Индекс узла; он не должен быть нулём (иначе используйте <see cref="GetSizeOrZero"/>).</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node.</para>
        /// <para>Размер поддерева, которое начинается с узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract TElement GetSize(TElement node);

        /// <summary>
        /// <para>
        /// Stores the value of the left link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение левой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="left">
        /// <para>The new left child, a thread in threaded trees, or zero for no left child.</para>
        /// <para>Новый левый потомок, нить в прошитых деревьях или ноль, если левого потомка нет.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetLeft(TElement node, TElement left);

        /// <summary>
        /// <para>
        /// Stores the value of the right link of the node.
        /// </para>
        /// <para>
        /// Сохраняет значение правой ссылки узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="right">
        /// <para>The new right child, a thread in threaded trees, or zero for no right child.</para>
        /// <para>Новый правый потомок, нить в прошитых деревьях или ноль, если правого потомка нет.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetRight(TElement node, TElement right);

        /// <summary>
        /// <para>
        /// Stores the size of the node.
        /// </para>
        /// <para>
        /// Сохраняет размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="size">
        /// <para>The number of nodes in the subtree that starts at the node, or zero for a node that is not in a tree.</para>
        /// <para>Число узлов в поддереве, которое начинается с узла, или ноль для узла, который не находится в дереве.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract void SetSize(TElement node, TElement size);

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is less than the key of the second node, so that the first node belongs to the left of the second one.
        /// </para>
        /// <para>
        /// Определяет, меньше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться слева от второго.
        /// </para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the first node goes before the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт перед вторым в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract bool FirstIsToTheLeftOfSecond(TElement first, TElement second);

        /// <summary>
        /// <para>
        /// Determines whether the key of the first node is greater than the key of the second node, so that the first node belongs to the right of the second one.
        /// </para>
        /// <para>
        /// Определяет, больше ли ключ первого узла, чем ключ второго узла, то есть должен ли первый узел находиться справа от второго.
        /// </para>
        /// </summary>
        /// <param name="first">
        /// <para>The index of the first node.</para>
        /// <para>Индекс первого узла.</para>
        /// </param>
        /// <param name="second">
        /// <para>The index of the second node.</para>
        /// <para>Индекс второго узла.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if the first node goes after the second one in key order; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если первый узел идёт после второго в порядке ключей; иначе <see langword="false"/>.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected abstract bool FirstIsToTheRightOfSecond(TElement first, TElement second);

        /// <summary>
        /// <para>
        /// Returns the left child of the node, or zero if the node is zero or has no left child.
        /// </para>
        /// <para>
        /// Возвращает левого потомка узла или ноль, если узел равен нулю или у него нет левого потомка.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The left child of the node, or zero.</para>
        /// <para>Левый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetLeftOrDefault(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetLeftOrDefault<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Returns the right child of the node, or zero if the node is zero or has no right child.
        /// </para>
        /// <para>
        /// Возвращает правого потомка узла или ноль, если узел равен нулю или у него нет правого потомка.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The right child of the node, or zero.</para>
        /// <para>Правый потомок узла или ноль.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetRightOrDefault(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetRightOrDefault<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Increases the stored size of the node by one.
        /// </para>
        /// <para>
        /// Увеличивает сохранённый размер узла на единицу.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void IncrementSize(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.IncrementSize<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Decreases the stored size of the node by one.
        /// </para>
        /// <para>
        /// Уменьшает сохранённый размер узла на единицу.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void DecrementSize(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.DecrementSize<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Returns the size of the left subtree of the node.
        /// </para>
        /// <para>
        /// Возвращает размер левого поддерева узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the left child, or zero if there is no left child.</para>
        /// <para>Размер левого потомка или ноль, если левого потомка нет.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement GetLeftSize(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetLeftSize<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Returns the size of the right subtree of the node.
        /// </para>
        /// <para>
        /// Возвращает размер правого поддерева узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero.</para>
        /// <para>Индекс узла или ноль.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the right child, or zero if there is no right child.</para>
        /// <para>Размер правого потомка или ноль, если правого потомка нет.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement GetRightSize(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetRightSize<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Returns the stored size of the node, or zero for an empty subtree.
        /// </para>
        /// <para>
        /// Возвращает сохранённый размер узла или ноль для пустого поддерева.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node, or zero for an empty subtree.</para>
        /// <para>Индекс узла или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The size of the subtree that starts at the node, or zero if the node is zero.</para>
        /// <para>Размер поддерева, которое начинается с узла, или ноль, если узел равен нулю.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement GetSizeOrZero(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetSizeOrZero<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Recalculates the size of the node from the sizes of its children: the left size plus the right size plus one.
        /// </para>
        /// <para>
        /// Пересчитывает размер узла по размерам его потомков: левый размер плюс правый размер плюс один.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero, and the sizes of its children must be correct.</para>
        /// <para>Индекс узла; он не должен быть нулём, а размеры его потомков должны быть верными.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void FixSize(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.FixSize<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the left: the right child becomes the root of the subtree, and the reference is updated to it.
        /// </para>
        /// <para>
        /// Поворачивает поддерево влево: правый потомок становится корнем поддерева, и ссылка обновляется на него.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree; the root must have a right child.</para>
        /// <para>Ссылка на корень поддерева; у корня должен быть правый потомок.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void LeftRotate(ref TElement root)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.LeftRotate<Forwarder<ForwarderSites.Other>, TElement>(ref self, ref root);
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the left: the right child becomes the root of the subtree and the old root becomes its left child.
        /// The sizes of both nodes are updated; the caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево влево: правый потомок становится корнем поддерева, а старый корень — его левым потомком.
        /// Размеры обоих узлов обновляются; вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a right child.</para>
        /// <para>Корень поддерева; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former right child.</para>
        /// <para>Новый корень поддерева, то есть бывший правый потомок.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement LeftRotate(TElement root)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.LeftRotate<Forwarder<ForwarderSites.Other>, TElement>(ref self, root);
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the right: the left child becomes the root of the subtree, and the reference is updated to it.
        /// </para>
        /// <para>
        /// Поворачивает поддерево вправо: левый потомок становится корнем поддерева, и ссылка обновляется на него.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the subtree; the root must have a left child.</para>
        /// <para>Ссылка на корень поддерева; у корня должен быть левый потомок.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RightRotate(ref TElement root)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.RightRotate<Forwarder<ForwarderSites.Other>, TElement>(ref self, ref root);
        }

        /// <summary>
        /// <para>
        /// Rotates the subtree to the right: the left child becomes the root of the subtree and the old root becomes its right child.
        /// The sizes of both nodes are updated; the caller must store the returned node in place of the old root.
        /// </para>
        /// <para>
        /// Поворачивает поддерево вправо: левый потомок становится корнем поддерева, а старый корень — его правым потомком.
        /// Размеры обоих узлов обновляются; вызывающий код должен сохранить возвращённый узел вместо старого корня.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree; it must have a left child.</para>
        /// <para>Корень поддерева; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree, which is the former left child.</para>
        /// <para>Новый корень поддерева, то есть бывший левый потомок.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected TElement RightRotate(TElement root)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.RightRotate<Forwarder<ForwarderSites.Other>, TElement>(ref self, root);
        }

        /// <summary>
        /// <para>
        /// Returns the rightmost node of the subtree, that is, the node with the largest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый правый узел поддерева, то есть узел с наибольшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the subtree, which is the root itself if it has no right child.</para>
        /// <para>Самый правый узел поддерева; это сам корень, если у него нет правого потомка.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetRightest(TElement current)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetRightest<Forwarder<ForwarderSites.Other>, TElement>(ref self, current);
        }

        /// <summary>
        /// <para>
        /// Returns the leftmost node of the subtree, that is, the node with the smallest key in it.
        /// </para>
        /// <para>
        /// Возвращает самый левый узел поддерева, то есть узел с наименьшим ключом в нём.
        /// </para>
        /// </summary>
        /// <param name="current">
        /// <para>The root of the subtree; it must not be zero.</para>
        /// <para>Корень поддерева; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the subtree, which is the root itself if it has no left child.</para>
        /// <para>Самый левый узел поддерева; это сам корень, если у него нет левого потомка.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetLeftest(TElement current)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetLeftest<Forwarder<ForwarderSites.Other>, TElement>(ref self, current);
        }

        /// <summary>
        /// <para>
        /// Returns the next node in key order from the right subtree of the node: its leftmost node.
        /// Nodes do not know their parents, so this method does not look for the next node among the ancestors.
        /// </para>
        /// <para>
        /// Возвращает следующий в порядке ключей узел из правого поддерева узла: его самый левый узел.
        /// Узлы не знают своих родителей, поэтому этот метод не ищет следующий узел среди предков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must have a right child.</para>
        /// <para>Индекс узла; у него должен быть правый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The leftmost node of the right subtree of the node.</para>
        /// <para>Самый левый узел правого поддерева узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetNext(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetNext<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Returns the previous node in key order from the left subtree of the node: its rightmost node.
        /// Nodes do not know their parents, so this method does not look for the previous node among the ancestors.
        /// </para>
        /// <para>
        /// Возвращает предыдущий в порядке ключей узел из левого поддерева узла: его самый правый узел.
        /// Узлы не знают своих родителей, поэтому этот метод не ищет предыдущий узел среди предков.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must have a left child.</para>
        /// <para>Индекс узла; у него должен быть левый потомок.</para>
        /// </param>
        /// <returns>
        /// <para>The rightmost node of the left subtree of the node.</para>
        /// <para>Самый правый узел левого поддерева узла.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual TElement GetPrevious(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.GetPrevious<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Determines whether the tree contains a node with the same key as the specified node, by a binary search from the root.
        /// </para>
        /// <para>
        /// Определяет, содержит ли дерево узел с тем же ключом, что и указанный узел, с помощью двоичного поиска от корня.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node whose key is searched for; the node itself does not have to be in the tree.</para>
        /// <para>Индекс узла, ключ которого ищется; сам узел не обязан находиться в дереве.</para>
        /// </param>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <returns>
        /// <para><see langword="true"/> if a node with an equal key is in the tree; otherwise, <see langword="false"/>.</para>
        /// <para><see langword="true"/>, если в дереве есть узел с равным ключом; иначе <see langword="false"/>.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public virtual bool Contains(TElement node, TElement root)
        {
            var self = new Forwarder<ForwarderSites.Search>(this);
            return SizedBinaryTreeAlgorithms.Contains<Forwarder<ForwarderSites.Search>, TElement>(ref self, node, root);
        }

        /// <summary>
        /// <para>
        /// Resets the links and the size of the node to zero, so that the node no longer refers to the tree and can be attached again.
        /// </para>
        /// <para>
        /// Сбрасывает ссылки и размер узла в ноль, чтобы узел больше не ссылался на дерево и мог быть присоединён снова.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected virtual void ClearNode(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.ClearNode<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Attaches the node to the tree and rebalances the tree. An empty tree gets the node as its root with size one;
        /// otherwise <see cref="AttachCore"/> inserts the node. <see cref="BeforeAttach"/> is called first and <see cref="AfterAttach"/> after a successful attach.
        /// </para>
        /// <para>
        /// Присоединяет узел к дереву и перебалансирует дерево. Пустое дерево получает узел в качестве корня с размером один;
        /// иначе узел вставляет <see cref="AttachCore"/>. Сначала вызывается <see cref="BeforeAttach"/>, а после успешного присоединения — <see cref="AfterAttach"/>.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree, or to zero for an empty tree; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева или на ноль для пустого дерева; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero.</para>
        /// <para>Присоединяемый узел; он не должен находиться в дереве, а его ссылки и размер должны быть нулевыми.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Attach(ref TElement root, TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeExtensions.Attach<Forwarder<ForwarderSites.Other>, TElement>(ref self, ref root, node);
        }

        /// <summary>
        /// <para>
        /// Is called at the start of every <see cref="Attach"/>, before the tree changes, also when the tree is empty. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в начале каждого <see cref="Attach"/>, до изменения дерева, в том числе когда дерево пусто. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        protected virtual void BeforeAttach() 
        {
        }

        /// <summary>
        /// <para>
        /// Inserts the node into a non-empty tree, updates the sizes on the path and rebalances the tree.
        /// </para>
        /// <para>
        /// Вставляет узел в непустое дерево, обновляет размеры на пути и перебалансирует дерево.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree, which is not zero; it changes when the root changes.</para>
        /// <para>Ссылка на корень дерева, который не равен нулю; она меняется, когда меняется корень.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to attach; it must not be in the tree, and its links and size must be zero.</para>
        /// <para>Присоединяемый узел; он не должен находиться в дереве, а его ссылки и размер должны быть нулевыми.</para>
        /// </param>
        protected abstract void AttachCore(ref TElement root, TElement node);

        /// <summary>
        /// <para>
        /// Is called at the end of every <see cref="Attach"/> that did not throw an exception, after the tree changed. The base implementation does nothing.
        /// </para>
        /// <para>
        /// Вызывается в конце каждого <see cref="Attach"/>, который не выбросил исключение, после изменения дерева. Базовая реализация ничего не делает.
        /// </para>
        /// </summary>
        protected virtual void AfterAttach() 
        {
        }

        /// <summary>
        /// <para>
        /// Detaches the node from the tree with <see cref="DetachCore"/>, rebalances the tree and clears the node.
        /// </para>
        /// <para>
        /// Отсоединяет узел от дерева с помощью <see cref="DetachCore"/>, перебалансирует дерево и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Detach(ref TElement root, TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeExtensions.Detach<Forwarder<ForwarderSites.Other>, TElement>(ref self, ref root, node);
        }

        /// <summary>
        /// <para>
        /// Removes the node from the tree, updates the sizes on the path, rebalances the tree and clears the node.
        /// </para>
        /// <para>
        /// Удаляет узел из дерева, обновляет размеры на пути, перебалансирует дерево и очищает узел.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The reference to the root of the tree; it changes when the root changes and becomes zero when the last node is detached.</para>
        /// <para>Ссылка на корень дерева; она меняется, когда меняется корень, и становится нулём, когда отсоединяется последний узел.</para>
        /// </param>
        /// <param name="node">
        /// <para>The node to detach; it must be in the tree.</para>
        /// <para>Отсоединяемый узел; он должен находиться в дереве.</para>
        /// </param>
        protected abstract void DetachCore(ref TElement root, TElement node);

        /// <summary>
        /// <para>
        /// Returns the largest number of levels that a size balanced tree or an AVL tree with the specified number of nodes can have.
        /// </para>
        /// <para>
        /// Возвращает наибольшее число уровней, которое может иметь дерево, сбалансированное по размеру, или АВЛ-дерево с указанным числом узлов.
        /// </para>
        /// </summary>
        /// <param name="size">
        /// <para>The number of nodes.</para>
        /// <para>Число узлов.</para>
        /// </param>
        /// <returns>
        /// <para>The largest height, about <c>1.44 · log2(size)</c>.</para>
        /// <para>Наибольшая высота, примерно <c>1.44 · log2(size)</c>.</para>
        /// </returns>
        /// <remarks>
        /// <para>
        /// The bound was proved for the AVL tree by Georgy Adelson-Velsky and Evgenii Landis, <a href="https://en.wikipedia.org/wiki/AVL_tree">"An algorithm for the organization of information"</a> (1962),
        /// and for the size balanced tree by Chen Qifeng in section 6.1 of "Size Balanced Tree" (2006).
        /// </para>
        /// <para>
        /// The sparsest tree of either kind with <c>h</c> levels has <c>m(h) = m(h - 1) + m(h - 2) + 1</c> nodes, where <c>m(0) = 0</c> and <c>m(1) = 1</c>.
        /// </para>
        /// <para>
        /// Самое разреженное дерево любого из этих видов с <c>h</c> уровнями имеет <c>m(h) = m(h - 1) + m(h - 2) + 1</c> узлов, где <c>m(0) = 0</c> и <c>m(1) = 1</c>.
        /// </para>
        /// </remarks>
        public static int GetMaximumBalancedHeight(TElement size) => SizedBinaryTreeAlgorithms.GetMaximumBalancedHeight(size);

        /// <summary>
        /// <para>
        /// Rebuilds the subtree into a complete binary tree with rotations only (Day–Stout–Warren), in linear time and without extra memory.
        /// </para>
        /// <para>
        /// Перестраивает поддерево в полное двоичное дерево только поворотами (Дэй–Стаут–Уоррен) за линейное время и без дополнительной памяти.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the subtree.</para>
        /// <para>Корень поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The new root of the subtree.</para>
        /// <para>Новый корень поддерева.</para>
        /// </returns>
        /// <remarks>
        /// <para>
        /// The algorithm was published by Quentin F. Stout and Bette L. Warren, <a href="https://doi.org/10.1145/6592.6599">"Tree rebalancing in optimal time and space"</a>, Communications of the ACM 29(9), 902–908 (1986),
        /// based on the work of A. Colin Day, <a href="https://doi.org/10.1093/comjnl/19.4.360">"Balancing a binary tree"</a>, The Computer Journal 19(4), 360–361 (1976).
        /// </para>
        /// <para>
        /// The last level is filled from the left, so the result is also a size balanced tree.
        /// Only for trees whose nodes keep just the left child, the right child and the size (not for threaded trees).
        /// </para>
        /// <para>
        /// Последний уровень заполняется слева, поэтому результат также является деревом, сбалансированным по размеру.
        /// Только для деревьев, узлы которых хранят лишь левого потомка, правого потомка и размер (не для прошитых деревьев).
        /// </para>
        /// </remarks>
        protected TElement RebuildComplete(TElement root)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeAlgorithms.RebuildComplete<Forwarder<ForwarderSites.Other>, TElement>(ref self, root);
        }

        /// <summary>
        /// <para>
        /// Recalculates the sizes of all nodes of the subtree from the bottom up, for example after the links were changed by other code.
        /// </para>
        /// <para>
        /// Пересчитывает размеры всех узлов поддерева снизу вверх, например после того, как ссылки были изменены другим кодом.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree. The recursion is as deep as the subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева. Глубина рекурсии равна высоте поддерева.</para>
        /// </param>
        public void FixSizes(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeExtensions.FixSizes<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Checks that the stored size of every node of the subtree equals the left size plus the right size plus one.
        /// </para>
        /// <para>
        /// Проверяет, что сохранённый размер каждого узла поддерева равен левому размеру плюс правый размер плюс один.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The size of a node is wrong; the message names the node, the expected size and the actual size.</para>
        /// <para>Размер узла неверен; сообщение называет узел, ожидаемый размер и фактический размер.</para>
        /// </exception>
        public void ValidateSizes(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeExtensions.ValidateSizes<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Checks that the stored size of the node equals the sizes of its children plus one; the children themselves are not checked.
        /// </para>
        /// <para>
        /// Проверяет, что сохранённый размер узла равен размерам его потомков плюс один; сами потомки не проверяются.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The size of the node is wrong; the message names the node, the expected size and the actual size.</para>
        /// <para>Размер узла неверен; сообщение называет узел, ожидаемый размер и фактический размер.</para>
        /// </exception>
        public void ValidateSize(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeExtensions.ValidateSize<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Validates the whole tree: the size of every node and the order of the nodes.
        /// Trees with more rules (the size balanced tree, the AVL tree) also validate those rules.
        /// </para>
        /// <para>
        /// Проверяет всё дерево: размер каждого узла и порядок узлов.
        /// Деревья с дополнительными правилами (дерево, сбалансированное по размеру, АВЛ-дерево) проверяют и эти правила.
        /// </para>
        /// </summary>
        /// <param name="root">
        /// <para>The root of the tree, or zero for an empty tree.</para>
        /// <para>Корень дерева или ноль для пустого дерева.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>The tree breaks one of its rules. The message names the node and the rule.</para>
        /// <para>Дерево нарушает одно из своих правил. Сообщение называет узел и правило.</para>
        /// </exception>
        public virtual void ValidateTree(TElement root)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.ValidateTree<Forwarder<ForwarderSites.Other>, TElement>(ref self, root);
        }

        /// <summary>
        /// <para>
        /// Validates the size balanced tree properties (Chen Qifeng, "Size Balanced Tree", 2006): each subtree is at least as large as both subtrees of its sibling.
        /// </para>
        /// <para>
        /// Проверяет свойства дерева, сбалансированного по размеру (Чэнь Цифэн, «Size Balanced Tree», 2006): каждое поддерево не меньше обоих поддеревьев своего соседа.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree with valid sizes.</para>
        /// <para>Корень поддерева с верными размерами.</para>
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// <para>Node {node} is not size balanced.</para>
        /// <para>Узел {node} не сбалансирован по размеру.</para>
        /// </exception>
        protected void ValidateSizeBalance(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.ValidateSizeBalance<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Prints the nodes of the subtree in key order, one node per line, each indented with one tab per level of depth.
        /// </para>
        /// <para>
        /// Печатает узлы поддерева в порядке ключей, по одному узлу на строку, каждый с отступом в одну табуляцию на каждый уровень глубины.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <returns>
        /// <para>The text of the subtree, or an empty string for an empty subtree.</para>
        /// <para>Текст поддерева или пустая строка для пустого поддерева.</para>
        /// </returns>
        public string PrintNodes(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeExtensions.PrintNodes<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Appends the nodes of the subtree in key order to the string builder, one node per line, with the root at the zero level of indentation.
        /// </para>
        /// <para>
        /// Добавляет узлы поддерева в порядке ключей в построитель строк, по одному узлу на строку, с корнем на нулевом уровне отступа.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void PrintNodes(TElement node, StringBuilder sb)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeExtensions.PrintNodes<Forwarder<ForwarderSites.Other>, TElement>(ref self, node, sb);
        }

        /// <summary>
        /// <para>
        /// Appends the nodes of the subtree in key order to the string builder, one node per line, each indented with one tab per level.
        /// </para>
        /// <para>
        /// Добавляет узлы поддерева в порядке ключей в построитель строк, по одному узлу на строку, каждый с отступом в одну табуляцию на уровень.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The root of the subtree, or zero for an empty subtree.</para>
        /// <para>Корень поддерева или ноль для пустого поддерева.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The level of the root of the subtree: the number of tabs before it; its children get one tab more.</para>
        /// <para>Уровень корня поддерева: число табуляций перед ним; его потомки получают на одну табуляцию больше.</para>
        /// </param>
        public void PrintNodes(TElement node, StringBuilder sb, int level)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeExtensions.PrintNodes<Forwarder<ForwarderSites.Other>, TElement>(ref self, node, sb, level);
        }

        /// <summary>
        /// <para>
        /// Prints one node without indentation: its index, its value and its size.
        /// </para>
        /// <para>
        /// Печатает один узел без отступа: его индекс, значение и размер.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <returns>
        /// <para>The text of the node.</para>
        /// <para>Текст узла.</para>
        /// </returns>
        public string PrintNode(TElement node)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            return SizedBinaryTreeExtensions.PrintNode<Forwarder<ForwarderSites.Other>, TElement>(ref self, node);
        }

        /// <summary>
        /// <para>
        /// Appends one node without indentation to the string builder: its index, its value and its size.
        /// </para>
        /// <para>
        /// Добавляет один узел без отступа в построитель строк: его индекс, значение и размер.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void PrintNode(TElement node, StringBuilder sb)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.PrintNode<Forwarder<ForwarderSites.Other>, TElement>(ref self, node, sb);
        }

        /// <summary>
        /// <para>
        /// Appends one node to the string builder: the indentation, the index of the node, its value from <see cref="PrintNodeValue"/>,
        /// and then a space, the letter <c>s</c> and the size of the node.
        /// </para>
        /// <para>
        /// Добавляет один узел в построитель строк: отступ, индекс узла, его значение из <see cref="PrintNodeValue"/>,
        /// а затем пробел, букву <c>s</c> и размер узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        /// <param name="level">
        /// <para>The number of tabs to write before the node.</para>
        /// <para>Число табуляций, записываемых перед узлом.</para>
        /// </param>
        protected virtual void PrintNode(TElement node, StringBuilder sb, int level)
        {
            var self = new Forwarder<ForwarderSites.Other>(this);
            SizedBinaryTreeAlgorithms.PrintNode<Forwarder<ForwarderSites.Other>, TElement>(ref self, node, sb, level);
        }

        /// <summary>
        /// <para>
        /// Appends the value (for example, the key) of the node to the string builder; it is written right after the index of the node.
        /// </para>
        /// <para>
        /// Добавляет значение (например, ключ) узла в построитель строк; оно записывается сразу после индекса узла.
        /// </para>
        /// </summary>
        /// <param name="node">
        /// <para>The index of the node; it must not be zero.</para>
        /// <para>Индекс узла; он не должен быть нулём.</para>
        /// </param>
        /// <param name="sb">
        /// <para>The string builder that receives the text.</para>
        /// <para>Построитель строк, который получает текст.</para>
        /// </param>
        protected abstract void PrintNodeValue(TElement node, StringBuilder sb);

        // Doxygen attributes the members of a nested type of a generic class to the outer class,
        // so this implementation detail is hidden from it; the C# XML documentation stays complete.
        //! \cond
        /// <summary>
        /// <para>Forwards the members of <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/> to the members of this class: the accessors to its abstract methods and the static members to its virtual methods, so that the generic algorithms serve this class too (dynamic polymorphism) and its overrides are kept.</para>
        /// <para>Перенаправляет члены <see cref="ISizedBinaryTreeMethods{TSelf, TElement}"/> членам этого класса: методы доступа — его абстрактным методам, а статические члены — его виртуальным методам, чтобы обобщённые алгоритмы обслуживали и этот класс (динамический полиморфизм) с сохранением его переопределений.</para>
        /// </summary>
        /// <typeparam name="TSite">
        /// <para>One of the types of <see cref="ForwarderSites"/>: the operation that uses this forwarder. Each operation gets its own compiled copy of the forwarder and of the algorithms, so that dynamic PGO profiles their virtual calls apart.</para>
        /// <para>Один из типов <see cref="ForwarderSites"/>: операция, которая использует этот перенаправитель. Каждая операция получает собственную скомпилированную копию перенаправителя и алгоритмов, чтобы динамическая PGO профилировала их виртуальные вызовы раздельно.</para>
        /// </typeparam>
        [SuppressMessage("Major Code Smell", "S3898:Value types should implement \"IEquatable<T>\"", Justification = "The structure is never compared; it only gives the algorithms access to a storage.")]
        internal readonly struct Forwarder<TSite> : ISizedBinaryTreeMethods<Forwarder<TSite>, TElement>
            where TSite : struct
        {
            private readonly SizedBinaryTreeMethodsBase<TElement> _tree;

            /// <summary>
            /// <para>Creates a forwarder to the members of the tree.</para>
            /// <para>Создаёт перенаправитель к членам дерева.</para>
            /// </summary>
            /// <param name="tree">
            /// <para>The tree whose members are called.</para>
            /// <para>Дерево, члены которого вызываются.</para>
            /// </param>
            public Forwarder(SizedBinaryTreeMethodsBase<TElement> tree) => _tree = tree;

            /// <inheritdoc/>
            public ref TElement GetLeftReference(TElement node) => ref _tree.GetLeftReference(node);

            /// <inheritdoc/>
            public ref TElement GetRightReference(TElement node) => ref _tree.GetRightReference(node);

            /// <inheritdoc/>
            public TElement GetLeft(TElement node) => _tree.GetLeft(node);

            /// <inheritdoc/>
            public TElement GetRight(TElement node) => _tree.GetRight(node);

            /// <inheritdoc/>
            public TElement GetSize(TElement node) => _tree.GetSize(node);

            /// <inheritdoc/>
            public void SetLeft(TElement node, TElement left) => _tree.SetLeft(node, left);

            /// <inheritdoc/>
            public void SetRight(TElement node, TElement right) => _tree.SetRight(node, right);

            /// <inheritdoc/>
            public void SetSize(TElement node, TElement size) => _tree.SetSize(node, size);

            /// <inheritdoc/>
            public bool FirstIsToTheLeftOfSecond(TElement first, TElement second) => _tree.FirstIsToTheLeftOfSecond(first, second);

            /// <inheritdoc/>
            public bool FirstIsToTheRightOfSecond(TElement first, TElement second) => _tree.FirstIsToTheRightOfSecond(first, second);

            /// <inheritdoc/>
            public void PrintNodeValue(TElement node, StringBuilder sb) => _tree.PrintNodeValue(node, sb);

            /// <inheritdoc/>
            public static TElement GetLeftOrDefault(ref Forwarder<TSite> tree, TElement node) => tree._tree.GetLeftOrDefault(node);

            /// <inheritdoc/>
            public static TElement GetRightOrDefault(ref Forwarder<TSite> tree, TElement node) => tree._tree.GetRightOrDefault(node);

            /// <inheritdoc/>
            public static TElement GetRightest(ref Forwarder<TSite> tree, TElement current) => tree._tree.GetRightest(current);

            /// <inheritdoc/>
            public static TElement GetLeftest(ref Forwarder<TSite> tree, TElement current) => tree._tree.GetLeftest(current);

            /// <inheritdoc/>
            public static TElement GetNext(ref Forwarder<TSite> tree, TElement node) => tree._tree.GetNext(node);

            /// <inheritdoc/>
            public static TElement GetPrevious(ref Forwarder<TSite> tree, TElement node) => tree._tree.GetPrevious(node);

            /// <inheritdoc/>
            public static bool Contains(ref Forwarder<TSite> tree, TElement node, TElement root) => tree._tree.Contains(node, root);

            /// <inheritdoc/>
            public static void ClearNode(ref Forwarder<TSite> tree, TElement node) => tree._tree.ClearNode(node);

            /// <inheritdoc/>
            public static void ValidateTree(ref Forwarder<TSite> tree, TElement root) => tree._tree.ValidateTree(root);

            /// <inheritdoc/>
            public static void PrintNode(ref Forwarder<TSite> tree, TElement node, StringBuilder sb, int level) => tree._tree.PrintNode(node, sb, level);

            /// <inheritdoc/>
            public static void BeforeAttach(ref Forwarder<TSite> tree) => tree._tree.BeforeAttach();

            /// <inheritdoc/>
            public static void AfterAttach(ref Forwarder<TSite> tree) => tree._tree.AfterAttach();

            /// <inheritdoc/>
            public static void AttachCore(ref Forwarder<TSite> tree, ref TElement root, TElement node) => tree._tree.AttachCore(ref root, node);

            /// <inheritdoc/>
            public static void DetachCore(ref Forwarder<TSite> tree, ref TElement root, TElement node) => tree._tree.DetachCore(ref root, node);
        }
        //! \endcond
    }
}
