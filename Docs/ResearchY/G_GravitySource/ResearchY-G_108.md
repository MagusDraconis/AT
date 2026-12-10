# ResearchY-G_108 — Observer Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_108_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/ObserverAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_108`) · **Verdict:** **OBSERVER IMPOSSIBLE**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field, G_105 measured that nothing acts back on it, G_106
measured that every non-constant mode decays and G_107 found no surviving stability source. This audit asks the
question those four leave:

> **Can the surviving G-sector support a persistent observer?**

**Minimal observer:** a **distinguishable non-uniform state**. No new primitives, fields or dynamics are used. Every
count is on the canonical **96-cell ring**; the **cubic substrate is forbidden** and is not named in the code.
**Prefer refutation.**

---

## Answer

**OBSERVER IMPOSSIBLE.** A **transient** observer exists for about **19 300 ticks** (≈ **20.7** characteristic times)
at a **1e-9 relative resolution**; a **persistent** one does not. Every observer property — the bit, memory, the clock
contrast and distinguishability — decays at the same slowest rate, and the only surviving datum is the conserved mean.

| Output | Measured |
|---|---|
| **Observer information table** | bit separation **8.314**; **19 347**-tick lifetime; measured **8.318E-009** at the threshold |
| **Memory-retention table** | **1** at 0τ; **3.677E-001** at 1τ; **4.540E-005** at 10τ; **7.581E-010** at 21τ; **1.509E-013** at 100τ (the arithmetic floor) |
| **Distinguishability table** | family spread **8.510**; lifetime **19 347** ticks; **8.318E-009** at the lifetime |
| **Observer lifetime** | **19 347 ticks** = **20.7 τ** (τ = **933.609** ticks) |
| **Surviving quantities** | **1** independent (the mean); **5** uniform images of it; **0** non-uniform survivors |
| **Verdict** | **OBSERVER IMPOSSIBLE** |

---

## 1. The minimal observer (task 1)

An observer is defined by the minimal thing an observer is for: a **distinguishable non-uniform state**. The audit
encodes one bit in the fundamental mode:

```
A = 1 + 0.6 cos(2πi/96),     B = 1 − 0.6 cos(2πi/96)
```

Both are positive, have the same conserved total **96**, and are separated by L2 **8.314**. Resolution is **1e-9
relative** to the initial separation. The slowest non-constant rate is **1.071E-003** per tick and its characteristic
time is **933.609** ticks.

---

## 2. The observer lifetime (task 2)

| property | initial | threshold (1e-9 relative) | lifetime | measured at lifetime |
|---|---|---|---|---|
| the observer bit | **8.314** | **8.314E-009** | **19 347** | **8.318E-009** |
| memory (excess retention) | **1.000** | **1.000E-009** | **19 347** | **1.000E-009** |
| the clock contrast | **4.427E-001** | **4.427E-010** | **19 347** | **4.002E-010** |
| distinguishability (family spread) | **8.510** | **8.510E-009** | **19 347** | **8.318E-009** |

All four lifetimes are the **same**: `ln(1e9) / r₁ = 19 347` ticks. They agree because every non-constant property is
built from the same modes.

---

## 3. The memory lifetime (task 3)

| characteristic times | ticks | retained |
|---|---|---|
| 0 | 0 | **1.000E+000** |
| 1 | 934 | **3.677E-001** (1/e) |
| 10 | 9 336 | **4.540E-005** (1/e¹⁰) |
| 21 | 19 606 | **7.581E-010** (below the resolution) |
| 100 | 93 361 | **1.509E-013** (the floor; analytic 1/e¹⁰⁰ ≈ 3.72E-044) |

The **1/e lifetime** is **933.6 ticks**; the **resolution lifetime** is **19 347 ticks**. The 100τ measured value is
the **catastrophic-cancellation floor** of differencing values near 1 (G_106 §7), not a persistent memory.

---

## 4. The clock lifetime (task 4)

The clock rate is a pointwise function of ρ, so it homogenises with the field. Its contrast
`(max rate − min rate)/mean rate` starts at **4.427E-001** and reaches the 1e-9 relative threshold at **19 347**
ticks (**4.002E-010** measured).

**There is no periodic clock.** The update's max imaginary symbol is **1.417E-013** (numerically zero), so the field
does not oscillate: the clock is a monotone transient, and after convergence the rate is a **constant**. A static
constant cannot count time.

---

## 5. Distinguishability (task 5)

The eight-state admissible family has an initial spread of **8.510**. At the **19 347**-tick lifetime the spread is
**8.318E-009**, below the **8.510E-009** threshold; after **30 000** ticks every pairwise distance is below **1e-9**.
Configurations become indistinguishable.

---

## 6. The asymptotic state (task 6)

After **30 000** ticks: excess L2 **6.273E-013** (the arithmetic floor), total **96.000000**, range
**[1.000000, 1.000000]**, Shannon **4.564348 = ln 96**, information against uniform **0.000E+000**. The state is
uniform.

---

## 7. What survives (task 7)

| quantity | value | conserved | non-uniform |
|---|---|---|---|
| the mean density (the conserved total) | **1.000E+000** | yes | **no** |
| A = (1/d) ln ρ | **4.545E-014** | yes | **no** |
| K = exp(A) | **1.000E+000** | yes | **no** |
| g00 = −ρ^(2/d) | **−1.000E+000** | yes | **no** |
| the clock rate ρ^(1/d) | **1.000E+000** | yes | **no** |
| the excess over the mean | **6.273E-013** | yes | **no** |

**1 independent survivor** (the mean), **5 uniform images** of it, **0 non-uniform survivors**. The observer's
information is not among them. A number is not an observer.

---

## Defect recorded

The observer lifetime is a **relative** resolution lifetime: at **19 347** ticks the bit separation is **8.318E-009**
against a threshold of **8.314E-009** — **0.05 % above** the line because the rounded lifetime is one tick short of
`ln(1e9)/r₁` exactly. The audit reports the measured value rather than the analytic one and allows a 1 % band. At
100τ the measured retention (**1.509E-013**) is the cancellation floor, not the analytic **3.72E-044**; this is the
same precision artifact G_106 recorded and does not affect the verdict.

---

## Classification

**FINAL VERDICT: OBSERVER IMPOSSIBLE.** A transient observer exists for **≈ 19 300 ticks** (≈ **20.7 τ**); a persistent
one does not. The bit, memory, the clock contrast and distinguishability all decay at the single slowest rate, the
asymptotic state is uniform, and only the conserved mean survives. There is no periodic clock, because the field does
not oscillate.

**Status.** COMPLETE. Tests `Y_G_108_Tests` **9/9**. Core `AT.Core/ResearchXH/ObserverAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_108.md`. Registry: added as **Derived** (`observer-audit`).
**Group-G count guards bumped:** `Y_G_033` without **76 → 77** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **108 → 109** with survives **94 → 95** and MinimalTimeSector
**94 → 95**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value and on the decay rate, **1e-9** for the observer's
resolution threshold. The update coefficient is **ε = 0.25**, so the slowest non-constant rate is **1.071E-003** per
tick and its characteristic time is **933.609** ticks. **No spectral quantity is quoted.** The cubic substrate is
forbidden and is not named in the code.

**What would refute the verdict:** a non-uniform observer property whose lifetime is unbounded; a periodic clock
mode; a non-constant survivor of the asymptotic state; or a distinguishability that does not fall below the
resolution.
