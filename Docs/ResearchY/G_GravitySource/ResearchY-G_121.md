# ResearchY-G_121 — Actualization Content Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_121_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/ActualizationContentAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_121`) · **Verdict:** **ACTUALIZATION OPEN**

---

## Question

G_120 measured that the **existence** of the tick is not derived (ACTUALIZATION BOUNDARY) and that removing the update
leaves **15 of 27** structures intact. So:

> **What is the minimal mathematical content of Actualization?**

**Constraints:** no new primitives, **no locality assumption**, **no diffusion assumption**, no external time. Only
**Difference**, **Actualization** and **Spectrum**. Every count is on the canonical **96-cell ring**; the **cubic
substrate is forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**ACTUALIZATION OPEN — the primitives admit a 4560-dimensional operator family, and locality is what collapses it.**

| Output | Measured |
|---|---|
| **Actualization content table** | **17** consequences: **2** need no step, **3** need any step, **7** a specific step, **5** repeated steps; the four parts are **1 bit + the operator + a real + an unbounded index** |
| **Operator family table** | **10** operators: **9** admissible, **1** inadmissible (`ε λ_max = 2.4 > 2`), **8** with asymptotic count **1**; characteristic time spans **25.4 → 4670.0 ticks** (factor **184**) |
| **Required-information count** | **1 bit** (identity or not) + **4560** weights; under locality: **1 bit + ~491 bits + 1 real** |
| **Family dimension** | **4560** → **48** (translation invariance) → **1** (nearest-neighbour) → **0** (the coefficient's value) |
| **Derivable fraction** | **2/17 = 0.118** of the consequences; **0.000** of the operator's 4560 weights |
| **Verdict** | **ACTUALIZATION OPEN** |

---

## 1. The Actualization content table (tasks 1–3)

Actualization separates into four **independent** parts: **step existence** (1 bit), the **update rule** (the operator),
the **coefficient** (a real) and the **iteration count** (an unbounded integer). Only the first is a single bit; the rest
is a family, and the consequences distribute across the parts as follows.

| consequence | requires | without step | any step | the sector's step |
|---|---|---|---|---|
| conservation of the mean | **no step** | conserved | conserved | conserved |
| positivity of the state | **no step** | preserved | preserved | preserved |
| a non-trivial dynamics | any step | none | present | present |
| decay of every non-constant mode | any step | no decay | all decay | all decay |
| the asymptotic count | any step | 96 | **1** | **1** |
| the decay rate | specific step | 0 | operator-specific | 1.071E-3 |
| the characteristic time | specific step | unbounded | operator-specific | 933.6 ticks |
| the diffusion constant D | specific step | 0 | operator-specific | finite |
| the peak-width law | specific step | 4.5 | operator-specific | 4.5 + 0.499998 t |
| the stability bound | specific step | vacuous | λ_max-dependent | 8.0 |
| the one-tick distinguishability | specific step | 96 | 95 or 96 | **95** |
| G_119's counterfactual | specific step | no change | operator-specific | 1.124E-14 |
| the memory table | repeated | 1.0 at every horizon | operator-specific | 3.720E-44 |
| the observer lifetime | repeated | unbounded | operator-specific | 19 347 ticks |
| the attractor | repeated | every state fixed | the uniform state | the uniform state |
| the information loss at t → ∞ | repeated | 0 | complete | complete |
| the energy decay | repeated | constant | monotone | monotone |

**The asymptotic count is 1 for every admissible member** — the family's freedom is not in *whether* the excess decays
but in *how fast*.

---

## 2. The operator family table (tasks 5 and 6)

The primitives force exactly three things: **symmetry** (Difference's exchange), **conservation** (row sums one) and
**positivity** (non-negative entries). Those are the **symmetric doubly stochastic matrices**, whose off-diagonal
weights are `N(N−1)/2 = 4560` free non-negative numbers. **The identity is one of its members.**

| operator | k | ε | λ_max | admissible | slowest factor | τ (ticks) |
|---|---|---|---|---|---|---|
| **the identity** | — | 0 | 0 | **yes** | **1.0** | ∞ |
| U = 1 − 0.05 L(1) | 1 | 0.050 | 4.000000 | yes | 0.999786 | **4670.0** |
| U = 1 − 0.25 L(1) | 1 | 0.250 | 4.000000 | yes | 0.998929 | **933.6** |
| U = 1 − 0.10 L(2) | 2 | 0.100 | 6.249689 | yes | 0.997861 | 467.0 |
| U = 1 − 0.30 L(2) | 2 | 0.300 | 6.249689 | yes | 0.993582 | 155.3 |
| U = 1 − 0.10 L(3) | 3 | 0.100 | 8.628626 | yes | 0.994018 | 166.7 |
| U = 1 − 0.23 L(3) | 3 | 0.230 | 8.628626 | yes | 0.986241 | 72.2 |
| U = 1 − 0.15 L(4) | 4 | 0.150 | 11.030011 | yes | 0.980804 | 51.6 |
| U = 1 − 0.10 L(6) | 6 | 0.100 | 15.837372 | yes | 0.961365 | **25.4** |
| U = 1 − 0.60 L(1) | 1 | 0.600 | 4.000000 | **NO** | — | — |

**τ spans 25.4 → 4670.0 ticks, a factor of 184**, while the asymptotic count is **1** for all eight admissible members.
The single inadmissible entry is excluded by `ε λ_max ≤ 2`, which is the **positivity of the diagonal**.

**Family dimension:** **4560** (weights) → **48** (translation invariance, one weight per link class) → **1** (nearest
neighbour, the coefficient b) → **0** (b's value, still an interval, G_114).

---

## 3. The required information (task 4)

| item | cost |
|---|---|
| the identity versus any update | **1 bit** |
| the operator inside the primitive family | **4560** real weights |
| + translation invariance | **48** real weights |
| + nearest-neighbour locality | **1** real weight, plus **~491 bits** of locality (G_115) |
| + the coefficient's value | **0** weights — the form is fixed and the value is not |
| the iteration count | an **unbounded integer** |

**Distinguishing the identity from a diffusion costs 1 bit plus (locality + one real); distinguishing a diffusion from an
arbitrary update costs the 4560-family.** The intermediate reading — that the primitives pick out the diffusion — is
exactly the reading G_115 refuted: locality is an input worth ~490.7 bits.

---

## 4. The bound that is not vacuous here

G_118 measured that `ε λ_max ≤ 2` excludes **nothing** from the shell-mask family, because the mask is not the evolution
operator. Applied to the **operator** the same inequality is **exactly the positivity of the diagonal**, and it removes
`ε = 0.6` for the nearest-neighbour graph from the family. One inequality, vacuous on one object and binding on
another — which is why the four parts of Actualization have to be separated before anything is called "derived".

---

## 5. Verdict

**ACTUALIZATION OPEN.** Of the 17 surviving consequences of Actualization, **2** hold without any step, **3** need any
non-identity step, **7** need a specific step and **5** need repeated steps. The maximal family the primitives admit is
**4560-dimensional** and contains the identity; **every collapse after that is an input** — translation invariance (48),
locality (1, ~491 bits), the coefficient's value (0, a boundary), the iteration count (unbounded). Across the admissible
family the characteristic time spans a factor of **184** while the asymptotic count stays 1.

G_113's uniqueness is therefore **conditional on locality**, and this audit forbids that assumption: it leaves the
family open. Remaining open: the **4560 weights** (or 48, or 1 + the locality datum), the **coefficient's value**, the
**iteration count** and the **unit τ**.
