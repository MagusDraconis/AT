# ResearchY-G_117 — Fingerprint Derivation Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_117_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/FingerprintDerivationAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_117`) · **Verdict:** **FINGERPRINTS BOUNDARY**

---

## Question

G_112 classified the spectral fingerprints as **BOUNDARY**; G_116 showed that the full spectrum determines the
adjacency. This audit asks:

> **Can the surviving spectral fingerprints be derived from the AT primitives?**

**Constraints:** no new primitives, no adjacency input, no locality assumption, no graph input. Only **Difference**,
**Actualization** and **Spectrum** are used. Every count is on the canonical **96-cell ring**; the **cubic substrate is
forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**FINGERPRINTS BOUNDARY — the primitives derive the FORM of every fingerprint and none of its VALUES.** Five of the
fourteen surviving fingerprints follow from the primitives, and **all 63 non-empty shell sets satisfy every one of
them**: the reduction from the primitives is **zero**. The fingerprint's independent content is the choice of shell
weights — **log2 63 = 5.977 bits** under the stated 0/1 assumption — and the **49 free real levels** are *functions* of
that choice, so they carry no information beyond it. The record's own numbers cut the family only **jointly**: the
level count 45 leaves **9** masks (**3.170 bits**), the trace 1152 leaves **1**, the full spectrum leaves **1**.

| Output | Measured |
|---|---|
| **Fingerprint table** | **14** rows: **5 DERIVED / 5 EMERGENT / 3 BOUNDARY / 1 ASSUMED** |
| **Information table** | **5.977** bits of shell weights; **49** free real levels; derivable fraction **0.357** (properties), **0.000** (bits) |
| **Family-dimension table** | primitives **63** → level count **9** → trace **1** → full spectrum **1** |
| **Derivable fraction** | **5/14 = 0.357** of the properties; **0/5.977 = 0.000** of the bits |
| **Adjacency dependence table** | adjacency returns from the **full spectrum alone** (**1.124E-014**), not from eigenvalues-only (**4.082E-002**) or multiplicities-only (**1.0**), and returns with the mask **removed** |
| **Verdict** | **FINGERPRINTS BOUNDARY** |

---

## 1. The fingerprint table (task 3)

The classification axis is the question's axis: **DERIVED** = follows from the primitives with no mask supplied;
**EMERGENT** = follows from the mask (a consequence of a boundary input, not an input itself); **BOUNDARY** =
information the primitives do not supply; **ASSUMED** = a convention.

| # | fingerprint | class | bits | primitive source |
|---|---|---|---|---|
| 1 | the shell set **{1..6}** | **BOUNDARY** | **5.977** | none — the primitives are permutation-invariant and name no shell index |
| 2 | the trace identity **tr L = 2\|S\|N** | **DERIVED** | 0 | a theorem of Laplacians, true for every mask |
| 3 | the trace value **1152 = 2×6×96** (shell count 6) | **BOUNDARY** | 0 | the record; one of 63 masks matches it |
| 4 | the level count **45** | **EMERGENT** | 0 | a function of the mask (9 masks reproduce it) |
| 5 | the free room **51** | **EMERGENT** | 0 | arithmetic on the level count |
| 6 | the multiplicity signature **1, 2×42, 5, 6** | **EMERGENT** | 0 | a function of the mask |
| 7 | the maximum level **15.837372** | **EMERGENT** | 0 | a function of the mask |
| 8 | the zero mode **λ₀ = 0** | **DERIVED** | 0 | Difference's conservation, for every mask |
| 9 | the reflection pairing **λ_k = λ_{N−k}** | **DERIVED** | 0 | Difference's exchange symmetry (residual **2.7E-14**) |
| 10 | the positivity of the symbol **λ ≥ 0** | **DERIVED** | 0 | Actualization is a non-negative combination of exchanges |
| 11 | the long-wavelength **k² law** | **DERIVED** | 0 | the differential order of Difference (QM_005, all 63 subsets) |
| 12 | the coefficient **D = 91** | **BOUNDARY** | 0 | it is the mask again: {1} gives 1 |
| 13 | the fold at **channel 11** | **EMERGENT** | 0 | a property of *which* shells interfere ({1} never folds) |
| 14 | the level tolerance **1e-9** | **ASSUMED** | 0 | a convention; every count is a count only relative to it |

**5 DERIVED / 5 EMERGENT / 3 BOUNDARY / 1 ASSUMED of 14.**

---

## 2. The information table (task 2)

| quantity | measured |
|---|---|
| shell masks the primitives admit | **63** = **5.977 bits** (`log₂ 63`) |
| masks surviving the level count 45 | **9** = **3.170 bits** (`log₂ 9`) |
| masks surviving the trace 1152 | **1** = **0 bits** |
| masks surviving the full spectrum | **1** = **0 bits** |
| free real levels (k = 0…48) | **49** — all *functions* of the mask |
| derivable fraction (properties) | **5/14 = 0.357** |
| derivable fraction (bits) | **0/5.977 = 0.000** |

The 0/1 shell-weight assumption is **stated**, not hidden: with continuous weights the mask choice is replaced by six
real weights and 5.977 bits is a lower bound on the family's description length, so the conclusion (the primitives do
not fix it) is not affected by the assumption — only the figure is.

---

## 3. The family-dimension table (tasks 5 and 6)

| constraint | admissible masks | bits | reading |
|---|---|---|---|
| the surviving primitives alone | **63** | **5.977** | conservation, exchange symmetry, positivity and the k² law hold for **all** of them |
| and the level count 45 | **9** | **3.170** | the level count is not injective |
| and the trace 1152 | **1** | **0** | the trace fixes the shell *count*, and only one six-shell set exists |
| and the full spectrum | **1** | **0** | the same mask — the spectrum adds no mask information |

**The reduction from the primitives is zero (63 → 63).** Every primitive-derived property is **universal**, which is
exactly why none of them discriminates: a constraint that holds for all admissible objects selects none of them.

---

## 4. The removal test (task 4)

| removed | adjacency recovery | rule recovery | reading |
|---|---|---|---|
| the level multiplicities (keep the 49 values) | **NOT RECOVERED** | unaffected | residual **4.082E-002** — close, not exact |
| the eigenvalue values (keep the pattern) | **NOT RECOVERED** | unaffected | the pattern fixes the mode count and no value |
| the shell mask (keep the full spectrum) | **RECOVERED** | unaffected | the mask is **redundant** for adjacency (G_116) |
| the trace | **RECOVERED** | unaffected | one number the spectrum already carries |
| the dispersion shape (the fold) | **RECOVERED** | unaffected | observable to nothing (QM_011) |
| the equality rule | **RECOVERED** | unaffected | A₀ stays 45 here — a property of this spectrum, not of counts |
| the zero mode (conservation) | **RECOVERED** | **FAILS** | the only fingerprint that carries a *law* |

**Locality recovery** follows adjacency recovery in every row (G_116: the recovered connection set *is* the locality).
The equality-rule sweep measures **45 levels at every tolerance from 1e-12 to 1e-2**, movement **0** — and that
robustness is a property of the 1-D ring; G_034's cubic count moves by more than 20 % under the same change, so the
invariance must not be transferred (Spectral Substrate Rule).

---

## 5. What the primitives do force (task 7)

Measured on **all 63 masks**, not asserted for the native one:

| primitive-derived property | masks satisfying it |
|---|---|
| the zero mode λ₀ = 0 | **63 / 63** |
| the positivity of the symbol | **63 / 63** |
| the reflection pairing | **63 / 63** |
| the trace identity tr L = 2\|S\|N | **63 / 63** |

This is the audit's central measurement: **a property that is derived is universal, and a universal property is not a
fingerprint.** The k² law is the sharpest instance — the power law holds for every mask while the coefficient D = Σr²
does not (91 for the native set, 1 for {1}), so *a derived FORM never implies a derived VALUE*.

---

## 6. What this does to G_116

G_116 concluded **ADJACENCY DERIVED**: the spectrum determines the adjacency up to the dihedral labelling. G_117 shows
the spectrum is itself a **boundary input**. The two results compose to a **conditional** derivation:

> *Given the spectrum, the adjacency is derived; the spectrum is not.*

That is not a refutation of G_116 — its measurement (residual **1.124E-014**, isospectral count **1**) stands — but it
is the correct statement of its scope, and it is the reason this audit's verdict is a **boundary** rather than a
derivation.

---

## 7. Verdict

**FINGERPRINTS BOUNDARY.** The primitives derive the form of every fingerprint and none of its values. Five of the
fourteen are derived and all five are universal (63/63); five are emergent functions of the mask; three are boundary
(the shell set, the trace value and the coefficient D = 91); one is an assumed equality rule. The fingerprint's
independent content is **5.977 bits** of shell weights, and the **49** free level values are functions of it. The
removal test places the load exactly: adjacency lives in the **full eigenvalue multiset** (residual **1.1E-14**), not in
the mask, the trace, the fold or the tolerance — and the one removal that breaks the *rule* is the **zero mode**, which
is a law and not a number.

Remaining open on this front: the shell weights (5.977 bits), the level values (functions of them), the equality rule
(assumed), the scales h and τ and the cell count (G_112's boundary).
