# ResearchY-G_118 — Shell Mask Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_118_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/ShellMaskAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_118`) · **Verdict:** **SHELL BOUNDARY**

---

## Question

G_117 measured that the shell mask `{1..6}` carries **5.977 bits** and that adjacency, locality and dynamics follow from
the spectral data. This audit asks:

> **Can the shell mask be derived from the AT primitives?**

**Constraints:** no new primitives, no adjacency input, no spectral fingerprint input, no geometry input. Only
**Difference**, **Actualization** and **Spectrum** are used. Every count is on the canonical **96-cell ring**; the
**cubic substrate is forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**SHELL BOUNDARY — no surviving primitive excludes a single one of the 63 admissible masks.** Conservation, exchange
symmetry, positivity, real non-negative weights and mode completeness each hold for **63/63** masks: five constraints,
**zero exclusions**, **0 of 5.977 bits** derivable. The one constraint that *would* bite — the boundedness of a
one-step map at step 0.25 — excludes **42** masks including the native one (**15.837372** against a bound of **8.0**)
and is **vacuous**, because the evolution operator is the three-point stencil (G_113) and not the mask.

The audit also **corrects G_116**, which is the sharpest result here: the masks **{1}** and **{5}** share one eigenvalue
**multiset** to **1.07E-014** — because 5 is a unit of ℤ₉₆ and `k → 5k` permutes the momenta — so **no function of the
multiset can determine the adjacency**. And the collision is general: **φ(96) = 32** units give **16** distinct
undirected connection sets `{±u}`, **all isospectral** with the cycle.

| Output | Measured |
|---|---|
| **Shell-mask table** | **63** admissible masks; the native set matches the record; the singletons, the pair and the two level-count impostors do not |
| **Constraint table** | 5 genuine constraints × **0** exclusions = **0**; 1 conditional constraint excludes **42** and is **vacuous** |
| **Family-dimension table** | primitives **63** (5.977 bits) → level count **9** (3.170) → trace **1** → mode-indexed spectrum **1**; continuous reading: **6** free weights |
| **Information count** | **5.977** bits; derivable **0.000**; data removes 2.807 bits (level count) and 3.170 (trace + spectrum) |
| **Derivable fraction** | **0/63** masks; **0.000** of the bits |
| **Verdict** | **SHELL BOUNDARY** |

---

## 1. The shell-mask table (task 1)

| mask | \|S\| | trace | levels | free room | max symbol | D = Σr² | fold | record |
|---|---|---|---|---|---|---|---|---|
| **{1,2,3,4,5,6}** | **6** | **1152** | **45** | **51** | **15.837372** | **91.0** | **11** | **MATCH** |
| {1} | 1 | 192 | 49 | 47 | 4.000000 | 1.0 | 0 (never) | no |
| {1,2} | 2 | 384 | 47 | 49 | 6.249689 | 5.0 | 28 | no |
| {1,2,3} | 3 | 576 | **45** | **51** | 8.628626 | 14.0 | 20 | no |
| {1,2,5} | 3 | 576 | **45** | **51** | 10.225303 | 30.0 | 12 | no |

(the suite's comparison also carries {2} 25 levels / fold 25, {2,3} 47 levels / fold 19 and {3,4,5,6} 45 levels / fold 10;
all rows are computed from each mask's own symbol.)

Several alternatives reproduce **45 levels** — {1,2,3}, {1,2,5} and {3,4,5,6} among them, and nine masks in all — which is
why the level count cannot pin the mask and the trace and the mode-indexed spectrum are needed (task 3).

---

## 2. The constraint table (task 2)

| constraint | source | masks excluded |
|---|---|---|
| conservation: λ₀ = 0 | Difference | **0** |
| exchange symmetry: real, reflection-paired spectrum | Difference | **0** |
| positivity: the symbol is a sum of 2 − 2cos terms | Actualization | **0** |
| real non-negative weights on a symmetric operator | Difference | **0** |
| mode completeness: N modes, one orthonormal basis | Spectrum | **0** |
| *if* the mask were the one-step operator: λ_max ≤ 2/step at step 0.25 | Actualization (conditional) | **42** |

**Exclusions by the five genuine constraints: 0.** The sixth row is recorded rather than omitted because it is the
error the field reconstruction's language invites: at **ε = 0.25** the bound is **8.0**, and the native set's
**15.837372** would break it — *if the mask drove the update*. It does not: the evolution operator is the three-point
stencil with step 0.25 (G_104, G_113), whose slowest factor `μ₁ = cos²(π/96) = 0.998929` is **mask-free**. The
constraint is measured, refused, and labelled.

---

## 3. The family-dimension table (tasks 3 and 4)

| constraint | admissible masks | bits |
|---|---|---|
| the surviving primitives alone | **63** | **5.977** |
| and the record's level count 45 | **9** | **3.170** |
| and the record's trace 1152 | **1** | **0** |
| and the record's mode-indexed spectrum | **1** | **0** |

With **real** shell weights the family is not 63 points but a **6-dimensional cone** (unbounded), so 5.977 bits is a
lower bound on the mask's description length under the stated 0/1 assumption — the conclusion, that the primitives do
not fix it, is independent of that assumption. **The reduction from the primitives is zero.**

---

## 4. The collision — and the correction to G_116 (task 5)

**{1} and {5} are isospectral.** Their spectra agree to **1.07E-014** (compared at the project's level tolerance,
`1e-9`; not at exact double equality — rule 1 of the reproducibility rules). The reason is algebraic: `5` is a unit of
ℤ₉₆, so `k → 5k` is a bijection of the momenta and `2 − 2cos(2π·5k/96)` runs through exactly the same values as
`2 − 2cos(2πk/96)`.

This has three consequences.

1. **The mask is not recoverable from the multiset.** The multiset is invariant under the unit permutation; the
   connection set is not (`{±1}` versus `{±5}`), and the coefficients differ (`D = 1` versus `D = 25`).
2. **The collision is general.** The ring has **φ(96) = 32** units and therefore **16** distinct undirected connection
   sets `{±u}` — {1,95}, {5,91}, {7,89}, {11,85}, {13,83}, {17,79}, {19,77}, {23,73}, {25,71}, {29,67}, {31,65},
   {35,61}, {37,59}, {41,55}, {43,53}, {47,49} — **all isospectral with the cycle** (measured: pairwise multiset
   difference < `1e-9`).
3. **G_116's claim needs its scope stated.** Its table names *"the full spectrum (96 eigenvalues with multiplicities)"*
   as the datum that determines the adjacency. A **multiset** carries no mode order, and the unit permutation is a
   symmetry of the multiset but not of the adjacency: so the multiset alone leaves **16** adjacency candidates, and the
   number **1** that G_116 quotes is the count for the **mode-indexed** spectrum — which is what G_116's code actually
   used (the IDFT of `λ_k = 2cos(2πk/N) − 2` indexed by `k`). The measured residual (**1.124E-014**), the connection
   set `{±1}` and the labelled fraction are unaffected; **the scope of the word "spectrum" is what changes.**

**Refinement recorded:** G_116's verdict stands as a derivation from the ordered spectrum; it is **not** a derivation
from the spectrum *as a multiset*. This is a claim-scope defect of the kind rule 9 of the reproducibility rules warns
about, and it is guarded by measurement rather than by prose: this suite recomputes the collision, the 32 units and the
16 connection sets at test time.

---

## 5. The reach of the fingerprint (task 6)

| downstream | masks that change it (of 63) |
|---|---|
| the recorded mode table | **62** |
| the adjacency | **0** |
| locality | **0** |
| the dynamics | **0** |
| the observables | **0** |

The mask's **entire downstream reach is the mode table**. The adjacency is the ring's `{±1}` and never consults the
mask (G_116's reconstruction uses the one-shell ring Laplacian); locality follows from the adjacency; the evolution
operator is the three-point stencil (G_113); and the observable inventory contains no eigenvalue, level or multiplicity
(QM_011). So the 5.977 bits buy a **kinematic bookkeeping device**, not a dynamical one.

---

## 6. Verdict

**SHELL BOUNDARY.** No surviving primitive excludes a single one of the 63 masks: five constraints, zero exclusions,
0 of 5.977 bits derivable. The one constraint that would bite excludes 42 masks including the native one and is vacuous,
because the mask is not the evolution operator. The mask is pinned by **data** (level count → 9, trace → 1, mode-indexed
spectrum → 1) and not by any primitive, and — the audit's refutation — the **multiset** alone does not even recover the
adjacency: {1} and {5} are isospectral, and the ring's units give 16 isospectral connection sets. G_116's derivation is
correct for the **mode-indexed** spectrum and is corrected in scope here.

Remaining open on this front: the mask (5.977 bits), the 49 free level values, the equality rule, the scales h and τ and
the cell count.
