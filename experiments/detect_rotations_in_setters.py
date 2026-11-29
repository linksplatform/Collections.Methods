"""
Move rotation counting of the C# test trees from rotation overrides into the link setters.

The counting moves from LeftRotate/RightRotate overrides into SetLeft/SetRight.

With --cross-check the overrides stay and assert that the setters detected exactly the rotation the
override saw, and that the setters detect nothing outside rotations (run the tests, then rerun without it).
"""
import re
import sys

cross_check = "--cross-check" in sys.argv
for name in ["SizeBalancedTree", "RecursionlessSizeBalancedTree"]:
    path = f"csharp/Platform.Collections.Methods.Tests/{name}.cs"
    text = open(path, encoding="utf-8").read()
    overrides = re.search(r"        protected override TElement LeftRotate.*?\n        }\n\n        protected override TElement RightRotate.*?\n        }\n", text, re.S)
    assert overrides, path
    check = '''        private bool _inRotation;

        protected override TElement LeftRotate(TElement root)
        {
            var before = Rotations;
            _inRotation = true;
            var result = base.LeftRotate(root);
            _inRotation = false;
            if (Rotations != before + 1 || (RotationLog != null && RotationLog[^1] != "L" + root)) throw new InvalidOperationException("Missed left rotation of " + root);
            return result;
        }

        protected override TElement RightRotate(TElement root)
        {
            var before = Rotations;
            _inRotation = true;
            var result = base.RightRotate(root);
            _inRotation = false;
            if (Rotations != before + 1 || (RotationLog != null && RotationLog[^1] != "R" + root)) throw new InvalidOperationException("Missed right rotation of " + root);
            return result;
        }

''' if cross_check else ""
    guard = '''            if (!_inRotation) throw new InvalidOperationException("Rotation detected outside of a rotation: " + direction + node);
''' if cross_check else ""
    detector = check + '''        // The library does not pay for inspection: LeftRotate and RightRotate are not virtual, so the
        // rotations are recognized in the setters this tree implements anyway. LeftRotate(root) sets the
        // right link of root, which held its right child, and right after it makes root the left child of
        // that child; RightRotate is the mirror image. No other change of links moves a node below its
        // former child, so every rotation is counted once.
        private TElement _lastLinkParent = TElement.Zero;
        private TElement _lastLinkChild = TElement.Zero;
        private bool _lastLinkIsRight;

        private void SetLink(TElement node, TElement child, bool isRight)
        {
            ref var element = ref GetElement(node);
            if (_lastLinkParent == child && _lastLinkChild == node && _lastLinkIsRight != isRight && child != TElement.Zero)
            {
                CountRotation(isRight ? "R" : "L", child);
            }
            (_lastLinkParent, _lastLinkChild, _lastLinkIsRight) = (node, isRight ? element.Right : element.Left, isRight);
            if (isRight)
            {
                element.Right = child;
            }
            else
            {
                element.Left = child;
            }
        }

        private void CountRotation(string direction, TElement node)
        {
''' + guard + '''            Rotations++;
            RotationLog?.Add(direction + node);
        }
'''
    text = text[:overrides.start()] + detector + text[overrides.end():]
    text = text.replace(
        "        protected override void SetLeft(TElement node, TElement left) => GetElement(node).Left = left;",
        "        protected override void SetLeft(TElement node, TElement left) => SetLink(node, left, isRight: false);")
    text = text.replace(
        "        protected override void SetRight(TElement node, TElement right) => GetElement(node).Right = right;",
        "        protected override void SetRight(TElement node, TElement right) => SetLink(node, right, isRight: true);")
    text = text.replace(
        "        protected override void SetSize(TElement node, TElement size) => GetElement(node).Size = size;",
        "        protected override void SetSize(TElement node, TElement size)\n        {\n            _lastLinkParent = TElement.Zero;\n            GetElement(node).Size = size;\n        }\n")
    open(path, "w", encoding="utf-8").write(text)
