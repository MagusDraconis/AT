# ResearchY-G_104 — Field Reconstruction Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_104_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/FieldReconstructionAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_104`) · **Verdict:** **SCALAR DIFFUSION FIELD**

---

## Question

G_103 established that the surviving sector is a **field**, not a network: **0 of 18** structures network-like,
the network reading's three extra assumptions supplied and unused, and the field reading predicting **7 of 7** of
the six earlier negatives. That verdict licenses one task and no other:

> **Reconstruct AT from the field viewpoint alone.** What is the minimal field object? Which surviving structures are
> variables, derivatives and observables? What class does the update law belong to? Does a continuum limit exist? What
> is the 96-cell ring? Which previous negatives are what a scalar field predicts?

**Constraints:** no new primitives, no new physics, no network assumptions. Only the surviving results are used.
The **cubic substrate is forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**A free, linear, parabolic scalar field on a sampled periodic coordinate — with three pointwise readings and two
derivatives.**

| Output | Measured |
|---|---|
| **Minimal field object** | one real scalar, **96** components, rank **96**, kernel **0**, total **96**, **1** conserved direction, **0** vector indices, **0** history arguments |
| **Role census** | **1** variable · **5** derivatives · **7** observables · **1** equation · **2** sampling · **3** absent — **19** rows, **18** independent |
| **Governing equation class** | **DIFFUSION** — symmetric (residual **0.000E+000**), imaginary symbol **1.417E-013**, real symbol ≤ **0.000E+000**, **1** zero mode, mean residual **1.110E-016**, energy change **−7.917E-005** |
| **Continuum limit** | **∂ₜρ = D ∂ₓ²ρ**, **D = ε h²/τ**; errors **6.323E-004 → 1.577E-004 → 3.940E-005 → 9.850E-006** at N = 24, 48, 96, 192; measured order **2.003 / 2.001 / 2.000** |
| **Ring status** | **DISCRETISATION** — **6 of 8** readouts sampling-invariant, **2** per-hop; the equation is defined at **48** and **192** samples; 96 appears only as **N** |
| **Previous negatives** | **15 of 15** are what a single scalar diffusion field predicts |
| **Field-vocabulary defects** | the "acceleration field" is **0.5 L A** (residual **0.000E+000**); the "flux" is the orientation field (residual **0.000E+000**) and is **not** the conserved current (residual **3.331E-001**) |
| **Refutations** | the **physical-space** reading fails on the dimension mismatch (**d = 3** against a **1-D** coordinate); the **relativistic** reading fails on the parabolic law |

---

## 1. The minimal field formulation

**One variable.**

```
ρ : S¹ → R₊,   positive,   conserved total  Σᵢ ρᵢ = 96  (mean 1;
                the normalisation is a convention because the law is linear)

pointwise readings : A = (1/d) ln ρ,   K = exp(A) = ρ^(1/d),   g00 = −K² = −ρ^(2/d)
first derivative   : ∇A   (the orientation field; the physical acceleration is −∇A)
conserved current  : J = −D ∇ρ,   with   −div J = Lρ
law                : ρₙ₊₁ = ρₙ + ε L ρₙ     (L = the three-point Laplacian on the ring)
continuum limit    : ∂ₜρ = D ∂ₓ²ρ,   D = ε h² / τ,   x = i h,   periodic
```

The canonical state is `1 + 0.6 cos(2πi/96)`: **96** components, minimum **0.4**, maximum **1.6**, total **96**. Its
rank against itself is **96** at G_101's rule **1e-8**; the update's symbol has exactly **one** zero mode at **1e-12**.
The state has **no vector index** (one scalar per site) and the law takes **no history argument** (first order in time).
Those are not omissions — they are the arity that makes the absences below entailed rather than missing.

**What "one field" means.** G_101's warning — one degree of freedom is not one number — is the content of the
reconstruction: **95** directions of the state move under the law and **1** is conserved. The field is a function on the
sampling coordinate, not a scalar parameter.

---

## 2. The reclassified ontology

| Structure | Role | Rank / kernel | Reclassified as | Residual |
|---|---|---|---|---|
| the count density ρ | **variable** | 96 / 0 | the one field | — |
| A = (1/d) ln ρ | observable | 96 / 0 | a pointwise reparametrisation of ρ | **0.000E+000** (closed form ρ = exp(dA)) |
| K = exp(A) | observable | 96 / 0 | the clock rate ρ^(1/d) | **2.220E-016** |
| g00 = −ρ^(2/d) | observable | 96 / 0 | −K² | **2.220E-016** |
| the clock rate ρ^(1/d) | observable | 96 / 0 | the same map through −g00 | — |
| the orientation field | derivative | 95 / 1 | the forward first difference of A | **0.000E+000** |
| the physical acceleration a = −∇A | derivative | **94 / 2** | the orientation field with the opposite sign, on a **centred** stencil — which also annihilates the **Nyquist** mode on an even ring |
| **G_103's "acceleration field"** | derivative | 95 / 1 | **0.5 L A — a second difference** | **0.000E+000** |
| **G_103's "flux"** | derivative | 95 / 1 | **the orientation field — a duplicate** | **0.000E+000** |
| the density flux J = −D∇ρ | derivative | 95 / 1 | **the conserved current** | **1.110E-016** vs the update |
| the update law | **equation** | 95 / 1 | −div J = Lρ | **1.110E-016** |
| the excess ρ − mean | observable | 95 / 1 | a functional that loses the scale | — |
| the total count | observable | 1 / 95 | the conserved scale, not a second field | — |
| the eight readouts | observable | 4 / 92 | a low-rank contraction of ρ | — |
| the link set, the coordinate | **sampling** | — | the stencil and the labelling | — |
| the memory channel, the vector sector, the unified action | **absent** | 0 | G_093's absences | — |

**The point of the table.** Four objects that were named separately — the potential, the rate kernel, the metric
function and the clock rate — are **one number in four variables**. Two objects that were named separately — the
orientation field and the flux — are **one first difference**. The law is not a fifth object: it is the divergence of
the density current. The field content is **one**, and G_103's eighteen structures become **nineteen rows with one
exact duplicate** — **18 independent** objects.

---

## 3. The governing equation class

The class is decided by measurement, with a **centred advection operator beside the law as a control**.

| Property | the law | the advection control | what it decides |
|---|---|---|---|
| symmetry residual `max |mᵢⱼ − mⱼᵢ|` | **0.000E+000** | **1.000E+000** | transport needs an antisymmetric part |
| max imaginary symbol | **1.417E-013** | **1.000E+000** | a transport propagates; a diffusion does not |
| max real symbol | **0.000E+000** | 0 | the diffusion's symbol is non-positive |
| zero modes | **1** | 1 | the mean is conserved exactly |
| mean residual ‖Σ Lρ‖ | **1.110E-016** | ≈ 0 | mass conservation |
| semigroup residual (two half steps vs one) | **1.719E-007** | — | a smoothing semigroup |
| linearity residual | **1.554E-015** | — | a **free** (linear) field |
| Dirichlet-energy change | **−7.917E-005** | — | a gradient flow of the Dirichlet energy |
| min at ε = 1/2 | **0.000E+000** | — | the derived range 0 ≤ ε ≤ 1/2 |
| min at ε = 0.51 | **−4.000E-002** | — | and its failure just past the bound |

**The answer is DIFFUSION.** Precisely: the **linear heat equation** on a periodic coordinate, equivalently a
**continuity equation with Fick's law**, the **gradient flow** of the Dirichlet energy, and a **low-pass semigroup**.
It is **not** a transport equation (antisymmetry **0**, imaginary symbol **0**), **not** a wave equation (first order
in time, no second time derivative), and **not** a restoring relaxation (there is no target other than the uniform
state). The admissible coefficient range **0 ≤ ε ≤ 1/2** is G_007's range, re-derived here from the alternating mode;
the canonical value **ε = 0.25** is the sector's convention, not a fit.

---

## 4. The continuum limit

The same continuum profile `1 + 0.6 cos x` is sampled on `[0, 2π)` at **N = 24, 48, 96, 192** and advanced to the same
physical time (**t = 1**) of `∂ₜρ = ∂ₓ²ρ`. The matched step is **τ = ε h²**, so **D = ε h²/τ = 1**.

| N | h | τ | steps | error vs the heat kernel | order | dispersion error |
|---|---|---|---|---|---|---|
| 24 | 0.2618 | 1.713E-002 | 58 | **6.323E-004** | — | 5.699E-003 |
| 48 | 0.1309 | 4.284E-003 | 233 | **1.577E-004** | **2.003** | 1.427E-003 |
| 96 | 0.0654 | 1.071E-003 | 934 | **3.940E-005** | **2.001** | 3.569E-004 |
| 192 | 0.0327 | 2.677E-004 | 3735 | **9.850E-006** | **2.000** | 8.924E-005 |

The error falls by **4.01×** per doubling and the dispersion error `|λ/h² + 1|` by **4.00×**: the scheme converges at
**second order** to `∂ₜρ = D ∂ₓ²ρ`. The continuum field is therefore well defined. What the limit does **not** supply
is the scale: **h** and **D** are free.

---

## 5. The status of the 96-cell ring

**DISCRETISATION of a periodic 1-D coordinate — within this sector.** The evidence is the sampling test: **6 of 8**
readouts are invariant to **1e-9** under a four-fold change of density, and **2** scale as `h^p` with the exponents
**0.999** (a first difference) and **2.000** (the link-averaged second difference). The equation is defined at 48 and
192 samples; 96 appears in it only as **N**. The hop is the unsupplied lattice spacing, exactly as G_097 recorded.

**Scope.** The count **96** is load-bearing for the spectral and matter fingerprints (the **45** levels, the record
**1152 = 2 × 6 × 96**, the unique subset of **63**). This audit does **not** re-derive those and does **not** quote a
spectral quantity. Within the field sector the sampling is unobservable except through **h**.

---

## 6. Every previous negative expected for a scalar field

| Audit | Negative | Measured | Why a scalar diffusion field predicts it |
|---|---|---|---|
| G_097 | the pattern's centroid shift | **0.000E+000** | a divergence has vanishing first moment |
| G_097 | the width law | **2.500E-001** | `width² = 2εt` |
| G_098 | the transport/diffusion ratio | **0.000E+000** | the operator is symmetric |
| G_098/099 | the orientation bits supplied | **0.000E+000** | a symmetric stencil stores none |
| G_099 | the preserved automorphisms | **192** | an isotropic second difference |
| G_101 | the conserved directions | **1** | the divergence form's zero mode |
| G_102 | the rank a candidate can add | **0.000E+000** | every candidate is a functional of the one field |
| G_093 | the memory channel | **0** | the law takes 0 history arguments |
| G_093 | the vector sector | **0** | one scalar per site has no vector index |
| G_095 | the dynamical coefficient | **1** free | a diffusion has one coefficient D |
| G_011 | an internal source of ρ | **0.000E+000** | the uniform state is annihilated |
| G_097 | the hop length | **unsupplied** | a discretisation's spacing is not in its equation |
| G_103 | the potential flux = the orientation field | **0.000E+000** | both are the forward first difference of A |
| G_103 | the "acceleration field" is a Laplacian | **2.000** | 0.5 L A is a second difference |
| G_043 | the observables are not all local | — | the equation is local; the functionals are global |

**15 of 15 agree.** These are not six deficits reinterpreted: they are the field's kinetic term, its arity and its
discretisation, measured.

---

## 7. The defects the field vocabulary exposes

1. **The object G_103 called "the acceleration field" is a Laplacian.** `−meanⱼ(Aⱼ − Aᵢ) = 0.5 L A`, residual
   **0.000E+000**, and its differential-order exponent is **2.000**. The physical acceleration is `−∇A`, which is the
   orientation field negated. The network vocabulary made the averaged difference read as a gradient; the field
   vocabulary makes it visibly a second difference.
2. **The object G_103 called "the flux" is a duplicate of the orientation field.** Both are the forward first
   difference of A, residual **0.000E+000**. The inventory counted one structure twice, so G_103's eighteen rows carry
   one duplicate.
3. **Neither is the conserved current.** The current whose divergence is the update is **J = −D∇ρ**. The potential flux
   is `∇A`, and a best proportional fit to `∇ρ` leaves residual **3.331E-001**. The row named "the flux" is therefore
   not the object the continuity form needs.
4. **The geometric exponent and the coordinate's dimension do not match.** The maps use **d = 3**; the sampled
   coordinate is **1-D**. This is reported as a mismatch, not smoothed over.
5. **The equation is local but the observables are not all local.** The total, the maximum and the two-site ratio are
   set functionals. A claim that "all observables are local" is refuted.

None of these changes a G_103 verdict: both objects remain local, so the headline **0 network-like** stands. What
changes is the **name and the count**.

---

## 8. The remaining unresolved structures

| Structure | Status | Why |
|---|---|---|
| the lattice spacing h | **UNSUPPLIED** | the continuum limit exists; its physical scale does not |
| the diffusion constant D = ε h²/τ | **FREE** | the operator is supplied, the rate is not; 0 ≤ ε ≤ 1/2 is derived |
| the exponent d = 3 | **INPUT — AND A DIMENSION MISMATCH** | the maps use 3-D; the coordinate is 1-D |
| the identity of the coordinate | **UNDECIDED** | physical space or an internal/spectral coordinate is not fixed |
| the periodic topology | **INPUT** | no result selects S¹ |
| the source of ρ | **ABSENT** | the law is homogeneous; the source is imported (G_011) |
| the unified action | **ABSENT** | a gradient flow exists, an action does not (G_093) |
| the count 96 | **NOT DERIVED IN THIS SECTOR** | the equation is defined at any N |
| the clock law's form | **INPUT** | only F(0) = 1, F′(0) = 2 are forced (G_073–G_079) |
| the observables' locality | **REFUTED AS A UNIVERSAL CLAIM** | the equation is local; the functionals are global |
| a Lorentzian/relativistic reading | **REFUTED** | first order in time and parabolic: no light cone, no wave sector |

---

## Classification

**FINAL VERDICT: SCALAR DIFFUSION FIELD.** One real scalar per site (96 components, rank 96, one conserved
direction, 0 vector indices, 0 history arguments). **1** variable, **5** derivatives, **7** observables, **1**
equation, **2** sampling structures and **3** absent closures. The law is a **linear, symmetric, mass-conserving
diffusion** with one zero mode, one free coefficient and a **second-order** continuum limit. The sampling is a
**DISCRETISATION**. **15 of 15** previous negatives are field predictions. The field vocabulary exposes **two naming
defects** and **two refutations**.

**Status.** COMPLETE. Tests `Y_G_104_Tests` **9/9**. Core `AT.Core/ResearchXH/FieldReconstructionAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_104.md`. Registry: added as **Derived** (`field-reconstruction-audit`).
**Group-G count guards bumped:** `Y_G_033` without **72 → 73** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **104 → 105** with survives **90 → 91** and MinimalTimeSector
**90 → 91**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value, **exact** where an identity holds, **1e-9** for the
support-radius detection rule, **1e-2** for the width law. **No spectral quantity is quoted.** The cubic substrate is
forbidden and is not named in the code.

**What would refute the reconstruction:** a surviving structure that is not a functional of the one scalar; an
observable that needs a second field; a nonzero antisymmetric part in the update; a negative eigenvalue of the
Laplacian; or a readout that fails to converge under refinement.
