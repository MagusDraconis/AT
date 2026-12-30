# Phase 2 Audit — Emergent Flow Exponent and Isotropic Graph Ripples

Continues from `Scratch/EmergentGravity/` (commit `bba3a1a1`, tests T01–T06).

**Added:** `EmergentGravity/FluxWalk.cs`, `EmergentGravity/IsotropicGraphs.cs`, tests `T07_EmergentFlowExponent`
and `T08_IsotropicGraphRipples` in `EmergentGravity.Tests/EmergentGravityTests.cs`, diagnostics
`Diagnostics/07_emergent_*.csv|txt` and `Diagnostics/08_isotropic_graph_ripples.csv|txt`.

**Run:** `dotnet test Scratch/EmergentGravity/EmergentGravity.Tests -c Release` → **9/9 PASSED** (T01–T08).

---

## 1. Test 1 — does m = 1 emerge from a local conserved-flux rule?

### Rule implemented (no 1/r² law, no hard-coded v(r) in the stepper)

* 3D cubic lattice, a central source injects **1 quantum per step** at a random neighbour of the origin
  (`Q = 1`, integer counts, never negative); a quantum reaching `r ≥ Rmax` is absorbed (the sink).
* Every quantum performs one biased nearest-neighbour hop per step:
  `p(hop to ±x) = 1/6 ± (d/2)·r̂_x` (same for y, z), so the mean radial displacement per step is `d(r)`.
  `d ≤ 1/3` is the lattice constraint (non-negative probabilities).
* `v_eff(R) = J(R)/ρ(R)`: net outward flux per unit area per step divided by the number per unit volume.
  **Conservation is measured, not assumed:** the net flux through every shell equals `Q = 1`
  (max residual over all shells: **2.25E−3** diffusion, **8.75E−4** constant speed, **1.31E−3** energy —
  pure Monte Carlo noise over 8 000–16 000 measuring steps).
* Closures: `d = 0` (**diffusion**, conservation only), `d = 1/3` (constant speed),
  `d = 12/r²` (constant shell density, i.e. `v ∝ 1/r²`), and
  `d(r) = (1/3)√(Φ(r)/Φ(1))` with `Φ(R) = Σ_{R'≥R} 1/R'²` the **discrete potential summed from the
  same flux** (**energy** closure `v² ∝ Φ`).

### Measured exponents `m` in `v_eff² ∝ r^{−m}`

**A. 3D Monte Carlo walk (measured densities and fluxes)**

| closure | Rmax | window | slope log v_eff | **m** | slope log ρ | flux residual |
|---|---|---|---|---|---|---|
| diffusion (unbiased, conservation only) | 40 | [2, 6] | −0.97792 | **1.9558** | −1.0229 | 2.25E−3 |
| constant speed | 30 | [3, 12] | −0.06816 | **0.1363** | −1.9318 | 8.75E−4 |
| energy (`v² = 2Φ`) | 60 | [4, 25] | −0.61002 | **1.2200** | −1.3904 | 1.31E−3 |

**B. Deterministic radial transport (continuum limit of the same walk, Rmax = 10⁶)**

| closure | window | **m** | slope log ρ |
|---|---|---|---|
| diffusion | [1000, 10000] | **1.9911** | −1.0044 |
| constant speed | [1000, 10000] | **−0.0000** | −2.0000 |
| constant density (`v ∝ 1/r²`) | [8, 18] | **3.9622** | −0.0189 |
| energy (`v² = 2Φ`) | [1000, 10000] | **1.0154** | −1.4923 |

The Monte Carlo energies are above 1 because of the intrinsic lattice diffusion: for `u = a/√r`
the steady-state solution gives `m ≈ 1 + (3/2)(D/a) r^{−1/2}` (with `D = 1/6`, `a ≈ 0.26`), which
is `1 + 0.96/√r` — averaging ≈ 1.3 in [4, 25], matching the measured 1.22. In the drift-dominated
limit (deterministic radial transport) the same rule gives **m = 1.0154**.

### The exact local coupling rule required for `v² ∝ r⁻¹`

Steady state on shells (`J = ρu − Dρ′`, `4πr²J = Q`):

```
  u = 0 (unbiased hopping)           ρ ∝ 1/r         v_eff ∝ 1/r        -> m = 2
  u = const                          ρ ∝ 1/r²        v_eff = const      -> m = 0
  u = c/r² (constant density)        ρ = const       v_eff ∝ 1/r²       -> m = 4
  u = √(2Φ),  Φ from the same flux   ρ ∝ r^{−3/2}    v_eff ∝ r^{−1/2}   -> m = 1
```

**What is emergent:** the flux density `g = Q/(4πr²)` (from conservation + shell area) and its discrete
potential `Φ(R) = Σ 1/R'²` (measured slope −1.01083 over r = 10, 100, 1000 → −1 asymptotically; the
`1/(2r²)` offset is the discrete lattice Green's function).

**What is NOT emergent:** the identification **½v² = Φ** (kinetic energy equals the potential drop),
equivalently the bias **d(r) ∝ √Φ(r)**. Without it, conservation gives m = 2 (diffusion) or m = 4
(constant density) — **not m = 1**. The rule required for `v² ∝ r⁻¹` is therefore:

> **each hop converts the potential step into kinetic energy at fixed rate** — i.e. a local work–energy
> closure `v² = 2Φ` with `Φ` generated locally from the same conserved flux (discrete Poisson rule);
> equivalently a local impulse per step proportional to the potential gradient, whose integral is `½v² = Φ`.

This is exactly the "escape-velocity identification" of the Phase 1 analysis, now in discrete hopping form.

---

## 2. Test 2 — removing the cubic ripples (isotropic graphs)

Same sphere-shell binning, same 14 directional cones (6 axes + 8 diagonals), cone solid-angle fractions
calibrated on a dense Fibonacci sphere (0.0678 for the 6 axis cones, 0.0742 for the 8 diagonal cones).
Cone anisotropy = RMS relative deviation of the 14 cone fractions from the calibrated solid angles;
shot-noise = the same quantity expected for a Poisson sample of the same `N(R)`.

| graph | N/V_shell mean | sd | [min, max] | **cone aniso** | shot noise | systematic | shell slope | accel slope |
|---|---|---|---|---|---|---|---|---|
| **cubic lattice** (T03 baseline) | 0.9966 | **3.83 %** | [0.883, 1.076] | **3.97 %** | 8.93 % | 1.84 % | 2.00312 | −2.00312 |
| **Fibonacci shells** | 1.0000 | **0.01 %** | [1.000, 1.000] | **1.36 %** | 8.91 % | 0.37 % | 1.99871 | −1.99871 |
| **Poisson RGG** (same point count) | 1.0002 | **2.07 %** | [0.949, 1.038] | **7.64 %** | 8.91 % | 1.70 % | 1.99568 | −1.99568 |

Wide window 5..35: cubic cone aniso 3.12 % / Fibonacci 1.03 % / Poisson 6.28 % (shot 7.57 %).

### How much the anisotropy dropped compared to T03

* **Shell-count ripple** (sd of `N/V_shell`): **3.83 % → 0.01 %** — a factor of **≈ 380**. The cubic lattice
  has Gauss-sphere shell-count fluctuations (max deviation +7.6 % / −11.7 %); the Fibonacci shell count equals
  `σ·V_shell` to integer rounding.
* **Cone (directional) anisotropy**: **3.97 % → 1.36 %** — a factor of **2.9**. The cubic value is purely
  geometric (deterministic lattice, no shot noise — the 8.93 % is what a Poisson sample would give); the
  Fibonacci value is low-discrepancy rounding noise, decreasing with shell radius.
* **Poisson random geometric graph**: cone anisotropy 7.64 % vs shot-noise expectation 8.91 % (ratio 0.86) —
  consistent with pure sampling noise, no systematic directional bias; it improves only as `1/√N`.
* **Radial slope note.** T03 reported the lattice acceleration slope −1.947952 over [5, 60], using the
  *inner* radius `R` as the abscissa and `4πR²` as the area. The shell volume is
  `V_shell = 4πR²(1 + 1/R + 1/(3R²))`, so that convention shifts the slope by ≈ −0.05. With the shell-centre
  radius `R + 0.5` (used in T08 for all graphs) the cubic slope is 2.00325 and the Fibonacci slope 1.99904 —
  the Fibonacci value is ~3× closer to the exact −2.

---

## 3. Audit answers

### (a) Did m = 1 emerge purely from the local 1/0 rule?

**No.** The 1/0 conserved flux gives only the continuity equation `∂tρ + ∇·J = 0` and therefore
`J = Q/(4πr²)`; the exponent `m` depends on the *closure* between speed and density:
unbiased hopping gives **m = 2**, constant density gives **m = 4**, constant speed gives **m = 0**.
`m = 1` requires the extra kinetic-energy assumption **½v² = Φ** (bias `∝ √Φ`), with `Φ` itself
generated by the discrete flux sum (the `1/r` part of Φ *is* emergent from the conserved flux).
The measured Monte Carlo values are m = 1.96 (diffusion), 1.22 (energy, finite diffusion correction),
0.14 (constant speed); the deterministic radial transport gives 1.991, 1.015, 3.962, 0.000.

### (b) How much did the directional anisotropy drop?

Cone anisotropy 3.97 % → 1.36 % (2.9×); shell-count ripple 3.83 % → 0.01 % (≈ 380×). The Poisson
graph is shot-noise limited (7.64 % vs 8.91 % expected), so its residual is statistical, not systematic;
only the Fibonacci shell sampling removes the systematic directional bias at fixed point count.

### (c) The exact mathematical bottleneck before connection to actualization / discrete network theory

1. **One conservation law is not enough.** A conserved 1/0 count fixes the flux (`J ∝ 1/r²`) but not the
   speed–density relation. The exponent `m` is fixed by a *constitutive closure* (`v` vs `ρ` or `Φ`). The
   "actualization" count language supplies continuity, not a closure.
2. **The missing second primitive is an energy functional.** To obtain `m = 1` the discrete network needs a
   second conserved quantity (energy) and a *local work coupling* to a potential generated by the same charge:
   `½v² = Φ`, with `Φ` solving a discrete Poisson rule `∇²Φ = 4πG ρ_src`. In network terms this means a
   **discrete action / Hamiltonian** whose gradient flow yields both `u = √(2Φ)` and the inverse-square
   potential — the one ingredient the local 1/0 conservation rule does not contain.
3. **In hopping language**: the bias must be `d(r) ∝ √Φ(r)` — the square root of the flux-summed potential.
   Neither `d ∝ g = 1/r²` (m = 4) nor `d = 0` (m = 2) nor `d = const` (m = 0) is the GR law.
4. **The lattice diffusion contaminates the exponent**: `m ≈ 1 + (3/2)(D/a) r^{−1/2}` — the emergent
   exponent approaches 1 only where the Péclet number `a√r/D ≫ 1`; the intrinsic diffusivity `D = 1/6`
   of the unbiased hop must be small compared to the drift (or the discrete rule must be ballistic).
5. **What would close the gap**: a derivation of `½v² = Φ` (equivalently of the local force law
   `a = −∇Φ` or of the GP metric identification) from the network's own primitives — i.e. a discrete
   variational principle for the flow, not only a conserved count.
