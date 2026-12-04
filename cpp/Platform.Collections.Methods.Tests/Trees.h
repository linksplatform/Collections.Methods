#pragma once

#include <algorithm>
#include <functional>
#include <iostream>
#include <memory>
#include <numeric>
#include <random>
#include <set>
#include <string>
#include <unordered_set>
#include <vector>

/// <summary>
/// <para>Determines whether every byte of a memory block is zero.</para>
/// <para>Определяет, равен ли нулю каждый байт блока памяти.</para>
/// </summary>
/// <param name="ptr">
/// <para>The start of the memory block.</para>
/// <para>Начало блока памяти.</para>
/// </param>
/// <param name="bytes">
/// <para>The number of bytes to check.</para>
/// <para>Число проверяемых байт.</para>
/// </param>
/// <returns>
/// <para>true if all the bytes are zero; otherwise, false.</para>
/// <para>true, если все байты равны нулю; иначе false.</para>
/// </returns>
bool iszero(void* ptr, int bytes)
{
    char* bptr = (char*)ptr;
    while (bytes)
    {
        if (*bptr++)
        {
            return false;
        }
        bytes--;
    }
    return true;
}

#include "RecursionlessSizeBalancedTree.cpp"
#include "SizeBalancedTree.cpp"
#include "SizedAndThreadedAVLBalancedTree.cpp"
#include "InspectableTree.cpp"
#include "TestExtensions.cpp"
#include "DoublyLinkedLists.cpp"
