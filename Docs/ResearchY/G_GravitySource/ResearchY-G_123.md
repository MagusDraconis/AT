# ResearchY-G_123 — Energy Flux and Directional Light-Speed Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_123_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/EnergyFluxAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_123`) · **Verdict:** **FAILURE**

---

## Question

Can AT derive a **quantized radial energy flux** that causes gravity and produces a physically measurable
directional light-speed asymmetry?

**Premises:** G_104 scalar diffusion field; G_105 no gravitational backreaction; G_122 change not required;
A = (1/d) ln ρ, K = exp(A), g00 = −K²; the **96-cell ring** (the cubic substrate only for the named vector sector,
which this audit does not enter).

**Allowed:** surviving primitives, operators, conservation laws, clock/metric observables, existing optical predictions.
**Forbidden:** new primitives, fields, sources, Lagrangians, an assumed radial direction, fitted coefficients, preferred
synchronization. **Prefer refutation; measured evidence only. A negative verdict is valid.**

---

## Answer

**FAILURE — every required ingredient is either continuous, zero, assumed or coordinate.**

| Mandatory item | Measured |
|---|---|
| **Dimensional-consistency table** | all candidates **dimensionless**; a physical energy flux needs h and τ, both **BOUNDARY** (G_112); the 0..1 flux fraction is **NOT DERIVED** (J is linear and unbounded) |
| **Flux / conservation table** | mass residual **0.000E+000** (≤1e-12); continuity residual **0.000E+000**; energy decay **62.5 %/tick**; net directed flux **0.000E+000** |
| **Quantization and symmetry** | **11 of 11** and **101 of 101** amplitude samples give distinct flux values; spacing 5.0E-2 → 5.0E-3; the only quantum is the holonomy **2π/96 = 6.545E-2 rad** (a phase); bump has **1** reflection centre, asymmetric state **0** |
| **Gravity-coupling gain** | **0.000E+000** for K, g00, 1+z at fixed ρ (the two flux candidates differ by 6.352E-1 and nothing moves) |
| **One-way vs round-trip light speed** | one-way forward = backward (asymmetry **0**); round trip 2/K = **1.747161** symmetric; sync shift gives one-way asymmetry **2.0** and round-trip residual **0** |
| **Observable-loss count** | **0** for removing flux, **0** for direction, **0** for quantization → **total 0** |
| **Verdict** | **FAILURE** |

---

## 1. Dimensional consistency and the flux candidates (task 1)

| candidate | definition | units | conserved |
|---|---|---|---|
| the density current | J_i = −(ρ_{i+1} − ρ_i) | ρ per link, dimensionless | **mass** |
| the orientation (G_103's flux) | ΔA, the forward first difference of A | dimensionless | no (counted twice, G_104) |
| the flux divergence | div J = −Lρ | ρ per cell, dimensionless | mass |
| the energy flux of diffusion | the current that would carry ½Σ(Δρ)² | energy per tick, dimensionless | **NO** |
| the link phase holonomy | 2π/96 across one link | **radians (a phase)** | holonomy |
| a flux fraction 0..1 | (not present anywhere) | (no object) | n/a |

**No candidate carries a physical unit.** A physical energy flux (energy per area per time) would need a length h and a
duration τ, and G_112 measured both as **BOUNDARY** — every flux here is dimensionless. **No 0..1 flux fraction is
derived:** J scales linearly and without bound with the amplitude (|J|max 0.5 for the bump, 1.0 for twice the
amplitude).

---

## 2. Conservation and redistribution (task 2)

| test | residual | reading |
|---|---|---|
| mass Σρ | **0.000E+000** | conserved (≤1e-12) |
| continuity ∂tρ = −div J | **0.000E+000** | the update **is** minus the flux divergence |
| energy ½Σ(Δρ)² | **6.250E-001** | **NOT conserved**: 0.25 → 0.09375 in one tick |
| net directed flux Σ J | **0.000E+000** | the total directed flux vanishes identically (telescoping) |
| density redistribution | 2.500E-001 | mass moves between cells; the sum is unchanged |

The energy the flux would have to carry **decays 62.5 % per tick**: there is no conserved energy flux to quantize.

---

## 3. A centre and a direction (task 3)

| test | measure | reading |
|---|---|---|
| net directed flux Σ J | **0.000E+000** | a direction cannot be built from the total flux |
| the flux's odd parity about the bump centre | **0.000E+000** | J(mirror) = −J about the state's own centre — radial by the **state's** symmetry |
| the state's reflection centres | **1** (bump), **0** (asymmetric) | the centre is an **initial-condition** property |
| reflection covariance of the law | **0.000E+000** | mirroring the state mirrors the flux: the law selects no direction |

**The law is reflection-covariant and the net flux is zero**: no centre and no outward direction emerge from the
primitives (confirmed by G_098: centroid shift exactly zero; directed transport assumed). A "radial" flux is radial only
about a centre the state was given — and the asymmetric state has none.

---

## 4. Quantization (task 4)

| test | measure |
|---|---|
| distinct flux values over 11 amplitudes | **11 of 11** |
| distinct flux values over 101 amplitudes | **101 of 101** |
| the spacing under refinement | 5.000E-002 → 5.000E-003 |
| the one surviving quantum | **6.545E-002 rad** = 2π/96 |

The flux is a **continuum** function of the amplitude: refining the sample adds values, the spacing shrinks, and no
discrete set exists. The one quantum in the structure is the **link holonomy 2π/96** (FluxOriginAudit), quantized by the
ring's compactness — a **phase**, not an energy flux.

---

## 5. The gravity-coupling gain at fixed ρ (task 5)

| quantity | value |
|---|---|
| K = ρ^(1/d) | K(1.5) = 1.144714 — pointwise in ρ |
| g00 = −K² | g00(1.5) = −1.310371 — pointwise in ρ |
| 1 + z = K_A / K_B | 1.144714 (A over B), 0.873580 (B over A) |
| the two flux candidates at the same ρ | differ by **6.352E-001** |
| **coupling gain** | **0.000E+000** |

At a fixed configuration the candidates differ and **not one** of K, g00, 1+z moves: every readout is a pointwise
function of ρ alone. This is G_105's **NO BACKREACTION** restated at the level of the flux.

---

## 6. One-way versus round-trip light speed (task 6)

| comparison | A | B | class |
|---|---|---|---|
| one-way, forward vs backward | 0.873580 | 0.873580 | **COORDINATE** |
| round trip over the link | 0.000000 | **1.747161** | **PHYSICAL** |
| one-way under t' = t + f(x), slope 1 | 1.873580 | −0.126420 | **COORDINATE** |
| round trip under the shift | 0.000000 | 1.747161 | **PHYSICAL** |

The metric is conformal (g00 = −K², g_ii = K²): the local speed c = K is isotropic, the two one-way times over a link
are equal (asymmetry **0**), and the round trip is exactly 2h/K. A synchronization shift t' = t + f(x) moves the one-way
times by ±2f′ while the round trip is invariant (residual **0**). **The one-way asymmetry is a coordinate artifact; the
synchronization-independent effect is ZERO.**

---

## 7. The limit cases (task 7)

| limit | conservation | gravity | optical |
|---|---|---|---|
| zero flux (homogeneous ρ) | **0** | **0** | **0** |
| maximal admissible flux (twice the bump, flux up to 1.0) | **0** | 2.770E-001 (the ρ change, not a flux coupling) | **0** |
| direction reversal i → −i | **0** | **0** | **0** |
| the energy balance at the bump | 6.250E-001 (decay) | 0 | 0 |

The direction reversal reverses the flux **exactly** on the mirrored link (residual 0) and changes nothing physical:
K, g00, 1+z are unchanged.

---

## 8. Removing the assumptions (task 8)

| assumption removed | lost observables |
|---|---|
| the flux assumption | **0** |
| the direction assumption | **0** |
| the quantization assumption | **0** |
| **total** | **0** |

No observable in the inventory of 11 names a flux, a direction or a level (G_119, G_011).

---

## 9. Classification and verdict

| structure | class |
|---|---|
| the density current J = −Δρ | **DERIVED** |
| mass conservation and the continuity form | **DERIVED** |
| the energy decay (no conserved energy flux) | **DERIVED** |
| the net directed flux = 0 | **DERIVED** |
| the holonomy quantum 2π/96 | **DERIVED** |
| the round-trip asymmetry | **DERIVED** |
| a quantized energy flux | **ABSENT** |
| a 0..1 flux fraction | **ABSENT** |
| the flux-to-gravity coupling | **ABSENT** |
| a centre and outward direction | **ASSUMED** |
| a flux quantization assumption | **ASSUMED** |
| a one-way light-speed asymmetry | **COORDINATE** |

**DERIVED 6 · ABSENT 3 · ASSUMED 2 · COORDINATE 1.**

## **VERDICT: FAILURE**

The demanded success — *a derived quantized directional flux changing gravity independently of ρ and producing a
synchronization-independent optical prediction* — is **not met**. What exists is a conserved **density** current (not an
energy flux), continuous and unbounded; a **net flux of zero** with no selected direction; an **unquantized** energy
flow that decays; a **zero** gravity-coupling gain at fixed ρ; and a **coordinate** one-way asymmetry whose round-trip
counterpart is exactly symmetric.

**What would change the verdict:** a conserved energy current (the energy decays); a direction selected by the
primitives (the net flux is zero and the law is reflection-covariant); a quantization of the energy flux (only the
holonomy phase is quantized); a flux term in the metric (there is none on the ring: g00 depends on ρ alone); or a
round-trip optical asymmetry (zero in a conformal metric). None exists in the surviving structure.
