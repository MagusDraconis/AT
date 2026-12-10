# ResearchY-G_112 — Diffusion Status Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_112_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/DiffusionStatusAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_112`) · **Verdict:** **EFFECTIVE**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field; G_105 measured no backreaction; G_106 measured
that every non-constant mode decays; G_107 found no stability source; G_108 found the observer impossible; G_109 found
the primitive set consistent; G_110 found the departure to be an initial condition; G_111 found information absent.
The surviving G readouts are explained by

```
∂ₜρ = D ∂ₓ²ρ.
```

**Is that law fundamental, or effective?**

**Constraints:** no new primitives, fields, source terms, consciousness or hidden particles. Only surviving results are
used. Every count is on the canonical **96-cell ring**; the **cubic substrate is forbidden** and is not named in the
code. **Prefer refutation.**

---

## Answer

**EFFECTIVE.** The law explains the dynamics and the readouts **once its inputs are supplied**, but it supplies
**none** of them. Eleven inputs are required and **zero** are derivable from diffusion; the coverage is **6 of 12**
structures; and the reverse test finds a **minimum missing structure of 4** items to derive the law (tick, step, link
set, lattice spacing) and **9** to derive the full sector. The microscopic dynamics is the **actualization tick**,
which the theory does not derive.

| Output | Measured |
|---|---|
| **Input/output table** | **11** inputs against **6** outputs (ratio **1.83**); every output is a function of the inputs |
| **Fundamental-vs-effective table** | **0** inputs derivable from diffusion; the six named inputs all **NO** |
| **Explanatory coverage** | **6 of 12** structures explained by the law alone (**0.500**); **6** unexplained |
| **Missing-structure count** | **4** for the law; **9** for the readout sector |
| **Classification of diffusion** | **EFFECTIVE** |

---

## 1. Every input the diffusion field does not explain (tasks 1 and 2)

| input | classification | derivable from diffusion? |
|---|---|---|
| the coefficient ε | **BOUNDARY** (G_095) | **no** |
| the lattice spacing h | **BOUNDARY** (G_097) | **no** |
| the count N = 96 | **BOUNDARY** (G_103) | **no** |
| the initial state | **ASSUMED** (G_080/G_110) | **no** |
| the clock law | **BOUNDARY** (G_073–G_079) | **no** |
| the spectral fingerprints | **BOUNDARY** (QM_007–QM_011) | **no** |
| the link set | **BOUNDARY** (G_101/G_102) | **no** |
| the dimension d = 3 | **BOUNDARY** (M_013) | **no** |
| the periodic topology | **BOUNDARY** | **no** |
| an internal source of ρ | **ABSENT** (G_011) | **no** |
| the unified action | **ABSENT** (G_093) | **no** |

**11 inputs — 0 derivable, 8 BOUNDARY, 1 ASSUMED, 2 ABSENT.** The law supplies none of its own inputs.

---

## 2. Can the six named inputs be derived from diffusion alone? (task 3)

| input | result | measurement |
|---|---|---|
| ε | **NO** | two valid coefficients give two valid decays: μ₁(0.20) = **9.991E-001**, μ₁(0.25) = **9.989E-001**; the law selects neither |
| h | **NO** | the continuum equation has no h; h enters only through D = εh²/τ and is unsupplied |
| N = 96 | **NO** | the equation converges at N = 48 (residual **1.067E-013**) and N = 192 (residual **3.698E-012**); 96 is not selected |
| the initial state | **NO** | the uniform state is a fixed point; a non-uniform initial state is an added datum (G_080/G_110) |
| the clock law | **NO** | varying the clock map at fixed ρ changes the evolution by **0** (G_105): it is not in the operator |
| the spectral fingerprints | **NO** | the fingerprints are an input (QM_007–QM_011); the law supplies the mode factors only |

---

## 3. Inputs against outputs (task 4)

**11 inputs** against **6 outputs** (ratio **1.83**): the diffusion law (given ε and the link set), the decay spectrum
(given ε), the uniform attractor, the conserved mean, the field maps A/K/g00 (given d) and the eight readouts (given
the clock and metric maps). **Every output is a function of the inputs; no input is a function of the outputs.**

---

## 4. Is any input dynamically unexplained? (task 5)

**Yes — all 11.** The three **dynamic** inputs are exactly the ones G_102 separated: the **tick** (an index), the
**step** (a coefficient) and the **link set** (an argument). The rest are the initial state, the lattice, the count,
the clock law, the fingerprints, the dimension, the topology and the two absent closures.

---

## 5. Explanatory coverage if diffusion is fundamental (task 6)

| structure | status |
|---|---|
| the evolution law | **EXPLAINED** (the discrete update's continuum limit, G_104) |
| the decay spectrum | **EXPLAINED** (μ_k = cos²(πk/N), given ε) |
| the uniform attractor | **EXPLAINED** (kernel 1) |
| the conserved mean | **EXPLAINED** (the zero mode) |
| the field maps A, K, g00 | **EXPLAINED** (pointwise functions, given d) |
| the readouts | **EXPLAINED** (functions of ρ and the maps) |
| ε | **UNEXPLAINED** (G_095) |
| h | **UNEXPLAINED** (G_097) |
| N = 96 | **UNEXPLAINED** (G_103) |
| the initial state | **UNEXPLAINED** (G_080/G_110) |
| the clock law | **UNEXPLAINED** (G_073–G_079) |
| the spectral fingerprints | **UNEXPLAINED** (QM_007–QM_011) |

**6 of 12 explained (0.500).** The unexplained rows are exactly the inputs the law takes.

---

## 6. The reverse test: minimum missing structure if diffusion is effective (task 7)

| missing structure | required for |
|---|---|
| the **tick** (the step index) | **the law** |
| the **step ε** | **the law** |
| the **link set** | **the law** |
| the **lattice spacing h** | **the law** |
| the initial state | the sector |
| the clock law | the sector |
| the spectral fingerprints | the sector |
| the dimension d = 3 | the sector |
| the periodic topology | the sector |

**4 items to derive the law; 9 to derive the full readout sector.** The microscopic dynamics the law would come from
is the **actualization tick**; the theory does not derive it.

---

## 7. Why EFFECTIVE, not FUNDAMENTAL or UNDECIDABLE

- **Not FUNDAMENTAL:** the failure criterion is met many times over — every input the law takes is information the
  diffusion field does not contain.
- **Not UNDECIDABLE:** the evidence is positive, not ambiguous. The law is the **continuum limit** of the discrete
  actualization step (G_104); it is a coarse-grained law whose microscopic inputs (the tick, the step, the link set,
  the lattice) are identified and measured as missing.
- **EFFECTIVE:** it is exact within the surviving sector (it reproduces the dynamics and the readouts once the inputs
  are supplied), and it is not self-contained (it derives none of them).

---

## Classification

**FINAL VERDICT: EFFECTIVE.** Eleven inputs, zero derivable; 6 of 12 structures explained; a minimum missing structure
of four items for the law and nine for the sector; the six named inputs all NO. The diffusion law is the surviving
coarse-grained dynamics, and the microscopic theory that would derive it — the actualization tick and its substrate —
is unresolved.

**Status.** COMPLETE. Tests `Y_G_112_Tests` **9/9**. Core `AT.Core/ResearchXH/DiffusionStatusAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_112.md`. Registry: added as **Derived** (`diffusion-status-audit`).
**Group-G count guards bumped:** `Y_G_033` without **80 → 81** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **112 → 113** with survives **98 → 99** and MinimalTimeSector
**98 → 99**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value; the coefficient range 0 ≤ ε ≤ 1/2 is G_007's; the
update coefficient is **ε = 0.25** (the sector's convention). **No spectral fingerprint is quoted** beyond the
operator's own modes. The cubic substrate is forbidden and is not named in the code.

**What would make it fundamental:** a surviving derivation of ε, h, N = 96, the initial state, the clock law, the
spectral fingerprints or the link set from the diffusion equation itself; a microscopic derivation of the actualization
tick; or an explanatory coverage of 12 of 12.
