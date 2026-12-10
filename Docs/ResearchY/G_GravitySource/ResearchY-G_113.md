# ResearchY-G_113 — Microscopic Rule Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_113_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/MicroscopicRuleAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_113`) · **Verdict:** **UNIQUE MICRODYNAMICS**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field; G_105–G_111 measured no backreaction, decay, no
stability source, no observer, a consistent primitive set, an assumed initial condition and absent information; G_112
classified the law as **EFFECTIVE** and listed its inputs. This audit asks:

> **What is the minimal microscopic actualization rule whose coarse-grained limit reproduces the surviving diffusion
> field?**

**Constraints:** no new primitives. Only **Difference**, **Actualization**, **Spectrum** and the G_104–G_112 results are
used. Every count is on the canonical **96-cell ring**; the **cubic substrate is forbidden** and is not named in the
code. **Prefer refutation.**

---

## Answer

**UNIQUE MICRODYNAMICS.** The minimal rule is the **three-point symmetric conservative average**

```
ρ'ᵢ = b·ρᵢ₋₁ + (1 − 2b)·ρᵢ + b·ρᵢ₊₁,     0 < b ≤ 1/2,     D = b h² / τ,
```

applied once per tick. G_007 proves the **form** is unique in the local, constant-coefficient, symmetric,
row-sum-conserving class; the alternatives are either the same family (the nearest-neighbour average is b = 1/2) or
refuted. There is **no hidden state**; the coefficient b and the scales h, τ are boundaries, not structural ambiguity.

| Output | Measured |
|---|---|
| **Micro/macro classification** | **8** inputs: **2** rule (ε, link set), **2** coarse graining (h, N), **4** boundary (topology, initial state, clock law, fingerprints) |
| **Hidden-information count** | hidden state **0**; free coefficient **1**; coarse scales **2**; substrate **1**; state **96**; boundary/readout **4** |
| **Deterministic/stochastic** | deterministic **SUFFICIENT**; stochastic **NOT REQUIRED**; a stochastic alternative is consistent but not selected |
| **Minimal rule content** | three-point stencil + tick + one coefficient b ∈ (0, ½] + **0** hidden state |
| **Verdict** | **UNIQUE MICRODYNAMICS** |

---

## 1. The micro/macro classification (tasks 1 and 2)

| input | belongs to | why |
|---|---|---|
| the coefficient ε | **MICROSCOPIC RULE** | the one free scalar of W(b) |
| the link set | **MICROSCOPIC RULE** | the three-point stencil the update takes as an argument |
| the lattice spacing h | **COARSE GRAINING** | the spacing in D = εh²/τ |
| the sample count N | **COARSE GRAINING** | the number of cells; the limit holds at N = 48, 96, 192 |
| the periodic topology | **BOUNDARY CONDITION** | the ring's boundary |
| the initial state | **BOUNDARY CONDITION** | the initial datum |
| the clock law | **BOUNDARY CONDITION** | a readout map, not in the operator |
| the spectral fingerprints | **BOUNDARY CONDITION** | an input to the readouts, not to the rule |

**2 rule · 2 coarse graining · 4 boundary.**

---

## 2. The minimal rule content (tasks 3 and 6)

| ingredient | status | content |
|---|---|---|
| the three-point stencil | **REQUIRED** | W(b) = b·left + (1−2b)·a + b·right (G_007) |
| the tick | **REQUIRED** | one application per tick; the index is not a state variable (G_102) |
| the coefficient b | **FREE** (0 < b ≤ 1/2) | one free scalar; the range is derived from ρ ≥ 0 (G_007), the value is a boundary (G_095) |
| the hidden state | **NONE** | 0 history arguments, 0 vector indices (G_093/G_101) |
| the deterministic map | **SUFFICIENT** | the surviving update is deterministic (G_104) |

The rule is **closed on the 96-component state**.

---

## 3. The hidden-information count (task 6)

| item | count |
|---|---|
| hidden state variables | **0** |
| free coefficients | **1** (b) |
| coarse-graining scales | **2** (h, τ; only D = b h²/τ is physical) |
| substrate inputs | **1** (the link set) |
| state components | **96** |
| boundary/readout inputs | **4** |

**No hidden variable is required.**

---

## 4. Deterministic or stochastic? (tasks 4 and 5)

| kind | status | why |
|---|---|---|
| deterministic rule | **SUFFICIENT** | the three-point update reproduces the diffusion equation and its continuum limit (G_104) |
| stochastic rule | **NOT REQUIRED** | the surviving update has no noise; the 1/√⟨N⟩ scale (G_005) is not a dynamical ingredient |
| stochastic alternative | **CONSISTENT BUT NOT SELECTED** | a random walk with the same D has the same mean-field limit, but it adds a noise channel the surviving structure does not have |

A stochastic rule is therefore not part of the surviving microdynamics and is not needed to reproduce the field.

---

## 5. The diffusion limit and the reduction test (task 7)

| removed | D | consequence |
|---|---|---|
| b = 0 | **0.000E+000** | frozen state |
| b = 1/2 (nearest-neighbour average) | **5.000E-001** | the same family's fastest member |
| b = 0.2 (canonical step) | **2.000E-001** | a valid diffusion |
| h (lattice spacing) | 2.000E-001 | without h the limit is only a convention |
| τ (the tick) | **0.000E+000** | no tick, no evolution |
| the link set | **0.000E+000** | no operator |
| the initial state | **0.000E+000** | the uniform fixed point |
| the clock law | 2.000E-001 | evolution unchanged (G_105) |
| the fingerprints | 2.000E-001 | evolution unchanged; only readouts lost |

The rule's **form** is what the limit requires; the clock law and the fingerprints do not enter it.

---

## 6. Uniqueness of the form (tasks 4 and 7)

| count | value |
|---|---|
| admissible forms | **1** (the three-point symmetric conservative family W(b)) |
| same family | **1** (the nearest-neighbour average is b = 1/2) |
| refuted alternatives | **3** (spectral cutoff non-local and non-positive; biharmonic non-positive and unstable; identity D = 0) |
| **inequivalent admissible forms** | **0** |

**The minimal microscopic form is unique.** The coefficient b and the scales h, τ are boundaries, not alternative
rules. Different parameter triples can give the same D — `D(0.20, 1, 1) = 0.200000` and `D(0.05, 2, 1) = 0.200000`
— but that is a **parameter degeneracy**, not a different rule form.

---

## 7. Why UNIQUE, not MULTIPLE or INSUFFICIENT

- **Not MULTIPLE:** within the admissible local, constant-coefficient, symmetric, row-sum-conserving class there is
  exactly one form; the alternatives are the same family or refuted, and the stochastic alternative is neither
  required nor selected by the surviving structure.
- **Not INSUFFICIENT:** the form is positively identified, its coefficient and scales are named as boundaries, and the
  hidden state is measured to be zero.
- **UNIQUE:** the minimal microdynamics is the three-point conservative average with one free coefficient.

---

## Classification

**FINAL VERDICT: UNIQUE MICRODYNAMICS.** Eight inputs split **2 / 2 / 4** (rule / coarse graining / boundary);
**0 hidden state**; deterministic **sufficient**; **1** admissible form, **0** inequivalent forms; the rule is the
three-point symmetric conservative average with one coefficient and the continuum limit `D = b h² / τ`.

**Status.** COMPLETE. Tests `Y_G_113_Tests` **9/9**. Core `AT.Core/ResearchXH/MicroscopicRuleAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_113.md`. Registry: added as **Derived** (`microscopic-rule-audit`).
**Group-G count guards bumped:** `Y_G_033` without **81 → 82** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **113 → 114** with survives **99 → 100** and MinimalTimeSector
**99 → 100**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value; the coefficient range **0 < b ≤ 1/2** is G_007's; the
canonical coefficient is **b = 0.25** (the sector's convention). **No spectral fingerprint is quoted** beyond the
operator's own modes. The cubic substrate is forbidden and is not named in the code.

**What would refute the verdict:** an admissible inequivalent local stencil with the same positivity and the same
diffusion limit; a surviving stochastic requirement; a hidden state variable; or a rule with more than one free
scalar.
