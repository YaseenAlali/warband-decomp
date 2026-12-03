#!/usr/bin/env python3
"""cmp.py <original module dir> <compiled dir>: token-level compare of compiled txt files.

Ignores whitespace, blank lines and float formatting (0 vs 0.000000). Exits 1 on any difference,
except in variable_uses.txt, which only holds compiler usage counts.
"""
import os
import sys


def tokens(path):
    with open(path, encoding='latin-1') as f:  # modules mix UTF-8 and Windows-1252
        return [l.split() for l in f.read().replace('\xef\xbb\xbf', '', 1).split('\n') if l.split()]


def same(x, y):
    if x == y: return True
    if len(x) != len(y): return False
    for p, q in zip(x, y):
        if p != q:
            try:
                if '.' not in p + q or float(p) != float(q): return False
            except ValueError: return False
    return True


if len(sys.argv) != 3: sys.exit(__doc__)
a, b = sys.argv[1:]
bad = 0
for f in sorted(os.listdir(b)):
    p = os.path.join(a, f)
    if not os.path.exists(p): print('%-24s not in original' % f); continue
    A, B = tokens(p), tokens(os.path.join(b, f))
    d = [i for i, (x, y) in enumerate(zip(A, B)) if not same(x, y)]
    if (d or len(A) != len(B)) and f != 'variable_uses.txt': bad += 1
    print('%-24s lines %d/%d  differing %d' % (f, len(A), len(B), len(d)))
    for i in d[:2]:
        x, y = A[i], B[i]
        k = next((j for j in range(min(len(x), len(y))) if x[j] != y[j]), min(len(x), len(y)))
        print('     L%d tok%d  orig=%s  new=%s' % (i, k, ' '.join(x[max(0, k-2):k+3])[:90], ' '.join(y[max(0, k-2):k+3])[:90]))
print('%d file(s) differ' % bad)
sys.exit(1 if bad else 0)
