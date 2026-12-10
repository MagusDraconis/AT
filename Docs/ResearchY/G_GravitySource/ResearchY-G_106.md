# ResearchY-G_106 — Information Retention Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_106_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/InformationRetentionAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_106`) · **Verdict:** **UNSTABLE**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field and G_105 measured that no gravity/clock
quantity acts back on it. The remaining question is what that means for information:

> **Can the surviving field carry stable, non-constant information indefinitely?**

**Constraints:** no new fields, source terms, memory channels, vector sectors, nonlinearities or external constraints.
Only surviving structure is used. Every count is on the canonical **96-cell ring**; the **cubic substrate is
forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**UNSTABLE — every non-constant configuration decays toward the constant mode and the information is asymptotically
erased.** The only datum that survives is the conserved mean, one real number.

| Output | Measured |
|---|---|
| **Non-constant configurations** | **95** state dimensions: **48** real non-constant modes (47 double cos/sin + 1 Nyquist) |
| **Persistent-mode count** | **0** — zero-decay **0**, asymptotically persistent **0**, bounded-decay plateaus **0** |
| **Slowest mode** | k = 1: factor **0.998929**, rate **1.071E-003** per tick, characteristic time **933.6** ticks |
| **Attractor count** | **1** per conserved total (the uniform state); **0** non-constant fixed points; kernel **1** |
| **Distinguishable states** | **1** per conserved total; **0** non-constant; a 1-unit total difference remains separated by **1.021E-001** |
| **Memory at 1 / 10 / 100 / 1000 τ** | **3.677E-001** / **4.540E-005** / **3.720E-044** / **0** |
| **Information at 10⁴ ticks** | **4.474E-011** (from **9.464E-002** at t = 0) |
| **Classification** | **UNSTABLE** |

---

## 1. Every non-constant configuration (task 1)

The state is one real scalar on 96 sites with one conserved direction. The non-constant subspace is therefore
**95-dimensional**. Its real spectral basis is **48 modes**: k = 1…47 (each a cos/sin pair) and k = 48 (the Nyquist
mode). There is no other way to be non-constant: every admissible state is a positive superposition of a constant and
these modes.

---

## 2. Spectral decay (task 2)

The update is `ρ → ρ + εLρ` with **ε = 0.25**, so the mode factor is exactly

```
μ_k = 1 + ε λ_k = cos²(π k / 96),     λ_k = −2(1 − cos(2πk/96))
```

and the rate is `−ln μ_k` per tick. Representative rows (the full table has all 49 real modes):

| k | symbol λ_k | factor μ_k | rate | τ = 1/rate | amplitude at 1000 ticks |
|---|---|---|---|---|---|
| 0 | 0.000E+000 | 1.000E+000 | **0.000E+000** | ∞ | **1.000E+000** |
| 1 | −4.282E-003 | 9.989E-001 | **1.071E-003** | **933.609** | 3.426E-001 |
| 2 | −1.711E-002 | 9.957E-001 | 4.287E-003 | 233.277 | 1.375E-002 |
| 4 | −6.815E-002 | 9.830E-001 | 1.718E-002 | 58.194 | 3.445E-008 |
| 8 | −2.679E-001 | 9.330E-001 | 6.934E-002 | 14.422 | 7.719E-031 |
| 16 | −1.000E+000 | 7.500E-001 | 2.877E-001 | 3.476 | 1.151E-125 |
| 24 | −2.000E+000 | 5.000E-001 | 6.931E-001 | 1.443 | 9.333E-302 |
| 32 | −3.000E+000 | 2.500E-001 | 1.386E+000 | 0.721 | 0.000E+000 |
| 47 | −3.996E+000 | 1.071E-003 | 6.840E+000 | 0.146 | 0.000E+000 |
| 48 | −4.000E+000 | **0.000E+000** | ∞ | 0 | 0.000E+000 |

**Every k ≥ 1 decays.** The only zero rate is k = 0, the constant. The rate spread is **6.84** to **∞** across the
non-constant modes, and the slowest characteristic time is **933.6 ticks**.

---

## 3. Information loss (task 3)

Four independent metrics on the canonical state `1 + 0.6 cos(2πi/96)` (whose excess is exactly the fundamental mode):

| ticks | L2 of excess | variance | mode amplitude | Shannon H | information ln96 − H | retention |
|---|---|---|---|---|---|---|
| 0 | **4.157E+000** | **1.800E-001** | **6.000E-001** | 4.469709 | **9.464E-002** | **1.000E+000** |
| 1 | 4.152E+000 | 1.796E-001 | 5.994E-001 | 4.469923 | 9.443E-002 | 9.989E-001 |
| 10 | 4.113E+000 | 1.762E-001 | 5.936E-001 | 4.471825 | 9.252E-002 | 9.893E-001 |
| 100 | 3.735E+000 | 1.453E-001 | 5.391E-001 | 4.488767 | 7.558E-002 | 8.984E-001 |
| 1000 | 1.424E+000 | 2.113E-002 | 2.056E-001 | 4.553726 | 1.062E-002 | 3.426E-001 |
| 10000 | 9.268E-005 | 8.948E-011 | 1.338E-005 | 4.564348 | **4.474E-011** | 2.230E-005 |
| 100000 | 6.273E-013 * | 4.098E-027 | 8.973E-014 * | 4.564348 | **0.000E+000** | 1.509E-013 * |

`ln 96 = 4.564348`: Shannon entropy rises to the uniform maximum while the information against the uniform
reference falls to zero. All four metrics agree. **\*** the 100 000-tick row is the **arithmetic floor**, not the law
(see §7).

---

## 4. Zero decay, bounded decay, asymptotic persistence (task 4)

| test | count | conclusion |
|---|---|---|
| non-constant modes with rate **0** | **0** | none |
| non-constant modes with a bounded-decay plateau | **0** | the limit of every decaying mode is 0 |
| non-constant modes with asymptotic persistence | **0** | the amplitude reaches 0 |

**Persistent-mode count: 0.** Only the constant mode has rate **exactly 0**; it carries the conserved mean and no
configuration information.

---

## 5. The attractor set (task 5)

`U(ρ) = 0` is `Lρ = 0`. The kernel is **one-dimensional** (the constants), measured from the update's real symbol at
**1e-12**; the smallest non-zero symbol is **4.282E-003**. Therefore:

- **attractors per conserved total: 1** — the uniform state at that mean;
- **non-constant fixed points: 0**;
- over all totals the attractor set is a **one-parameter family** (the mean).

A localized peak converges to the uniform state with residual L2 **8.854E-013** after **30 000** ticks.

---

## 6. Memory retention (task 6)

The fundamental mode's characteristic time is **933.6 ticks**, so the retained non-constant signal after `m`
characteristic times is `μ₁^(mτ₁) = exp(−m)`:

| characteristic times | ticks | retained |
|---|---|---|
| 1 | 934 | **3.677E-001** (= 1/e) |
| 10 | 9 336 | **4.540E-005** (= 1/e¹⁰) |
| 100 | 93 361 | **3.720E-044** (= 1/e¹⁰⁰) |
| 1000 | 933 609 | **0** (< 1e-300) |

Memory is **exponentially erased**, at the single slowest rate. There is no second, slower channel.

---

## 7. The reduction test (task 7)

Eight deterministic admissible states with total 96 and different shapes (two cosine phases, two localized peaks, an
alternating state, a second harmonic, a half-flat state and a sign-flipped cosine) are evolved **30 000 ticks**
(the slowest mode has then fallen by `exp(−32.1)`).

| measurement | value |
|---|---|
| max pairwise distance at convergence | **1.246E-012** |
| …after removing the conserved mean | **1.246E-012** |
| distinguishable states per conserved total | **1** |
| distinguishable non-constant states | **0** |
| a 1-unit difference in total | **1.021E-001** (the mean remains distinguishable) |

Every non-constant difference is gone; the only surviving label is the conserved mean, **one real number**.

**The numerical floor.** At 100 000 ticks the measured residual is **6.273E-013**, while the analytic
`μ₁^100000 = exp(−107.1)` is **≈1E-47**. This is the **catastrophic-cancellation floor** of differencing values near
1 in double precision, not a persistent mode: it is **12 orders** below the initial signal, it is absent from the
10 000-tick row (**2.230E-005**, matching the analytic value), and it does not grow. The audit records it as a defect
of measurement precision, not of the theory. The conclusion — asymptotic erasure — follows from the exact factor
`cos²(πk/N) < 1` for every k ≥ 1.

---

## Classification

**FINAL VERDICT: UNSTABLE.** In the information sense, the field is **not** a memory: every non-constant mode decays
geometrically, the only zero-decay mode is the constant, there are **0** non-constant fixed points, the attractor set
is the uniform state (one per conserved total), memory falls as `exp(−m)` over characteristic times, and the
asymptotic distinguishable-state count is **1 per total with 0 non-constant states**. The conserved mode itself is
stable — but it carries one number, not a configuration. This is the expected behaviour of a linear diffusion
equation, and it is recorded as a refutation, not a defect: the surviving field cannot store information.

**Status.** COMPLETE. Tests `Y_G_106_Tests` **9/9**. Core `AT.Core/ResearchXH/InformationRetentionAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_106.md`. Registry: added as **Derived** (`information-retention-audit`).
**Group-G count guards bumped:** `Y_G_033` without **74 → 75** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **106 → 107** with survives **92 → 93** and MinimalTimeSector
**92 → 93**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value and on the mode factors, **1e-9** for the asymptotic
distinguishable-state rule. The update coefficient is **ε = 0.25** (the sector's convention), so `μ_k = cos²(πk/N)`.
**No spectral quantity is quoted.** The cubic substrate is forbidden and is not named in the code.

**What would refute the verdict:** a non-constant mode with factor exactly 1; a non-zero limit amplitude for a
decaying mode; a non-constant solution of `Lρ = 0`; a second, slower memory channel; or two admissible states that
remain distinguishable after the mean is removed.
