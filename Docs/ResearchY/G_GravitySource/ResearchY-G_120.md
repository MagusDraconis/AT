# ResearchY-G_120 — Actualization Step Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_120_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/ActualizationStepAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_120`) · **Verdict:** **ACTUALIZATION BOUNDARY**

---

## Question

G_113 found the unique microdynamics, G_114 found the **tick required** and its coefficient a boundary, G_119 found the
remaining shell information **gauge**. So:

> **Does the surviving theory derive the existence of an actualization step?**

**Constraints:** no new primitives, no external time, no observer, no measurement process. Only **Difference**,
**Actualization** and **Spectrum**. Every count is on the canonical **96-cell ring**; the **cubic substrate is
forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**ACTUALIZATION BOUNDARY — nothing in Difference or Spectrum implies a step, and the step carries the entire content of
five negative verdicts.**

| Output | Measured |
|---|---|
| **Step-dependence table** | **14** surviving references: **3** the step itself, **4** per-tick rates, **4** tick counts, **2** limits, **1** tick-free |
| **Primitive-dependence table** | Difference **NO**, Spectrum **NO**, Actualization **YES by its own content** — **1** of 3 implies a step |
| **Unique-information table** | **5** verdicts flip; asymptotic count **1 → 96**; lifetime **19 347 ticks → unbounded**; memory at 100τ **3.7E-44 → 1.0** |
| **Surviving-structure count** | **15 of 27** survive the identity; **12** die |
| **Derivable fraction** | **15/27 = 0.556** of the structures; **0** of the step's own content |
| **Verdict** | **ACTUALIZATION BOUNDARY** |

---

## 1. The step-dependence table (task 1)

| reference | source | kind |
|---|---|---|
| ρ′ = bρ_{i−1} + (1−2b)ρᵢ + bρ_{i+1} | G_113 | **the step** |
| the coefficient b, 0 < b ≤ 1/2 | G_114 | **the step** |
| the counterfactual one-tick update | G_119 | **the step** |
| the decay factor μ_k = cos²(πk/N) | G_106 | per-tick rate |
| the decay rate −ln μ_k | G_106 | per-tick rate |
| D = b h²/τ | G_113 | per-tick rate |
| the stability bound ε λ_max ≤ 2 | G_104 | per-tick rate |
| τ_k = 1/rate | G_106 | tick count |
| the memory table at 1, 10, 100, 1000 τ | G_106 | tick count |
| the observer lifetime 19 347 ticks | G_108 | tick count |
| the peak width 4.5 + 0.499998 t | G_105 | tick count |
| the distinguishable-state count at t → ∞ | G_106 | a limit |
| the equilibrium origin | G_110 | a limit |
| **A, K, g00, clock, orientation, acceleration, flux** | G_104 | **no tick** |

**Exactly one reference class is tick-free, and it is the readout class.** Every rate, every count, every limit and the
step itself need an iteration; the pointwise readouts do not.

---

## 2. Removing the step (tasks 3 and 7)

Replace the update by the **identity** and recompute. **27** surviving structures split **15 / 12**:

**Survive (static sector, unchanged):** A, K, g00, the orientation field, the acceleration field, the flux, the
Dirichlet energy *of a configuration*, the spectrum and its 45 levels, the adjacency and locality, the conserved mean,
the flux quantum 2π/N, the redshift of a static pair, the observable inventory, the kernel theorem, the mode table.

**Die (dynamical sector):** the update law itself, the decay factor (**→ 1**), the decay rate (**→ 0**), the
characteristic time (**→ ∞**), the memory at 100τ (**→ 1.0**), the diffusion constant (**→ 0**), the observer lifetime
(**→ unbounded**), the distinguishable states at t → ∞ (**1 → 96**), the information loss (**→ 0**), the energy decay
(**constant**), the peak width (**→ 4.5**), the approach to equilibrium (**no attractor**).

**Surviving-structure count: 15 of 27; derivable fraction 0.556.** The static half of the theory is complete without any
actualization; the dynamical half exists only by virtue of the iteration.

---

## 3. The unique information (task 6)

| result | with the step | without it |
|---|---|---|
| G_106 information retention | **UNSTABLE** | **STABLE** |
| G_108 observer | **OBSERVER IMPOSSIBLE** | **OBSERVER POSSIBLE** |
| G_111 information inventory | **INFORMATION ABSENT** | **INFORMATION PRESENT** |
| G_110 equilibrium origin | **INITIAL CONDITION ONLY** | **NO EQUILIBRIUM TO REACH** |
| G_105 peak spreading | **width² = 4.5 + 0.499998 t** | **width² = 4.5** |

**Five verdicts flip.** This is the audit's central finding: the theory's negative results — instability, no observer,
no information, an assumed initial condition, spreading — are **properties of the iteration**, not of the structure.
They are **step-conditional**. Remove the step and every one of them reverses, and the theory acquires a different
problem (no equilibrium at all) rather than a better one.

The step's unique information is therefore **1 bit of existence** (present/absent — which is exactly what the flip
measures), **the coefficient b** (a real, boundary since G_114) and **an unbounded index** (the tick count). **0 of it is
derivable** from the other two primitives.

---

## 4. The primitive-dependence table (tasks 4 and 5)

| primitive | implies a step? | measurement |
|---|---|---|
| **Difference** | **NO** | symmetry residual **0**; `b = +0.25` and `b = −0.25` both conserve the mean (residual ≤ 1e-12) — **two signs admissible, zero chosen** |
| **Spectrum** | **NO** | the eigenvalues are static: they supply the *argument* λ_k of the factor and not the factor; a rate needs the unit τ, which G_112 measured as a boundary |
| **Actualization** | **YES — by its own content** | the primitive *is* the iterated map: existence, coefficient, index |

Difference gives a **relation** and is **even in the update parameter**, so it admits both directions and selects
neither; the whole 63-mask family is static (G_118). Spectrum gives a **basis and its eigenvalues**, with no phase
advance attached. Neither contains an iteration count, a step size or a direction. Only **Actualization** does — and that
is a definition, not a derivation: the audit's question was whether the other two imply it, and they do not.

---

## 5. Verdict

**ACTUALIZATION BOUNDARY.** Fourteen surviving references name a tick, and none of them is a readout. Replacing the
update by the identity leaves **15 of 27** structures: the static sector survives exactly and the dynamical sector dies.
**Five verdicts flip**, so the theory's negative results are step-conditional: the field is unstable, the observer
impossible and the information absent *because* it is iterated. Difference is sign-symmetric and Spectrum is static, so
neither implies a step; the step's information is **1 bit + one coefficient + an unbounded index**, none of it derivable.

Remaining open on this front: the step's **existence** (1 bit), its **coefficient** b (boundary, G_114), its **unit** τ
(boundary, G_112), the cell count and the equality rule.
