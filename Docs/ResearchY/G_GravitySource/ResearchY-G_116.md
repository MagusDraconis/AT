# ResearchY-G_116 — Adjacency Recovery Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_116_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/AdjacencyRecoveryAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_116`) · **Verdict:** **ADJACENCY DERIVED**

---

## Question

G_115 measured that no primitive distinguishes near from far and that locality is an independent ~491-bit input. This
audit asks:

> **Can adjacency be reconstructed from spectrum alone?**

**Constraints:** no new primitives, coordinates, labels, graph-distance input or locality assumption. Only
**Difference**, **Actualization**, **Spectrum** and the measured operator spectrum are used. Every count is on the
canonical **96-cell ring**; the **cubic substrate is forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**ADJACENCY DERIVED.** The cycle's **full spectrum** (eigenvalues with multiplicities) reconstructs the Laplacian row
with residual **1.124E-014** and the connection set **{+1, −1}**, and the **isospectral count for the cycle is 1**
(T_003/T_004: cycle R = **1.0000**, 0 degenerate; the circulant D96 spectrum is bijective with the connection set via
the IDFT). The reconstruction recovers **483.1 of the 490.7 required bits** (**0.9845** of the labelled information;
**1.0** of the unlabelled adjacency), the remaining **7.585 bits** being the 192-element dihedral labelling gauge. The
rigidity is **special to the circulant structure** — general graphs are not rigid (4 isospectral pairs at n = 6).

| Output | Measured |
|---|---|
| **Spectral-information table** | eigenvalues only **NO** (49 values); multiplicities only **NO** (49); full spectrum **YES** (96); mode structure **YES** (96) |
| **Isospectral count** | **1** for the cycle (60 graphs at n = 6, **0 degenerate**); **4** pairs for general graphs at n = 6 |
| **Recovered-bit count** | **483.1** of **490.7** bits |
| **Reconstruction residual** | **1.124E-014**; connection set **{+1, −1}** |
| **Recoverable fraction** | **0.9845** labelled; **1.0** unlabelled |
| **Verdict** | **ADJACENCY DERIVED** |

---

## 1. The spectral-information table (tasks 1 and 2)

| spectral datum | components | determines the adjacency? |
|---|---|---|
| eigenvalues only | **49** | **NO** — no multiplicities |
| multiplicities only | **49** | **NO** — the pattern 1 + 2×47 + 1 is not injective |
| the full spectrum (eigenvalues + multiplicities) | **96** | **YES** for the cycle (T_003/T_004) |
| the mode structure (the Fourier basis) | **96** | **YES** — the eigendecomposition reconstructs exactly |

---

## 2. The isospectral count (tasks 3 and 4)

| family | graphs checked | degenerate | isospectral count |
|---|---|---|---|
| the cycle C_96 | **60** (n = 6 exhaustive) | **0** | **1** |
| general graphs at n = 6 | **32 768** | **720** | **4** pairs |
| the named families (path, cycle, grid, random, complete) | **32 768** | 720 | **1** each |

The cycle is in T_004's **maximally rigid** class (**R = 1.0000**); the general-graph non-uniqueness (4 cospectral
pairs at n = 6, T_003) does not reach it. **Isospectral count for the cycle: 1.**

---

## 3. The reconstruction (tasks 5 and 7)

The cycle's Laplacian eigenvalues are `λ_k = 2cos(2πk/N) − 2` (the matrix's own sign). The inverse DFT

```
row_j = (1/N) Σ_k λ_k cos(2πkj/N)
```

reconstructs the first row of the Laplacian: **−2** on the diagonal, **+1** at the two neighbours, **0** elsewhere.
The reconstruction residual is **1.124E-014** and the recovered connection set is **{+1, −1}**. No coordinate, no
label and no locality assumption is used in the reconstruction; the labels enter only as the **gauge** (the 192
dihedral relabellings).

The **eigenvalues alone** (49 values) give a residual of **4.082E-002** — close, because the missing mirror modes
carry the same values, but **not exact**, and the connection set is not resolved. The **multiplicities alone** carry no
values (residual **1.0**). The **mode structure** reconstructs exactly.

---

## 4. The recovered information (task 5)

| quantity | value |
|---|---|
| bits required to specify the labelled cycle (G_115) | **490.7** |
| the dihedral labelling gauge log₂(192) | **7.585** |
| bits recovered by the full spectrum | **483.1** |
| recovered fraction, labelled | **0.9845** |
| recovered fraction, unlabelled adjacency | **1.0** |

---

## 5. The comparison (task 6)

| data | residual | recovered bits |
|---|---|---|
| the full spectrum (96 eigenvalues with multiplicities) | **1.124E-014** | **483** |
| eigenvalues only (49 values) | **4.082E-002** | **0** |
| multiplicities only (1 + 2×47 + 1) | **1.000E+000** | **0** |
| the mode structure (Fourier basis) | **1.124E-014** | **483** |

The full spectrum is the **minimum sufficient datum**; the mode structure is sufficient as well.

---

## 6. Why ADJACENCY DERIVED — and the caveat

- **The cycle is spectrally rigid.** The circulant structure makes the labelled spectrum and the connection set
  bijective via the IDFT (T_003), and the cycle is in the maximally rigid class (T_004: R = 1.0000, 0 degenerate).
- **The reconstruction is exact** up to the dihedral gauge: residual **1.124E-014**, connection set **{+1, −1}**.
- **The caveat:** the rigidity is **special to circulant structure**, not generic. General graphs are lossy (4
  isospectral pairs at n = 6; T_003), and rigidity is graded (T_004: ALL R = 0.9780, bipartite R = 0.9652). The verdict
  applies to the surviving ring, not to arbitrary substrates.

---

## Classification

**FINAL VERDICT: ADJACENCY DERIVED.** Full spectrum: **YES**; eigenvalues only and multiplicities only: **NO**;
isospectral count for the cycle: **1**; reconstruction residual **1.124E-014**; connection set **{+1, −1}**; recovered
**483.1 / 490.7** bits (**0.9845** labelled, **1.0** unlabelled). The cycle's spectrum uniquely determines its
adjacency up to the 192 dihedral relabellings.

**Status.** COMPLETE. Tests `Y_G_116_Tests` **9/9**. Core `AT.Core/ResearchXH/AdjacencyRecoveryAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_116.md`. Registry: added as **Derived** (`adjacency-recovery-audit`).
**Group-G count guards bumped:** `Y_G_033` without **84 → 85** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **116 → 117** with survives **102 → 103** and MinimalTimeSector
**102 → 103**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on the reconstruction residual. The isospectral counts are T_003/T_004's
(exhaustive n = 6 plus D96). The cubic substrate is forbidden and is not named in the code.

**What would refute the verdict:** an isospectral non-isomorphic mate of C_96; an exact reconstruction from the
eigenvalues alone or the multiplicities alone; or a cycle whose spectrum fails to resolve the connection set.

**Refinement (G_118, 2026-12-10).** G_118 executes the last line's first test and finds the mate. The pair **{1}** and
**{5}** shares one eigenvalue **multiset** to **1.07E-014**, because 5 is a unit of Z_96 and `k -> 5k` permutes the
momenta; and the collision is general - there are **phi(96) = 32** units and **16** distinct undirected connection sets
`{+-u}`, **all isospectral** with the cycle. So "the full spectrum" in the table above is only sufficient in its
**mode-indexed** form, which is what this audit's code actually used (the IDFT of `lambda_k = 2cos(2 pi k / N) - 2`
indexed by `k`). The measured residual, the connection set `{+-1}` and the labelled fraction stand; the scope of the
word "spectrum" does not. This audit's verdict is therefore a derivation **from the ordered spectrum**, and its
first listed refuting condition is not a hypothetical - it is measured, at the ring level, with isospectral count
**16** rather than 1. See `ResearchY-G_118.md` §4, guarded by `Y_G_118_Tests` (tests 04 and 05).
