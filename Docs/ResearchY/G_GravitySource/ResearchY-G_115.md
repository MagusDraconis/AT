# ResearchY-G_115 — Locality Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_115_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/LocalityAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_115`) · **Verdict:** **LOCALITY BOUNDARY**

---

## Question

G_114 showed that the unique microscopic rule becomes unique only after assuming locality: without it the primitive
constraints leave a 48-dimensional family, with nearest-neighbour locality one parameter. This audit asks:

> **Can locality be derived from the surviving primitives?**

**Constraints:** no new primitives, geometric axioms, metric or distance postulate. Only **Difference**,
**Actualization** and **Spectrum** are used. Every count is on the canonical **96-cell ring**; the **cubic substrate is
forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**LOCALITY BOUNDARY.** **No surviving primitive distinguishes near from far**, **none of the six surviving notions of
separation is derived**, and **none of conservation, positivity, symmetry or the spectrum implies locality**. The
nearest-neighbour range is **independent information**: it shrinks the primitive family from **4560** to **48** to
**1**, and specifying it costs about **491 bits** (the link set).

| Output | Measured |
|---|---|
| **Separation table** | **6** notions; **0 DERIVED** — every one needs the coordinate, the link set or the state |
| **Locality-dependence table** | **4** conditions; **0 imply locality** — non-local rules satisfy all four |
| **Family-dimension table** | **4560** (primitives alone) → **48** (translation invariance) → **1** (nearest neighbour) → **0** (b fixed) |
| **Required-information count** | **96** links; **490.7 bits** for the labelled cycle |
| **Derivable fraction** | **0** of the locality conditions |
| **Verdict** | **LOCALITY BOUNDARY** |

---

## 1. Every surviving notion of separation (task 1)

| notion | source | derived from the primitives? |
|---|---|---|
| the cyclic hop distance d(i,j) = min(|i−j|, N−|i−j|) | the **labelling** | **NO** |
| the graph distance (shortest path) | the **link set** | **NO** |
| the spectral mode index k | the **Fourier basis** | **NO** — a global label, not a spatial separation |
| the correlation length of ρ | the **state** | **NO** — state-dependent, undefined at uniform |
| the support radius (G_103) | the **coordinate** | **NO** |
| the automorphism orbit (G_103) | the **dihedral group** | **NO** — one orbit of **96**, transitive: no pair is distinguished |

**0 of 6 derived.** Every notion presupposes the coordinate, the link set or the state.

---

## 2. Does any primitive distinguish near from far? (task 2)

**No.** Difference distinguishes **states**, not cells; Actualization is an **event** with no distance; Spectrum is the
**global** mode structure. All three are invariant under cell permutations, so no primitive can say that one pair is
nearer than another. **Primitives distinguishing near from far: 0.**

---

## 3. The family-dimension table (tasks 3 and 4)

| condition | dimension |
|---|---|
| the primitives alone (symmetric doubly stochastic, permutation-invariant) | **4560** = N(N−1)/2 |
| + translation invariance (the ring's homogeneity) | **48** (49 first-row values − 1 row-sum) |
| + nearest-neighbour locality | **1** (b) |
| + b fixed | **0** |

**Locality is the condition that takes 48 to 1.** The full primitive family is the symmetric doubly stochastic
matrices: N(N+1)/2 entries minus N row-sum constraints = **4560** parameters; the ring's homogeneity is a further
input, and locality is a further input after that.

---

## 4. The information needed to specify the nearest neighbours (task 5)

The nearest neighbours are the **96 links** of the ring. The labelled cycle is one of **(N−1)!/2 = 95!/2** labelled
2-regular graphs, so specifying it costs **log₂(95!/2) ≈ 490.7 bits** — information the primitives do not contain.

---

## 5. Do conservation, positivity, symmetry or the spectrum imply locality? (task 6)

| condition | implies locality? | counterexample |
|---|---|---|
| conservation | **NO** | the all-to-all average (complete graph) is conservative and maximally non-local |
| positivity | **NO** | the all-to-all average has non-negative coefficients |
| symmetry | **NO** | the all-to-all average and the next-nearest stencil are symmetric |
| the spectrum | **NO** | the spectrum does not determine the adjacency; non-local rules share the leading continuum coefficient |

**0 of 4 conditions imply locality.**

---

## 6. The reduction test (task 7)

| removed | family dimension | rule coverage |
|---|---|---|
| none (locality assumed) | **1** | **1.0000** |
| **locality** | **48** | **0.0208** (1/48) |
| locality + translation invariance | **4560** | **0.0002** (1/4560) |

The G_112 explanatory coverage of the law (6 of 12) is unchanged — the diffusion law is still effective — but the
**microscopic rule is no longer selected**. Locality is what turns the effective law into a unique microdynamics.

---

## 7. Why BOUNDARY, not DERIVED

- **No primitive distinguishes near from far.** All three are permutation-invariant; a distance would break the
  symmetry the primitives have.
- **None of the six separation notions is derived.** Every one needs the coordinate, the link set or the state.
- **None of the four conditions implies locality**, and non-local rules satisfy all of them.
- **Locality supplies independent information**: it shrinks the family from 48 to 1 and costs about 491 bits. The
  unique rule of G_113/G_114 is unique **conditional** on it.

---

## Classification

**FINAL VERDICT: LOCALITY BOUNDARY.** Six separation notions, **0 derived**; four conditions, **0 imply locality**;
family dimensions **4560 / 48 / 1 / 0**; required information **96 links ≈ 491 bits**; derivable fraction **0**.
Nearest-neighbour locality is **not** forced by the surviving structure.

**Status.** COMPLETE. Tests `Y_G_115_Tests` **9/9**. Core `AT.Core/ResearchXH/LocalityAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_115.md`. Registry: added as **Derived** (`locality-audit`).
**Group-G count guards bumped:** `Y_G_033` without **83 → 84** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **115 → 116** with survives **101 → 102** and MinimalTimeSector
**101 → 102**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value; the symmetric doubly stochastic family is
N(N+1)/2 entries minus N row-sum constraints. The cubic substrate is forbidden and is not named in the code.

**What would refute the verdict:** a primitive that distinguishes near from far; a surviving derivation of the hop
distance, the graph distance or the support radius; a proof that conservation, positivity, symmetry or the spectrum
excludes non-local rules; or a locality condition that follows from the state space alone.
