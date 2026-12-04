#!/usr/bin/env python3
"""
Inserts a documented PrintNodeValue after the FirstIsToTheRightOfSecond member of a test tree storage.

Usage: python3 experiments/add-print-node-value.py <file> <element type> [override]
"""
import re
import sys

path, element = sys.argv[1], sys.argv[2]
suffix = " override" if len(sys.argv) > 3 else ""
with open(path, encoding="utf-8-sig") as stream:
    raw = open(path, "rb").read()
    bom = raw.startswith(b"\xef\xbb\xbf")
    text = stream.read()
match = re.search(r"^( *)protected: bool FirstIsToTheRightOfSecond\([^\n]*\n", text, re.M)
indent = match.group(1)
doc = f"""
{indent}/// <summary>
{indent}/// <para>Appends the value of the node to the text that PrintNode builds; the value of a node of this storage is its index, as in the C# tests.</para>
{indent}/// <para>Добавляет значение узла к тексту, который строит PrintNode; значение узла этого хранилища — его индекс, как в тестах C#.</para>
{indent}/// </summary>
{indent}/// <param name="node">
{indent}/// <para>The index of the node.</para>
{indent}/// <para>Индекс узла.</para>
{indent}/// </param>
{indent}/// <param name="sb">
{indent}/// <para>The text to append the value to.</para>
{indent}/// <para>Текст, к которому добавляется значение.</para>
{indent}/// </param>
{indent}protected: void PrintNodeValue({element} node, std::string& sb){suffix} {{ sb.append(std::to_string(node)); }}
"""
text = text[: match.end()] + doc + text[match.end():]
with open(path, "w", encoding="utf-8-sig" if bom else "utf-8") as stream:
    stream.write(text)
