#pragma once

#include <algorithm>
#include <functional>
#include <memory>
#include <random>
#include <string>
#include <unordered_set>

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
#include "TestExtensions.cpp"
