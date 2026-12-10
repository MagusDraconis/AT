# ResearchY-G_109 — Primitive Survival Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_109_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/PrimitiveSurvivalAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_109`) · **Verdict:** **CONSISTENT**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible. The
foundational question is:

> **Is persistent Difference required by the AT primitives themselves?**

**Constraints:** no new fields, dynamics, memory channels, vector sectors or source terms. Only the surviving
primitives — **Difference**, **Actualization**, **Spectrum** — are used. Every count is on the canonical **96-cell
ring**; the **cubic substrate is forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**CONSISTENT.** The primitives require the **distinguishability of the state space**, not a persistent non-uniform
occupation. The **capacity** (95 non-constant directions, 49 distinct eigenvalues) is invariant under the evolution;
what decays is the **content** (the excess, i.e. the derived information). In the asymptotic uniform state all three
primitives remain defined.

| Output | Measured |
|---|---|
| **Primitive table** | **Difference** capacity **95** (kernel 1); **Actualization** one total map; **Spectrum** **49** distinct eigenvalues / **96** modes; **3 of 3 survive** |
| **Asymptotic-state table** | uniform, total **96**, excess **6.273E-013**, Shannon **ln 96**, information **0**; Difference **capacity 95 / content 0**, Actualization **identity**, Spectrum **96 modes / 1 occupied** |
| **Consistency table** | **5 of 5 tests pass** |
| **Primitive-survival count** | **3 of 3** |
| **Verdict** | **CONSISTENT** |

---

## 1. Difference formalised (task 1)

The surviving definition is **D_039**: **Difference IS DISTINGUISHABILITY** — "the primitive's semantic content is the
act of distinguishing one state from another. State identity (each mode distinguishable) is therefore the primitive
APPLIED to the state space". **QG_007** records the consequence: "the QUALITY of Difference survives … the 95 states
remain distinct — distinguishability is a property of the state space, separate from the count normalization".

The audit therefore measures two things separately:

| | measure |
|---|---|
| **capacity** (the primitive) | **95** non-constant directions; the state space is 96-dimensional with a **1**-dimensional kernel |
| **content** (a derived quantity) | excess L2 **4.157E+000 → 6.273E-013** (the arithmetic floor; analytic 0) |

The content is the information against the uniform reference, **not** the primitive.

---

## 2. May Difference decay to zero everywhere? (task 2)

**The capacity does not decay; the content does.** The 95 non-constant directions are a property of the state space —
the same 96-cell ring, the same 49 eigenvalues — and they remain distinct at every time. The occupation becomes
uniform, so the *contrast* vanishes, but the *distinguishability* of the states is untouched. The primitive's
surviving definition is the capacity, so **persistent Difference of content is not required**.

---

## 3. Actualization with no Difference content (task 3)

Actualization is the **total update map** `T(ρ) = ρ + εLρ`. It is defined on five sampled states (all outputs
finite), and on the uniform state it is the **identity**:

```
T(uniform) = uniform,   residual 0.000E+000
```

A fixed point is a **valid transition**, not an undefined one. The tick index continues; nothing in the definition
requires the transition to move the state. The **content** of actualization (the update magnitude) falls from
**2.569E-003** to **0.000E+000**, but the operation remains defined.

---

## 4. The Spectrum with one occupied mode (task 4)

| | measured |
|---|---|
| modes | **96** |
| distinct real eigenvalues (1e-12) | **49** (multiplicities 1 + 2×47 + 1) |
| occupied complex modes, canonical state | **3** (k = 0, 1, 95) |
| occupied complex modes, uniform state | **1** (k = 0) |

The spectrum is the **96 modes and their eigenvalues**, a property of the ring and of the update operator; the
occupation is a property of the state. The occupation falls from **3** to **1**, the spectrum does not change. The
recorded 45-level fingerprint is a separate input and is **not quoted** here.

---

## 5. The asymptotic state (task 5)

After **30 000** ticks: total **96.000000**, excess L2 **6.273E-013**, Shannon **4.564348 = ln 96**, information
**0.000E+000**, every cell **1.000000** to the rounding. The state is uniform.

---

## 6. Primitive status in the asymptotic state (task 6)

| primitive | status | defined? |
|---|---|---|
| **Difference** | capacity **95**, content **0** | **yes** — the 95 directions remain distinct |
| **Actualization** | the **identity** on a fixed point | **yes** — a valid transition |
| **Spectrum** | **96** modes, **1** occupied | **yes** — the operator's spectrum is unchanged |

The primitive survival count is **3 of 3**.

---

## 7. Consistency (task 7)

| test | result |
|---|---|
| Difference capacity is invariant | **PASS** — 95 directions, kernel 1 |
| Actualization is a total map | **PASS** — defined on 5 states; identity on uniform to 0 |
| Spectrum is state-independent | **PASS** — 96 modes, 49 eigenvalues at 1e-12 |
| Derived quantities are defined at uniform | **PASS** — g00 = −1, clock = 1, Shannon = ln 96, information = 0, 96 outcomes |
| No primitive requires non-zero content | **PASS** — the definitions are structural; the content is derived |

**The alternative reading is refuted by the surviving documents.** If Difference were the *actual occupation contrast*,
it would vanish at the uniform state and the primitive set would be self-contradictory. But D_039 and QG_007 define it
as **distinguishability of the state space**, separate from the count normalization, and QG_007 explicitly records that
the *quality* survives when the count structure is removed. The audit therefore reads the surviving definition, and
under it **AT remains self-consistent**.

**What is lost is information, not primitives.** The theory's predictions become trivial at the uniform state
(information 0, no structure, no observer — G_108), but no primitive is contradicted. The asymptotic state is a valid
fixed point of the same theory.

---

## Classification

**FINAL VERDICT: CONSISTENT.** Difference is the **capacity** (95 directions) and survives; Actualization is the
**operation** and is defined on the fixed point; Spectrum is the **operator's structure** (96 modes, 49 eigenvalues)
and is state-independent. **3 of 3** primitives survive, **5 of 5** consistency tests pass, and the only decaying
quantity is the **content** — the derived information, not a primitive.

**Status.** COMPLETE. Tests `Y_G_109_Tests` **9/9**. Core `AT.Core/ResearchXH/PrimitiveSurvivalAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_109.md`. Registry: added as **Derived** (`primitive-survival-audit`).
**Group-G count guards bumped:** `Y_G_033` without **77 → 78** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **109 → 110** with survives **95 → 96** and MinimalTimeSector
**95 → 96**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value, on the eigenvalue clustering and on the kernel;
**1e-9** on the occupied-mode rule. The update coefficient is **ε = 0.25**. **No spectral fingerprint is quoted**
beyond the operator's own 96 modes and 49 distinct eigenvalues. The cubic substrate is forbidden and is not named in
the code.

**What would refute the verdict:** a primitive whose definition requires the occupation contrast; a non-total
actualization (undefined on the uniform state); a spectrum that depends on the occupation; a derived quantity that is
singular at uniform; or a surviving document that redefines Difference as the content.
