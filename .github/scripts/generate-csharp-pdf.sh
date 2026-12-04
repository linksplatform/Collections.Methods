#!/usr/bin/env bash

set -euo pipefail

repository_root=$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)
output_directory=${1:-"$repository_root/csharp/_site"}
work_directory=$(mktemp -d)

cleanup() {
  rm -rf "$work_directory"
}
trap cleanup EXIT

sudo apt-get update &
update_pid=$!
wait "$update_pid"
sudo apt-get install -y \
  ghostscript \
  texlive \
  texlive-lang-cyrillic \
  texlive-latex-extra &
install_pid=$!
wait "$install_pid"

# The distribution's latexminted 0.6.0 crashes on argparse's new color option.
# Use the current, locked Python executable rather than the bundled wheel.
latexminted --version
pygmentize -V

# latexminted 0.7 requires minted 3.8 and its current TeX dependencies. Install
# the released sources in the document directory, ahead of the runner's copies.
while read -r checksum url; do
  target="$work_directory/${url##*/}"
  curl --fail --location --silent --show-error "$url" --output "$target"
  printf '%s  %s\n' "$checksum" "$target" | sha256sum --check
done <<'PACKAGES'
812de081cda8f4b6c40cb1ce57390d07a86215170c728b51257d274be06ec2c4 https://raw.githubusercontent.com/gpoore/minted/631f7e8e93f37d4f6e7767ff45692d53e7c7360d/latex/minted/minted.sty
e91f5114fb99355111835093f4f736fa1d4887fafd09910a65db0dd1ac347fab https://raw.githubusercontent.com/gpoore/fvextra/b22ac9e0806479bfe69bf6f2fd2c052b50a3b5cf/fvextra/fvextra.sty
b837b21e687da0309c8c155d25eca00ccab5c844a6dcd838de1408a14bd39975 https://raw.githubusercontent.com/gpoore/latex2pydata/ceee4aa242b1f2f42063b5abcd75a7bc36530bf3/latex/latex2pydata/latex2pydata.sty
PACKAGES

document="$work_directory/document.tex"
cat > "$document" <<'LATEX'
\documentclass[11pt,a4paper,fleqn]{report}
\usepackage[left=5mm,top=5mm,right=5mm,bottom=5mm]{geometry}
\usepackage[T1]{fontenc}
\usepackage[T2A]{fontenc}
\usepackage[utf8]{inputenc}
\usepackage{fvextra}
\usepackage{minted}
\usemintedstyle{vs}
\usepackage{makeidx}
\usepackage[columns=1]{idxlayout}
\usepackage[tiny]{titlesec}
\makeindex
\titlespacing\chapter{0mm}{0mm}{0mm}
\titlespacing\section{0mm}{0mm}{0mm}
% inputenc maps Latin-1, Cyrillic and typographic dashes and quotes; the
% mathematical symbols the comments use need a mapping of their own.
\DeclareUnicodeCharacter{2190}{\ensuremath{\leftarrow}}
\DeclareUnicodeCharacter{2192}{\ensuremath{\rightarrow}}
\DeclareUnicodeCharacter{2208}{\ensuremath{\in}}
\DeclareUnicodeCharacter{2211}{\ensuremath{\sum}}
\DeclareUnicodeCharacter{2212}{\ensuremath{-}}
\DeclareUnicodeCharacter{221A}{\ensuremath{\surd}}
\DeclareUnicodeCharacter{221E}{\ensuremath{\infty}}
\DeclareUnicodeCharacter{2248}{\ensuremath{\approx}}
\DeclareUnicodeCharacter{2260}{\ensuremath{\neq}}
\DeclareUnicodeCharacter{2264}{\ensuremath{\leq}}
\DeclareUnicodeCharacter{2265}{\ensuremath{\geq}}
\DeclareUnicodeCharacter{230A}{\ensuremath{\lfloor}}
\DeclareUnicodeCharacter{230B}{\ensuremath{\rfloor}}
\DeclareUnicodeCharacter{2308}{\ensuremath{\lceil}}
\DeclareUnicodeCharacter{2309}{\ensuremath{\rceil}}
\DeclareUnicodeCharacter{FFFD}{\ensuremath{ }}
\begin{document}
\sffamily
\chapter*{LinksPlatform's Platform.Collections.Methods Class Library}
LATEX

while IFS= read -r -d '' source_file; do
  relative_path=${source_file#"$repository_root/"}
  latex_path=${relative_path//_/\\_}
  {
    printf '\\index{%s}\n' "$latex_path"
    printf '\\section{%s}\n' "$latex_path"
    printf '%s\n' '\begin{minted}[tabsize=2,breaklines,breakanywhere,linenos=true,xleftmargin=7mm,framesep=4mm]{csharp}'
    sed $'1s/^\xEF\xBB\xBF//' "$source_file"
    printf '%s\n' '\end{minted}'
  } >> "$document"
done < <(
  find \
    "$repository_root/csharp/Platform.Collections.Methods" \
    "$repository_root/csharp/Platform.Collections.Methods.Tests" \
    -type f -name '*.cs' ! -path '*/bin/*' ! -path '*/obj/*' -print0 |
    sort -z
)

cat >> "$document" <<'LATEX'
\printindex
\end{document}
LATEX

(
  cd "$work_directory"
  pdflatex -shell-escape -interaction=nonstopmode -halt-on-error document.tex
  makeindex document.idx
  pdflatex -shell-escape -interaction=nonstopmode -halt-on-error document.tex
)

mkdir -p "$output_directory"
cp "$work_directory/document.pdf" "$output_directory/Platform.Collections.Methods.pdf"
echo "Generated $output_directory/Platform.Collections.Methods.pdf"
