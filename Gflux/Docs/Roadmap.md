# Gflux — Roadmap

**Gflux** (Gravitational Flux) is a standalone research project that starts from verified General
Relativity — the Gullstrand–Painlevé (GP) "river" metric, the Schwarzschild/Kerr optical metrics and
conservation laws — and works systematically toward a discrete, emergent flux model in which gravity
arises from non-negative energy flow and directional propagation asymmetry.

Geometric units throughout: $c = G = 1$, $r_s = 2M = 1$ unless a test states otherwise.

## Project layout

| path | role |
|---|---|
| `Gflux.Core/Continuum/` | GR reference metrics: Schwarzschild, Gullstrand–Painlevé river, Kerr (equatorial), optical metric |
| `Gflux.Core/Discrete/` | Discrete flux/graph abstractions: Fibonacci-shell graph, weighted graph Laplacian, conjugate-gradient solver, log-grid interpolation, discrete Poisson solve |
| `Gflux.Core/Integrators/` | RK4 and adaptive step-doubling integrator |
| `Gflux.Core/Benchmarks/` | Exact GP null-geodesic tracer, flow-exponent sweep |
| `Gflux.Core/Experiments/` | Milestone experiments (`G01_…` and later) |
| `Gflux.Tests/` | xUnit v3 regression tests locking the known GR benchmarks and every milestone |
| `Gflux.Sim/` | Console runner: executes the experiments, writes CSV diagnostics into `Diagnostics/` |
| `Docs/Baseline_Audit.md` | Established GR equations, emergent results, open mathematical assumptions |
| `Docs/Roadmap.md` | This file |

## Ground rules

1. **No hard-coded $v(r)$ in emergent code paths.** A flow speed may only be printed/compared against
   $v(r)=\sqrt{r_s/r}$; it must be computed from the discrete rule.
2. **No hard-coded force law.** Ray tracing uses the null geodesic equation of the metric induced by
   the *computed* flow, never an inserted $1/r^2$ acceleration.
3. **Every quoted number is traced to a computation** (`Gflux.Sim` CSV + a test that asserts it).
4. **Separate what is established GR, what emerged, and what is an assumption** — see `Baseline_Audit.md`.
5. Prefer refutation: a negative result is recorded, not tuned away.

## Milestones

| id | milestone | status |
|---|---|---|
| **G01** | **Discrete Laplacian closure** — replace the hard-coded radial sum $\Phi(R)=\sum 1/R'^2$ by a discrete graph-Laplacian Poisson solve ($\Delta\Phi=-\rho$) on the graded isotropic Fibonacci-shell graph, couple $v^2=2\Phi$, measure the $m$-exponent, photon sphere and deflection coefficient against exact GR | **done** |
| G02 | Discrete action: show the Poisson equation is the stationarity condition of a discrete action $(1/2)\sum c_{ij}(\Phi_i-\Phi_j)^2-Q\Phi_0$ so the rule is derived, not postulated | next |
| G03 | Derive the kinetic-energy closure $\tfrac12 v^2=\Phi$ from a local conservation law on the flux (the open bottleneck of T07) | open |
| G04 | Derive the optical/effective metric ($h_{rr}$, $h_{\varphi\varphi}$) from the graph conductances instead of assuming the GP river form | open |
| G05 | Time-dependent discrete Poisson (discrete wave equation) → dynamical $v(r,t)$ | open |
| G06 | Self-gravity: multiple sources, superposition violation, nonlinear backreaction | open |
| G07 | Rotation: discrete twist current $v_\varphi$, Kerr-like frame dragging, Sagnac from the graph | open |

## How to run

```powershell
# full test suite (Release)
dotnet test Gflux.slnx -c Release

# experiments + CSV diagnostics (writes Gflux/Diagnostics/*.csv)
dotnet run --project Gflux.Sim -c Release
```
