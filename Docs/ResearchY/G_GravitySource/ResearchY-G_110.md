# ResearchY-G_110 — Equilibrium Origin Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_110_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/EquilibriumOriginAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_110`) · **Verdict:** **INITIAL CONDITION ONLY**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible; G_109 found
the primitive set consistent. The uniform state is the unique attractor. This audit asks:

> **Does the surviving theory contain a reason the field is not already at equilibrium?**

**Constraints:** no new primitives, fields, source terms or external forcing. Only surviving AT structure is used.
Every count is on the canonical **96-cell ring**; the **cubic substrate is forbidden** and is not named in the code.
**Prefer refutation.**

---

## Answer

**INITIAL CONDITION ONLY.** The field is not at equilibrium **only because its initial state is assumed non-uniform**.
No surviving structure injects energy, information or a mode; every non-equilibrium quantity decays; the equilibrium
is globally asymptotically stable; and the theory's own **derived initial condition is the uniform state (QG227)**.
The current non-uniform departure is an **ASSUMED** initial datum (G_080), not a derived or emergent departure.

| Output | Measured |
|---|---|
| **Non-equilibrium table** | **8** quantities, all decaying (excess **4.157 → 6.273E-013**, information **9.464E-002 → 0**, occupied non-constant modes **2 → 0**) |
| **Injection mechanism table** | **9** candidates; **0 PRESENT**; total injection **0.000E+000** — energy, information and mode excitation all zero |
| **Attractor table** | unique fixed point (kernel **1**); slowest factor **0.998929 < 1**; max symbol **0**; smallest non-zero magnitude **4.282E-003**; perturbation **1.132E-014** after 1000 ticks |
| **Classification table** | DERIVED departures **0**; **ASSUMED 1** (the initial state); EMERGENT **0**; BOUNDARY/INPUT/ABSENT **4** |
| **Internal explanation count** | **0** |
| **Verdict** | **INITIAL CONDITION ONLY** |

---

## 1. Every surviving non-equilibrium quantity (task 1)

| quantity | initial | at the attractor |
|---|---|---|
| the excess over the mean (L2) | **4.157E+000** | **6.273E-013** |
| the variance of the excess | **1.800E-001** | **4.098E-027** |
| the Dirichlet energy | **3.700E-002** | **8.994E-028** |
| the information ln N − H | **9.464E-002** | **0.000E+000** |
| the non-constant occupied modes | **2** | **0** |
| the clock contrast | **4.427E-001** | **5.818E-014** |
| the acceleration magnitude | **1.634E-002** | **2.665E-015** |
| the density-flux magnitude | **3.924E-002** | **7.994E-015** |

Every one decays. **No quantity prevents convergence.**

---

## 2. Convergence and equilibrium stability (tasks 2 and 4)

The uniform state is the **unique fixed point** (kernel **1**). The slowest non-constant factor is **0.998929 < 1**, the
largest real symbol is **0.000E+000** and the smallest non-zero magnitude is **4.282E-003**. A deterministic
perturbation decays to **1.132E-014** after **1000** ticks. The equilibrium is **globally asymptotically stable** on
the simplex. Stability explains the **convergence**; it does not explain the **departure**.

---

## 3. Every candidate injection mechanism (task 3)

| mechanism | status | injection |
|---|---|---|
| an internal source of ρ | **ABSENT** (G_011) | **0** |
| a memory channel | **ABSENT** (G_093) | 0 |
| a vector sector | **ABSENT** (G_093/E_004) | 0 |
| mode locking | **CLOSED** (G_093) | 0 |
| external forcing | **FORBIDDEN** | 0 |
| the free coefficient ε | **RATE** (G_095) | 0 |
| the link set | **OPERATOR** | 0 |
| the clock/metric maps | **READING** (G_105) | 0 |
| the initial state | **INPUT** (G_080) | 0 |

**0 PRESENT; total injection 0.000E+000.** No surviving structure injects energy, information or mode excitation.
The initial state fixes the departure at **t = 0**, but it is not a mechanism that injects later.

---

## 4. The classification table (task 5)

| item | classification | basis |
|---|---|---|
| the uniform initial condition | **DERIVED** | **QG227** — the initial condition is the uniform critical state ρ_k = 1/K |
| the current non-uniform state | **ASSUMED** | **G_080** — the count is an initial datum; the sector supplies no rule fixing it |
| the departure's decay | **DERIVED** | G_106 — every non-constant factor is cos²(πk/N) < 1 |
| the uniform attractor | **DERIVED** | G_101 / G_106 — the kernel is 1 |
| the free coefficient ε | **BOUNDARY** | G_095 — the operator is supplied, the rate is not |
| the lattice and the count 96 | **BOUNDARY** | G_097 / G_103 — the sampling is an input |
| the clock and metric maps | **INPUT** | G_073–G_079 — readings; they do not enter the evolution (G_105) |
| an internal source of ρ | **ABSENT** | G_011 — the law is homogeneous |

**DERIVED departures: 0 · ASSUMED: 1 · EMERGENT: 0 · BOUNDARY/INPUT/ABSENT: 4.** The **departure itself is
ASSUMED**; its decay and the attractor are DERIVED.

---

## 5. The reduction test (task 6)

| removed | initial excess | converged excess |
|---|---|---|
| **the initial non-uniformity** (set to uniform) | **0.000E+000** | **0.000E+000** |
| the link set (no evolution) | 4.157E+000 | **4.157E+000** (frozen) |
| the step ε (no evolution) | 4.157E+000 | **4.157E+000** (frozen) |
| the lattice (N = 48) | 4.157E+000 | 1.067E-013 |
| the clock/metric maps (readings) | 4.157E+000 | 6.273E-013 |
| the source of ρ (absent) | 4.157E+000 | 6.273E-013 |

**The only removal that removes the departure is the initial non-uniformity.** Removing the link set or the step
freezes the state — the departure persists, but nothing injects it. The lattice, the maps and the (absent) source do
not change the convergence. **No supplied item other than the initial state causes the departure.**

---

## 6. The internal explanation count (task 7)

**Internal explanations: 0. Supplied cause: the initial state.** The theory's own derived initial condition is the
**uniform** state (QG227); the count is an initial datum (G_080); and no surviving structure injects. A non-uniform
current state is therefore an **added datum**, not a derived departure. The success criterion — at least one surviving
structure explaining a persistent departure — is **not met**; the failure criterion — all departures are assumed
initial conditions — is **met**.

---

## Classification

**FINAL VERDICT: INITIAL CONDITION ONLY.** The uniform state is the unique, globally asymptotically stable attractor;
**8** non-equilibrium quantities all decay; **0 of 9** candidate mechanisms is present; the classification contains
**0 derived departures, 1 assumed departure, 0 emergent and 4 inputs**; and the reduction test shows that only the
initial non-uniformity removes the departure. The surviving theory contains **no reason** the field is not already at
equilibrium: the reason is the assumed initial condition, and the theory's own derived initial condition is uniform.

**Status.** COMPLETE. Tests `Y_G_110_Tests` **9/9**. Core `AT.Core/ResearchXH/EquilibriumOriginAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_110.md`. Registry: added as **Derived** (`equilibrium-origin-audit`).
**Group-G count guards bumped:** `Y_G_033` without **78 → 79** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **110 → 111** with survives **96 → 97** and MinimalTimeSector
**96 → 97**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value and on the kernel, **1e-9** on the occupied-mode rule.
The update coefficient is **ε = 0.25**, so the slowest non-constant factor is **0.998929** and the smallest non-zero
symbol magnitude is **4.282E-003**. **No spectral fingerprint is quoted** beyond the operator's own modes. The cubic
substrate is forbidden and is not named in the code.

**What would refute the verdict:** a surviving mechanism with a non-zero injection; a non-constant factor of 1; a
non-uniform fixed point; a removal other than the initial state that removes the departure; or a derivation of a
non-uniform initial condition.
