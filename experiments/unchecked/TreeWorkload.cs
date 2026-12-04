using System;
using Platform.Collections.Methods.Tests;

namespace UncheckedComparison;

// Compiled into BOTH variants, rather than into the experiment runner.
public sealed class TreeWorkload
{
    private readonly SizedAndThreadedAVLBalancedTree<uint> _tree;
    private readonly uint[] _attachOrder;
    private readonly uint[] _detachOrder;

    public TreeWorkload(uint[] attachOrder, uint[] detachOrder)
    {
        _tree = new SizedAndThreadedAVLBalancedTree<uint>(attachOrder.Length + 1);
        _attachOrder = attachOrder;
        _detachOrder = detachOrder;
        for (var index = 0; index < attachOrder.Length; index++)
        {
            _tree.Allocate();
        }
    }

    // Allocation, validation and reflection stay outside the timed loop.
    public ulong Run(int repetitions)
    {
        ulong checksum = 0;
        for (var repetition = 0; repetition < repetitions; repetition++)
        {
            foreach (var node in _attachOrder)
            {
                _tree.Attach(ref _tree.Root, node);
            }
            checksum += _tree.Root + _tree.Count;
            foreach (var node in _detachOrder)
            {
                _tree.Detach(ref _tree.Root, node);
            }
        }
        return checksum;
    }

    public void Validate()
    {
        foreach (var node in _attachOrder)
        {
            _tree.Attach(ref _tree.Root, node);
            _tree.ValidateTree(_tree.Root);
        }
        if (_tree.Count != _attachOrder.Length)
        {
            throw new InvalidOperationException("Attached count differs from the workload size.");
        }
        foreach (var node in _detachOrder)
        {
            _tree.Detach(ref _tree.Root, node);
            _tree.ValidateTree(_tree.Root);
        }
        if (_tree.Root != 0 || _tree.Count != 0)
        {
            throw new InvalidOperationException("The workload did not empty the tree.");
        }
    }
}
