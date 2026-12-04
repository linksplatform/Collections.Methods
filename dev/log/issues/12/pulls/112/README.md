# Tree validation for issue 12

See [issue #12][issue] and [PR #112][pull]. The issue asks to add the
validation logic of `g_tree_node_check` and `g_tree_node_dump` from
[GLib gtree.c][gtree]. A PR comment asks to make sure that all tests and
quality checks expected for the trees exist, and to fix any bug they prove.

## What GLib checks and where it is checked here

| `g_tree_node_check` | `ValidateTree` (C# and C++) |
| --- | --- |
| The right link of the previous node of a node with a left child points back to the node. | The right thread of every node points to the next node in order, and the last one to 0. |
| The left link of the next node of a node with a right child points back to the node. | The left thread of every node points to the previous node in order, and the first one to 0. |
| The balance equals the height of the right subtree minus the height of the left one. | The same, plus the AVL property: the balance is within -1..1. |
| Not checked. | The size of every node (the existing `ValidateSizes`). |
| Not checked. | The in-order sequence is sorted: strictly for the AVL tree, which rejects equal keys, and non-strictly for the size balanced trees, which keep them. |
| Not checked. | Chen's size balanced property for both size balanced trees. |

`g_tree_node_dump` prints the threads of the leaves. `PrintNode` of the C# AVL
tree now prints a nonzero left thread as `<node` and a nonzero right thread as
`>node`.

The first broken rule is thrown as `InvalidOperationException` in C# and
`std::runtime_error` in C++, with the same messages in both languages.

## Tests and checks

* `TreeValidationTests` in both languages: valid trees pass after each of 64
  random attaches and detaches; equal keys are in order in the size balanced
  trees and out of order in the AVL tree; each rule above is broken by hand
  and its message is checked.
* `AssertBalanced` of `TreeBalanceTests` runs `ValidateTree` after every
  attach and detach of the existing workloads.
* With `ENABLE_TREE_AUTO_DEBUG_AND_VALIDATION`, `Attach` and `Detach` run
  `ValidateTree` after the operation, instead of only `ValidateSizes`. Before
  the operation they still check only sizes, because the size balanced trees
  rebuild trees that older code built without the size balanced property.
* After main added the Doxygen documentation check, every new public and
  protected member and test got XML documentation in English and Russian,
  and the check passes.
* The lists were already compared against a reference list (size, ends and
  both links of every element) after each of 20000 random operations, so they
  needed no new checks.

## Results

No existing operation produced an invalid tree, so no library bug was found.
Local results on the final commit:

* C#: all tests pass in Release, also with `-p:TreeValidation=true`; line
  coverage is 100%.
* C++: all tests pass in Release, also with `TREE_VALIDATION=1`; line coverage
  of the headers is 100% (908 of 908 lines, gcovr 8.8).

[issue]: https://github.com/linksplatform/Collections.Methods/issues/12
[pull]: https://github.com/linksplatform/Collections.Methods/pull/112
[gtree]: https://github.com/GNOME/glib/blob/798b99675a68f7b936006b386c4fdad17e455bb1/glib/gtree.c#L1334-L1388
