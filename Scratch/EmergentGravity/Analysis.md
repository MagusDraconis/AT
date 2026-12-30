# Emergent Gravity from a Conserved Radial Energy Flow — Analytical Map, Simulation, Audit

**Deliverable:** `Scratch/EmergentGravity/` · library `EmergentGravity/`, xUnit tests `EmergentGravity.Tests/`,
diagnostics `Diagnostics/` (CSV + text). Run: `dotnet test Scratch/EmergentGravity/EmergentGravity.Tests -c Release`.

**Units.** Geometric: `c = 1`, `r_s = 2GM/c² = 1` (length in `r_s`, time in `r_s/c`) unless SI is stated.

---

## 1. The axioms, stated as inputs

| # | axiom | mathematical form used here |
|---|---|---|
| A1 | non-negative binary energy flow (1 vs 0) | a conserved radial flux of quanta: `Q = ∮ g·dA = const`, `g = Q/(4πr²)` |
| A2 | radial one-way asymmetry, pointing inward | the river speed field `v(r)` enters the radial null condition: `dr/dt = −v ± c` |
| A3 | local round-trip speed = c | the null condition ⇒ harmonic mean of the two one-way local speeds = `c` |
| A4 | parallel flows cancel, antiparallel flows double | **not representable in GR** (see §5) |
| A5 | quantized rotation / twist | Kerr equatorial frame dragging + a toy circulation quantum `Γ_n = n h/m` |

**The honest summary up front.** Axioms A1–A3 plus two *assumptions* — the **escape-velocity identification**
`v(r) = √(2Φ(r))` and the **Gullstrand–Painlevé form of the metric** — reproduce Schwarzschild *exactly*; they do not
derive it from "1/0 flow" alone. Axioms A4 and A5 are extra and, as stated, unsupported by standard physics.

---

## 2. The map onto Gullstrand–Painlevé

### 2.1 Line element and the river

Schwarzschild in Gullstrand–Painlevé (GP) coordinates:

```
ds² = −c² dt² + (dr + v(r) dt)² + r² dΩ²,      v(r) = c √(r_s / r) = √(2GM/r)   (inward).
```

Expanding: `ds² = −(c² − v²) dt² + 2 v dr dt + dr² + r² dΩ²`, which equals the Schwarzschild metric
`−(1 − r_s/r)c² dt_s² + dr²/(1 − r_s/r) + r² dΩ²` under the time change
`dt_s = dt − (v/(c² − v²)) dr` (equivalently `t_GP = t_s + (2/c)√(r r_s) + r_s ln|(√(r/r_s) − 1)/(√(r/r_s) + 1)|`).
The spatial slice of GP time is **flat**; all curvature sits in the shift `2v dr dt` and the lapse `c² − v²`.

### 2.2 Where `v(r)` comes from: the conserved 1/0 flux chain

1. **Conservation.** A flux of non-negative quanta through every sphere: `Q = 4π r² g(r) = 4π G M = 2π r_s c²`.
2. **Flux density.** `g(r) = Q/(4π r²) = GM/r²`. (On a discrete lattice `g(R) = Q/N(R)` with `N(R)` the number of
   cells on the shell — §4.3.)
3. **Potential.** `Φ(r) = ∫_r^∞ g(r′) dr′ = GM/r`.
4. **River speed (the one non-trivial identification).** `v(r) = √(2 Φ(r)) = √(2GM/r) = c√(r_s/r)`.
   This is the statement that the river speed equals the *free-fall (escape) speed from rest at infinity*; it is **not**
   implied by "1/0 flux" and is the physical content that turns the flux into GP.
5. **Acceleration.** `a(r) = dū/dt` with `ū = −v`: `a = v dv/dr = −GM/r²` — the inverse-square law as an *output*.

### 2.3 A1 → inverse-square acceleration

`a = −dv/dt = v dv/dr` with `v = √(2GM/r)`:

```
dv/dr = −½ √(2GM) r^{−3/2}     ⇒     a = −(2GM r⁻¹)^{1/2} · ½(2GM)^{1/2} r^{−3/2} = −GM/r².
```

The law appears **twice**: once in the flux density (`g = GM/r²`, Gauss + sphere area), once in the river's convective
acceleration (`a = v dv/dr`). Both follow from `v = √(2Φ)`; the first alone does not fix the second (e.g. a constant
`v` gives `a = 0`).

### 2.4 Time dilation and the horizon

Static observer at `r`: `dτ = √(1 − r_s/r) dt` (since `ds² = −(c² − v²)dt²` at `dr = 0`), so

```
clock rate K(r) = √(1 − r_s/r) = √(1 − v²/c²),     1 + z = K(r₁)/K(r₂).
```

**Horizon:** the outward coordinate speed is `c − v`, which vanishes exactly at `v = c`, i.e.

```
r_s = 2GM/c².
```

GP is **regular at `r = r_s`** (the infalling river crosses at `c`, no coordinate singularity), but `dτ → 0` for a
static observer there; inside `r_s`, `v > c`: the river is spacelike and the "flow" is no longer a physical velocity.

### 2.5 One-way asymmetry and the exact round trip

Radial null condition `−c²dt² + (dr + v dt)² = 0`:

```
dr/dt = c − v (outward),    dr/dt = −(c + v) (inward).
```

Measured with static-observer proper distance and proper time (`dℓ = dr/√(1 − v²/c²)`, `dτ = √(1 − v²/c²) dt`):

```
c_in  = c/(1 − v/c) = c/(1 − u),     c_out = c/(1 + v/c) = c/(1 + u),     u = v/c.
```

The round trip over proper length `2 dℓ`:
`t_out + t_in = dℓ · [(1 + u) + (1 − u)]/c = 2 dℓ / c` ⇒ **the two-way speed is `c` identically**, while the one-way
splits are asymmetric. Equivalently the **harmonic mean** is `c`: `1/c_in + 1/c_out = 2/c`.

*Critical note.* `c ± v` are coordinate speeds in GP time. The **local** one-way speeds are `c/(1 ± u)` — different
numbers, same harmonic mean. Both statements depend on the **time slicing**: a change of synchronization `t′ = t + f(x)`
shifts the one-way speed and leaves the round trip unchanged. So the "one-way asymmetry" is a coordinate/synchronization
statement, not an invariant one (consistent with the earlier G_123 audit).

### 2.6 Light deflection and the factor of 2

**GP null Hamiltonian.** With `g^{tt} = −1`, `g^{tr} = v`, `g^{rr} = 1 − v²`, `g^{φφ} = 1/r²` and conserved
`E = −p_t`, `L = p_φ`:

```
(dr/dλ)² = E² − (1 − v²) L²/r² = E² − (1 − r_s/r) L²/r².
```

With `u = 1/r`, differentiate `(du/dφ)² = E²/L² − u² + r_s u³`:

```
u″ + u = (3/2) r_s u².                                   (exact orbit equation)
```

**Weak field.** `α = 2 r_s/b + (15π/16)(r_s/b)² + …`, i.e. `4GM/(c²b)` at leading order.
**Newtonian (Soldner 1801):** a corpuscle of speed `c` in `a = GM/r²` gives `α_N = r_s/b = 2GM/(c²b)`. Ratio → **2**.

**Where the 2 comes from (optical metric).** For the stationary GP metric the light paths are geodesics of the Fermat /
Randers metric; in the equatorial plane the 1-form is closed (`B = B_r(r) dr`), so the paths are Riemannian geodesics of

```
h_rr = 1/(1 − v²)²,      h_φφ = r²/(1 − v²).           (Randers shift does not bend paths, only travel times)
```

To first order in `v²`: `h_rr = 1 + 2v²`, `h_φφ = r²(1 + v²)`; the deflection is `α = ½ ∫ ∂_⊥[v²(1 + n_z²)] dz`, which for
`v² = r_s/r` splits into two **equal** pieces `−r_s/b`:

- the **radial/flow** part (`h_rr`, the `2v²` term) → `r_s/b` (Newtonian magnitude),
- the **angular/time-dilation** part (`h_φφ`, the `v²` term) → another `r_s/b`.

Total `2 r_s/b`. **The factor 2 is exactly the two terms of the GP optical metric; only `v² = r_s/r` gives the `1/b`
scaling with coefficient 2** (§4.6: for `v² = A r^{−m}` the coefficient is 1.797, 2, 2.185, 2.356, 2.667 for
`m = 0.5, 1, 1.5, 2, 3`).

### 2.7 Photon sphere and 180° retro-lensing

Turning points: `1/b² = u²(1 − u)`; its maximum is at `u = 2/3`, giving

```
r_ph = 3M = 1.5 r_s,      b_c = 3√3 M = (3√3/2) r_s = 2.598076 r_s.
```

`α(b) ≈ −ln(b/b_c − 1) + const → ∞` as `b → b_c⁺`; rays with `b < b_c` are captured. The 180° retro-lensing ray
(`α = π`, a ray leaving in its arrival direction) sits at

```
b_π = 2.678479 r_s,     turning radius r_min(b_π) = 1.760309 r_s,     r_min(b_c) = 1.5 r_s.
```

### 2.8 Rotation: Kerr equator, Sagnac delay, photon-orbit split, quantized twist

Kerr equatorial metric (`G = c = 1`, `M` a length):

```
ds² = −(1 − 2M/r) dt² − (4Ma/r) dt dφ + (r² + a² + 2Ma²/r) dφ².
```

Circular light loop at fixed `r`: `Ω_± = (−g_tφ ± √(g_tφ² − g_tt g_φφ))/g_φφ = (2Ma/r ± √Δ)/g_φφ`, where
`Δ = r² − 2Mr + a²` and `g_φφ = r² + a² + 2Ma²/r`. Algebra gives (exact for **all** `a`):

```
Δt_Sagnac = t_retro − t_pro = 8π M a / [ r (1 − 2M/r) ]        (geometric units).
```

- Prograde light is **faster** than retrograde; at `a = 0` the delay is exactly 0.
- Weak field `8πMa/r` misses the GR factor `1/(1 − 2M/r)` (2× at `r = 4M`, 1.11× at `r = 20M`).
- Equatorial photon orbits: `r_ph = 2M{1 + cos[(2/3) arccos(∓a/M)]}` (prograde −, retrograde +). For `χ = a/M = 0.5`:
  `r_ph = 2.3473M` / `3.5321M`; critical impact parameters `b_c = +4.0963M` / `−6.1382M`; at `χ = 0` both are `3M`,
  `b_c = ±3√3 M`.
- Quantized twist (toy): circulation quantum `Γ_n = n h/m` gives a loop Sagnac delay
  `Δt = 2Γ/c² = 2 n h/(m c²)` — **8.80E−24 s per step for a neutron**; linear in `n`. A spin quantum
  `Δa = ħ/(Mc)` for a solar-mass hole is `1.77E−73 m` and shifts the frame-dragging delay by `7.4E−82 s`: unobservable.

### 2.9 Where the model hits its mathematical boundaries

1. **Non-linear multi-body gravity.** GP is a *coordinate form of Schwarzschild* (one static spherical mass). There is
   no exact GP form for two centres: the flow is a gradient, the metric is not a superposition, and binary systems
   radiate gravitational waves (no static river). A vector sum of two rivers is a weak-field/Newtonian approximation
   only, missing post-Newtonian non-linearity and radiation.
2. **Negative pressure / dark energy.** The active source is `ρ + (p_x+p_y+p_z)/c²` (Tolman). A non-negative flux has
   `ρ ≥ 0` and `|p| ≤ ρc²/3` (radiation) or `p = ρc²` (collimated) ⇒ `ρ + 3p/c² ≥ 0` ⇒ **gravity is always attractive**.
   Accelerated expansion (`ä > 0`) needs `ρ + 3p/c² < 0` (or `Λ`), and its river is an *outward* Hubble flow
   `v = Hr` — the opposite of A2 and not a conserved radial flux.
3. **Inside the horizon.** `v > c` for `r < r_s`: the river becomes spacelike. GP is still a valid chart to `r = 0`, but
   "flow" is a metaphor; no physical energy flow can exceed `c`.
4. **The flux ≡ river identification.** The GP river is the *free-fall congruence* (a family of observers), not an
   energy current. The actual stress-energy of a radial null flux is Vaidya null dust with a *time-dependent* mass
   `m(v)`; it coincides with GP only for constant `m`.
5. **Binary lattice.** A cubic `1/0` lattice has only cubic symmetry: the shell count `N(R)` ripples about `4πR²`
   (1.305 at `R=5`, 1.081 at `R=10`, 1.014 at `R=40`), so the inverse-square law holds on average to a few percent and
   exact isotropy is a continuum assumption.
6. **Axiom 4 (directional coupling)** is not a property of `T_μν`: two parallel beams have `T = T₁ + T₂` (double the
   source, no cancellation); antiparallel beams also add. Only a *test parcel* comoving with the river feels no force
   (equivalence principle) — that is not "two flows cancelling each other's gravity".
7. **Axiom 5 quantization** has no counterpart in GR; the toy `h/m` circulation gives delays 20+ orders of magnitude
   below anything measurable.

---

## 3. The simulation code

```
Scratch/EmergentGravity/
  EmergentGravity/FlowModel.cs        radial grid, flux→Phi→v→a chain, one-way speeds, cubic-lattice flux
  EmergentGravity/RayTracing.cs       GP null geodesics (RK4 on u''+u=(3/2)u²), turning radius, b_π
  EmergentGravity/KerrModel.cs        Kerr equatorial Sagnac, photon orbits, quantized twist in SI
  EmergentGravity/Diagnostics.cs      CSV/text output
  EmergentGravity.Tests/EmergentGravityTests.cs   7 xUnit [Fact] tests
  Diagnostics/                        CSV + report files written by the tests
```

Each test writes a CSV and a text report:

| test | measures | CSV / report |
|---|---|---|
| T01 | one-way `c ± v` (coord), `c/(1 ± u)` (local), round-trip `c`, residual | `01_oneway_speeds.*` |
| T02 | `a = dū/dt` by advection, log-log slope, error vs `−GM/r²` | `02_acceleration_fit.*` |
| T03 | cubic-lattice `1/0` shell counts `N(R)` vs `4πR²`, lattice slope | `03_binary_lattice_flux.*` |
| T04 | `α(b)`, weak field, Soldner ratio, `r_min`, photon sphere, `b_π` | `04_deflection.*`, `04_photon_sphere.*`, `04_photon_sphere_retrolensing.txt` |
| T05 | Kerr Sagnac (prograde/retrograde, exact vs weak), Kerr photon orbits, quantized twist | `05_kerr_sagnac.*`, `05_kerr_photon_orbits.csv` |
| T06 | deflection coefficient for `v² = A r^{−m}` | `06_deflection_coefficient.*` |
| T07 | critical audit: error vs GR, emergent vs hard-coded | `07_critical_audit.*` |

---

## 4. Measured results

### 4.1 One-way speeds and the round trip (T01, r_s = c = 1)

| r/r_s | v_flow | c_in coord | c_out coord | c_in local | c_out local | round trip | \|rt − c\| |
|---|---|---|---|---|---|---|---|
| 1.01 | 0.995037 | 1.995037 | 0.004963 | 201.498756 | 0.501244 | 1.000000000 | 4.6E−15 |
| 1.5 | 0.816497 | 1.816497 | 0.183503 | 5.449490 | 0.550510 | 1.000000000 | 3.3E−16 |
| 2 | 0.707107 | 1.707107 | 0.292893 | 3.414214 | 0.585786 | 1.000000000 | 0 |
| 10 | 0.316228 | 1.316228 | 0.683772 | 1.462475 | 0.759747 | 1.000000000 | 1.1E−16 |
| 100 | 0.100000 | 1.100000 | 0.900000 | 1.111111 | 0.909091 | 1.000000000 | 0 |
| 1000 | 0.031623 | 1.031623 | 0.968377 | 1.032655 | 0.969347 | 1.000000000 | 2.2E−16 |

Round-trip residual ≤ 5E−15 at every radius; `1/c_in + 1/c_out = 2/c` to 1E−16.

### 4.2 Acceleration from the flux (T02)

Log-log slope of `|a(r)| = |dū/dt|` over `r ∈ [2, 200] r_s`: **−2.000000000** (error 8E−12);
max relative error vs `−GM/r²`: **7.5E−5** (advection step `δr = 10⁻⁴ r`, cubic interpolation of `Φ`).
No Newton law is coded: the stepper only does `r′ = r + ū(r)dt`, `a = (ū(r′) − ū(r))/dt`.

### 4.3 Binary 1/0 lattice (T03)

| R | N(R) | N/(4πR²) | a_lattice/a_cont |
|---|---|---|---|
| 2 | 66 | 1.3130 | 0.762 |
| 5 | 410 | 1.3051 | 0.766 |
| 10 | 1358 | 1.0807 | 0.925 |
| 20 | 5270 | 1.0484 | 0.954 |
| 40 | 20382 | 1.0137 | 0.986 |
| 60 | 46370 | 1.0250 | 0.976 |

Lattice log-log slope over `R ∈ [5, 60]`: **−1.947952** (≈ −2 within 2.6 %); the ripples are cubic anisotropy, and
`N/(4πR²) → 1` as `R` grows (1.014 at `R=40`).

### 4.4 Deflection, photon sphere, retro-lensing (T04)

| b/r_s | α_num | weak (2/b+15π/16b²) | Soldner 1/b | α/Soldner | r_min num | r_min exact |
|---|---|---|---|---|---|---|
| 2.603 | 5.858510 | 1.202979 | 0.384161 | 15.250 | 1.556351 | 1.556351 |
| 2.7 | 2.919396 | 1.144752 | 0.370370 | 7.882 | 1.800000 | 1.800000 |
| 3.0 | 1.719388 | 0.993916 | 0.333333 | 5.158 | 2.226682 | 2.226682 |
| 5.0 | 0.590396 | 0.517810 | 0.200000 | 2.952 | 4.394425 | 4.394425 |
| 10 | 0.236136 | 0.229452 | 0.100000 | 2.361 | 9.456493 | 9.456493 |
| 50 | 0.041223 | 0.041178 | 0.020000 | 2.061 | 49.492297 | 49.492293 |
| 100 | 0.020300 | 0.020295 | 0.010000 | 2.030 | 99.496199 | 99.496199 |
| 1000 | 0.002003 | 0.002003 | 0.001000 | **2.00295** | 999.499645 | 999.499624 |

- `b_c = 2.598076211 r_s`; `r_min(b_c) = 1.500000008` (the exact double root is 1.5; bisection precision is √ε).
- Retro-lensing: `b_π = 2.678479 r_s`, `α = 3.141593`, `r_min = 1.760309 r_s`, windings 1.000.
- `b = b_c − 0.01`: **captured = true**.
- Second order at `b = 1000`: `(α − 2/b)·b² = 2.95058` vs `15π/16 = 2.94524` (0.18 %, the next-order term).

### 4.5 Rotation (T05, M = 1)

| r/M | a/M | t_pro | t_retro | Δt | 8πMa/r | exact 8πMa/[r(1−2M/r)] | rel.err |
|---|---|---|---|---|---|---|---|
| 6 | 0 | 46.171794 | 46.171794 | 0 | 0 | 0 | 0 |
| 6 | 0.5 | 44.840853 | 47.982445 | 3.141593 | 2.094395 | 3.141593 | 3.4E−15 |
| 20 | 0.5 | 132.158097 | 132.856228 | 0.698132 | 0.628319 | 0.698132 | 1.9E−14 |
| 20 | 0.9 | 131.981793 | 133.238431 | 1.256637 | 1.130973 | 1.256637 | 5.7E−15 |

The exact formula holds to 1E−14 for every spin; the weak-field value is low by `1/(1 − 2M/r)` (1.5× at r = 6M,
1.111× at r = 20M). Photon orbits: `χ = 0.5`: `r_ph = 2.347296M / 3.532089M`, `b_c = +4.096267M / −6.138156M`,
with `|R′|/|b| ≤ 1E−9`. Quantized twist: neutron `h/m = 3.956E−7 m²/s`, delay `8.803E−24 s` per step; solar-mass
spin quantum `1.769E−73 m`, delay step `7.415E−82 s`; Earth frame-dragging Sagnac at 1E7 m: `1.208E−16 s`.

### 4.6 The flow law matters (T06)

| m (v² = A r^−m) | c(m) | scaling |
|---|---|---|
| 0.5 | 1.797210 | b^−0.5 |
| **1** | **2.000000** | **b^−1** |
| 1.5 | 2.185048 | b^−1.5 |
| 2 | 2.356194 | b^−2 |
| 3 | 2.666667 | b^−3 |

Only `m = 1` (the GP river) reproduces GR's `1/b` scaling with coefficient 2.

---

## 5. Critical audit — hard-coded vs emergent

**Hard-coded / assumed inputs**

- the source strength `Q = 2π r_s c²` (the mass is a free charge; `r_s` is fixed by it);
- the **escape-velocity identification** `v(r) = √(2Φ(r))` — the essential physical input;
- the **GP form of the metric**; in particular A2 is a statement about one time slicing;
- the Kerr metric for rotation (spin `a` is a free parameter; no quantized spin in GR);
- the lattice discretization (cubic symmetry) and its continuum limit.

**Emergent (outputs of the flow rules)**

- `1/r²` flux density — conservation + shell area (exact in the continuum, few % on the cubic lattice);
- `a = −dū/dt = −GM/r²`, log-log slope −2 to 8E−12;
- one-way asymmetry `c ± v` (coordinate) and `c/(1 ± u)` (local), round trip `c` to 5E−15;
- time dilation `√(1 − r_s/r)` and the horizon where `v = c` (i.e. `r = r_s`);
- deflection `2 r_s/b` (twice Soldner), photon sphere `1.5 r_s`, `b_c = 2.598076 r_s`, `b_π = 2.678479 r_s`;
- the Kerr Sagnac delay `8πMa/[r(1 − 2M/r)]` for the given Kerr metric; the photon-orbit split.

**Not supported by the axioms or by GR**

- Axiom 4 (parallel cancel, antiparallel double): `T_μν` adds linearly; no such cancellation exists (a comoving test
  parcel feels no force, but that is the equivalence principle, not gravity of flows cancelling).
- A 0..100 % quantized flux fraction: photons quantize flux (`E_γ = 3.97E−19 J`; a 1 W beam is `2.5E18` photons/s), the
  fraction is continuous at ~1E−18.
- A non-linear two-body river: no exact superposition; binary systems radiate.
- Dark energy / accelerated expansion: a non-negative flux is always attractive (`ρ + 3p ≥ 0`); the expanding river
  would flow outward and needs `w < −1/3` or `Λ`.

---

## 6. File map of the diagnostics

- `Diagnostics/01_oneway_speeds.csv`, `01_oneway_speeds.txt`
- `Diagnostics/02_acceleration_fit.csv`, `02_acceleration_fit.txt`
- `Diagnostics/03_binary_lattice_flux.csv`, `03_binary_lattice_flux.txt`
- `Diagnostics/04_deflection.csv`, `04_photon_sphere.csv`, `04_photon_sphere_retrolensing.txt`
- `Diagnostics/05_kerr_sagnac.csv`, `05_kerr_photon_orbits.csv`, `05_kerr_sagnac.txt`
- `Diagnostics/06_deflection_coefficient.csv`, `06_deflection_coefficient.txt`
- `Diagnostics/07_critical_audit.csv`, `07_critical_audit.txt`
