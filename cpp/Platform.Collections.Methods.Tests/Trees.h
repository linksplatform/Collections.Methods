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
