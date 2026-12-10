# ResearchY-G_114 — Rule Derivation Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_114_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/RuleDerivationAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_114`) · **Verdict:** **BOUNDARY**

---

## Question

G_113 identified the unique minimal microscopic rule `ρ'ᵢ = bρᵢ₋₁ + (1−2b)ρᵢ + bρᵢ₊₁`, one tick, `0 < b ≤ 1/2`,
with `D = b h²/τ`. The reason for the rule was left open. This audit asks:

> **Can the surviving AT primitives — Difference, Actualization, Spectrum — derive it?**

**Constraints:** no new primitives, fields, hidden states, source terms or extra dimensions. Every count is on the
canonical **96-cell ring**; the **cubic substrate is forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**BOUNDARY.** The primitives derive **four of the five structural properties** — conservation, symmetry, constant
coefficients and positivity — but they do **not** derive **locality** (the nearest-neighbour range) and they do **not**
select the **coefficient**. The primitive constraints leave a **48-dimensional** family of symmetric, conservative,
positive circulant rules; the nearest-neighbour assumption reduces it to **1**; the coefficient is the last number.
Uniqueness therefore survives only **conditional** on an input the primitives do not supply.

| Output | Measured |
|---|---|
| **Property table** | **6** rows: **4 DERIVED**, **1 ASSUMED** (locality), **1 BOUNDARY** (the coefficient) |
| **Constraint table** | Difference → conservation + positivity; Spectrum → symmetry + constant coefficients; Actualization → the tick; **none** → locality or the coefficient |
| **Remaining-information count** | **48** parameters after the primitives; **1** after locality; **0** after b |
| **Rule-family dimension** | **48** from the primitives alone; **1** with nearest-neighbour locality; **0** with b fixed |
| **Derivable fraction** | **4 of 5** structural properties (**0.800**); **0 of 49** numeric parameters |
| **Verdict** | **BOUNDARY** |

---

## 1. The property table (tasks 1 and 2)

| property | status | primitive |
|---|---|---|
| conservation (row sum = 1) | **DERIVED** | Difference (count conservation, QG_007) |
| symmetry (real symmetric stencil) | **DERIVED** | Spectrum (real, reflection-invariant) |
| constant coefficients (homogeneity) | **DERIVED** | Spectrum (one vertex orbit, G_103) |
| positivity (non-negative coefficients) | **DERIVED** | Difference (the counting measure is positive) |
| **locality (nearest-neighbour form)** | **ASSUMED** | **none** |
| **the coefficient b** | **BOUNDARY** | **none** |

**4 DERIVED · 1 ASSUMED · 1 BOUNDARY.** The primitives derive the form's symmetry, conservation, homogeneity and
positivity; they do not derive the range or the value.

---

## 2. The constraint table (task 2)

| constraint | primitive | follows? |
|---|---|---|
| conservation | **Difference** | **YES** |
| positivity | **Difference** | **YES** |
| symmetry | **Spectrum** | **YES** |
| constant coefficients | **Spectrum** | **YES** |
| the tick | **Actualization** | **YES** |
| **locality** | **none** | **NO** |
| **the coefficient value** | **none** | **NO** |

No primitive forbids a non-local symmetric conservative update, so the nearest-neighbour range is an input to the
uniqueness proof rather than a consequence of it.

---

## 3. The rule families and the remaining information (tasks 3 and 5)

| family | dimension |
|---|---|
| symmetric circulant conservative positive (primitives alone) | **48** |
| nearest-neighbour (locality assumed) | **1** |
| nearest-neighbour with b fixed | **0** |

A symmetric circulant stochastic matrix on 96 cells is fixed by **49** first-row values (c₀…c₄₈ with c_k = c_{96−k});
the row-sum constraint removes one → **48** free parameters. Adding nearest-neighbour locality (c_k = 0 for k ≥ 2)
leaves **one** (b). Fixing b leaves zero.

**Remaining free information: 48 parameters after the primitive constraints; 1 after the locality assumption; 0 after
b.** The unique rule needs an extra input (locality) and a boundary value (b).

---

## 4. The reduction test (task 4)

| removed | admissible dimension |
|---|---|
| conservation (row sum = 1) | **49** (symmetric circulant without the row-sum constraint) |
| symmetry (real stencil) | **95** (general circulant with the row-sum constraint) |
| **locality (nearest-neighbour)** | **48** (the primitive family) |
| positivity (ρ ≥ 0) | **48** (the dimension is unchanged; the range becomes unbounded) |
| the coefficient b | **1** |
| the tick | **0** (no tick, no rule) |

Removing locality **raises the family from 1 to 48**: the nearest-neighbour form is the assumption that selects the
unique rule.

---

## 5. Does uniqueness survive? (task 6)

**Only conditionally.** The primitives force the *form's* symmetry, conservation, homogeneity and positivity
(**4 of 5** structural properties, **0.800**), but they supply **0 of the 49 numeric parameters** a rule needs. The
primitive family is **48-dimensional**; the unique rule is a one-dimensional subfamily selected by the locality input,
with b the last free number. Uniqueness survives **given** locality; it is not derived by the primitives.

---

## 6. Why BOUNDARY, not DERIVED

- **Not DERIVED:** the unique rule contains information the primitives do not supply — the **nearest-neighbour
  range** (an assumption) and the **coefficient** (a boundary). Removing either breaks the derivation of the unique
  rule (the family returns to 48, or b remains free).
- **BOUNDARY:** the primitives determine the *form* conditional on locality; the range and the value are inputs.

---

## Classification

**FINAL VERDICT: BOUNDARY.** Six properties: **4 DERIVED, 1 ASSUMED, 1 BOUNDARY**; the primitive family is
**48-dimensional** and the unique rule is a **one-dimensional** subfamily selected by the locality assumption; the
derivable fraction is **4 of 5 structural properties** and **0 of 49 numeric parameters**.

**Status.** COMPLETE. Tests `Y_G_114_Tests` **9/9**. Core `AT.Core/ResearchXH/RuleDerivationAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_114.md`. Registry: added as **Derived** (`rule-derivation-audit`).
**Group-G count guards bumped:** `Y_G_033` without **82 → 83** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **114 → 115** with survives **100 → 101** and MinimalTimeSector
**100 → 101**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value; the coefficient range **0 < b ≤ 1/2** is G_007's.
The symmetric circulant family has **49** first-row values with one row-sum constraint. The cubic substrate is
forbidden and is not named in the code.

**What would refute the verdict:** a primitive that forces locality (a surviving result forbidding non-local
symmetric conservative updates); a primitive that fixes b; or a derivation of the nearest-neighbour range from
Difference, Actualization or Spectrum.
