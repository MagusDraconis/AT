# ResearchY-G_119 — Shell Bit Information Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_119_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/ShellBitAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_119`) · **Verdict:** **GAUGE INFORMATION**

---

## Question

G_118 measured the shell mask at **5.977 bits**, found no primitive excluding any of the **63** masks, and found the
mask altering the spectral bookkeeping while leaving the **observables, locality and dynamics** alone. So:

> **Do shell-mask bits carry physical information?**

**Constraints:** no new primitives, no new observables, only surviving structure. Every count is on the canonical
**96-cell ring**; the **cubic substrate is forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**GAUGE INFORMATION — no shell-mask bit moves a single observable.** Of the **13** surviving claims **9** are
mask-sensitive and **2** are observable-typed, and **the intersection is empty**. The two observable-typed claims — the
clock rate and the redshift — are **mask-free to the last digit**; every claim that moves across the 63 masks is a
bookkeeping object. The four-way ladder resolves the bits to **EFFECTIVE** (a prediction no observable reads *does*
move), and the binary the question asks resolves that to **GAUGE**, because gauge here means **unmeasurable**.

| Output | Measured |
|---|---|
| **Observable table** | **13** claims: **2** observable-typed, **9** mask-sensitive, **0 BOTH**, **2** observable-typed and mask-free |
| **Dynamical table** | operator **0/63**, rates **0/63**, mean **0/63**, energy **0/63**, adjacency **0/63**; coefficient **62/63**, fold **62/63**, mode table **62/63**; counterfactual update **62/63** |
| **Equivalence classes** | by observables **1**, by dynamics **1**, by adjacency **1**, by level count **14**, by (D, fold) **63**, by multiset **62**, by labelled table **63** |
| **Surviving information** | **0.000 bits** (observable quotient); 5.954 bits in the multiset; 5.977 bits in the labelled table |
| **Classification** | **EFFECTIVE** on the four-way ladder; **GAUGE** as the binary verdict |
| **Verdict** | **GAUGE INFORMATION** |

---

## 1. The observable table (tasks 1 and 2)

| claim | symbol | distinct values over 63 masks | observable-typed | varies |
|---|---|---|---|---|
| the clock law ρ^(1/d) | ClockRateAT | **1** | **yes** | **no** |
| the redshift law 1 + z = exp(−x) | RedshiftAT | **1** | **yes** | **no** |
| the flux quantum 2π/N | CycleHolonomy | 1 | no | no |
| the long-wavelength power law is 2 | PowerLaw | 1 | no | no |
| the flow conserves the norm | Norm | 1 | no | no |
| the kernel is a union of Fourier modes | KernelStructure | >1 | no | **yes** |
| the amplitude/phase split | AmplitudePhase | >1 | no | **yes** |
| the free room | FreeRoom | >1 | no | **yes** |
| the trace | LaplacianTrace | >1 | no | **yes** |
| the level count | DistinctLevels | **14** | no | **yes** |
| the maximum eigenvalue | ModeEigenvalues | >1 | no | **yes** |
| the effective coefficient D = Σr² | Coefficient | **51** | no | **yes** |
| the dispersion fold channel | FirstFold | >1 | no | **yes** |

**9 mask-sensitive, 2 observable-typed, 0 both.** Observability is decided by the repository's own inventory
(`ObservableReconstructionAudit.Observables` + `TemporalCoreTestAudit.PureObservables`), and
`NoObservableIsSpectral()` measures **0** of the inventory's entries naming a spectral object — so no observable *can*
be moved by a datum only the spectrum carries.

---

## 2. The dynamical table (task 3)

| quantity | masks that change it (of 63) |
|---|---|
| the one-tick map **as the theory uses it** | **0** |
| the one-tick map **if the mask drove it** (counterfactual) | **62** |
| the decay rates μ_k | **0** |
| the conserved mean | **0** |
| the Dirichlet energy and its decay | **0** |
| the adjacency | **0** |
| the kinetic coefficient D | **62** |
| the dispersion fold channel | **62** |
| the labelled mode table | **62** |

The counterfactual is the audit's sharpest instrument: a hypothetical update built from the mask's own symbol changes
the one-tick state for **62** of the 63 masks, so **the mask is capable of changing the dynamics and does not**. The
operator is the three-point stencil with step 0.25 (G_113), and the **singleton mask {1} reproduces it exactly**
(residual ≤ 1e-12).

**Probe recorded, because the count is probe-dependent.** The counterfactual is applied to a **single unit peak**, which
excites every shell and makes the mask's action injective (**62**). A near-uniform state gives **0** (every action
vanishes) and the alternating state gives **39** (at the Nyquist mode every *even* shell contributes nothing, so masks
with the same odd-shell count coincide). The probe is stated rather than silently chosen — the same discipline the
numerical reproducibility rules require of a tolerance.

---

## 3. The equivalence classes (tasks 6 and 7)

| quotient | classes | bits |
|---|---|---|
| by the observables | **1** | **0.000** |
| by the dynamics | **1** | **0.000** |
| by the adjacency | **1** | **0.000** |
| by the level count | **14** | 3.807 |
| by (coefficient, fold) | **63** | 5.977 |
| by the mode-table multiset | **62** | 5.954 |
| by the labelled mode table | **63** | 5.977 |

**Surviving information under the observable quotient: 0 bits.** The three observable-side quotients collapse the
family to a single class: no measurement can tell the 63 masks apart.

**And the information is not a redundancy.** `(D, fold)` is **injective** on the family (**63 classes**) and the labelled
mode tables are all distinct, so the masks are fully distinguishable *to each other* — the bits are real. They are
merely invisible to every observable. That is exactly why the label is **EFFECTIVE** rather than a strict gauge orbit,
and why the binary verdict still reads GAUGE: the binary asks only whether a physical prediction moves.

---

## 4. The classification ladder (task 5)

The ladder is a function of measured booleans, applied in order:

| rung | condition | measured |
|---|---|---|
| **PHYSICAL** | an observable moves | **no** (0 of 2 observable-typed claims move) |
| **EFFECTIVE** | a prediction moves that no observable reads | **yes** (D, fold, mode table move for 62/63) |
| **COORDINATE** | only the labelling moves | — |
| **GAUGE** | nothing moves | — |

**Classification: EFFECTIVE.** The binary verdict the question asks — physical or gauge — resolves to **GAUGE
INFORMATION**, with the audit stating precisely how much is unmeasurable: **all 5.977 bits**.

---

## 5. Verdict

**GAUGE INFORMATION.** No shell-mask bit moves a single observable. Nine of the thirteen claims are mask-sensitive, two
are observable-typed, and the intersection is empty. The dynamics is mask-free at the operator, and the counterfactual
shows the mask *could* move it and does not (62/63). The observable, dynamical and adjacency quotients each leave **one
class and zero bits**, while `(D, fold)` and the labelled mode table separate all **63** masks — so the bits are a real,
non-redundant, unobservable **effective parameter** of the kinematic layer.

Remaining open on this front: the mask (5.977 bits, **effective**), the 49 free level values, the equality rule, the
scales h and τ and the cell count. What changes is what the bits can be used for: any future claim that the fingerprint
is *required* for a physical prediction must name the observable it moves — and this audit measures that the set of such
observables is **empty**.
