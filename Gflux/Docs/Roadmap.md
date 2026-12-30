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
| `Gflux.Core/Integrators/` | RK4 and adaptive step-doubling integrator; Crank–Nicolson Schrödinger chain (`QuantumChain1D`) |
| `Gflux.Core/Benchmarks/` | Exact GP null-geodesic tracer, flow-exponent sweep |
| `Gflux.Core/Experiments/` | Milestone experiments (`G01_…` and later) |
| `Gflux.Tests/` | xUnit v3 regression tests locking the known GR benchmarks and every milestone |
| `Gflux.Sim/` | Console runner: executes the experiments, writes CSV diagnostics into `Diagnostics/` |
| `Docs/Baseline_Audit.md` | Established GR equations, emergent results, open mathematical assumptions |
| `Docs/Final_Synthesis.md` | Synthesis of the complete G01–G09 arc: what works, what was refuted, what minimal structure a viable emergent gravity must have |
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
| **G02** | **Two-body and self-gravity** — linear two-body saddle $z^*=d/(1+\sqrt{M_2/M_1})$ on the axisymmetric finite-volume mesh (81:1 and 1:1), superposition check; non-linear field-energy source $\lambda|\nabla\Phi|^2/(8\pi)$ iterated to a fixed point, saddle/potential/slope shifts, coupling–cutoff table | **done** |
| **G03** | **Kinetic-energy closure** — integrate $dW/dr=2\,d\Phi/dr$ inward from $W(r_{\max})=0$ using only the solved $\Phi$ gradient (no $\sqrt{2\Phi}$): $W/(2\Phi)\to1$, $m$-exponent, deflection; boundary study $W(r_{\max})=c_0$ | **done** |
| **G04** | **River metric and cutoff** — Unruh acoustic metric derived from the G03 solved flow (no hard-coded GP ansatz): $c\pm v$ null cone, $d\tau/dt=\sqrt{1-v^2}$, local $c/(1\mp u)$, round trip $c$, horizon $r_h$, Shapiro delay vs exact GR; regularized core of radius $r_0$ for the non-linear self-gravity: grid convergence, analytic $1/(1-\lambda M/2r_0)$, runaway threshold, interior horizon/photon sphere/deflection | **done** |
| **G05** | **Horizon echoes** — 1D leapfrog scalar wave ($\ell=0,2$) on the G04 backgrounds: GR ringdown vs reflecting-core cavity echoes (delay vs $2\int_{r_0}^{r_{\rm ph}}dr/(1-v^2)$, amplitude ratio, log divergence), the G04 core as it is (no echoes for $r_0<1.5\,r_s$), horizonless $r_0=2\,r_s$ prompt reflection, closed-cavity energy conservation | **done** |
| **G06** | **Spin and vortex flow** — equatorial rotating acoustic flow on the G03/G04 radial flow: irrotational vortex $v_\varphi=a/r$ vs Kerr-matched $v_\varphi=r\,\omega_{\rm Kerr}$; horizon ($v_r=c$) and ergosphere ($|\mathbf v|=c$), ZAMO frame dragging and vorticity, Sagnac loop vs Kerr exact, prograde/retrograde photon spheres and $b_c$ by ray tracing | **done** |
| **G07** | **Two-body dynamics** — perihelion precession of a test particle in the G03/G04 flow metric (Newtonian, acoustic flow, exact Schwarzschild: $3.6$–$5.3\times10^{-5}$ agreement, $1/[a(1-e^2)]$ scaling); two-body orbits under linear superposition (Kepler III, COM, $E$, $L$ conserved) vs naive retarded force $c_{\rm flux}=c$ (outspiral, energy/angular-momentum growth, COM drift for unequal masses) | **done** |
| **G08** | **Aberration cancellation** — four force-evaluation modes on the G07 two-body orbit (instantaneous, retarded, linear and quadratic position extrapolation): residual $F_t/F_r$ and drift scaling with $v/c$ (naive $\epsilon^1$, linear and quadratic $\epsilon^3$ with coefficients $+1/3$ / $-1/6$), COM conservation, required packet content (position, +velocity, +acceleration, full retarded field) | **done** |
| **G08b** | **Asymmetric retardation** — replace the flat delay $\Delta t=r/c$ by the Gflux one-way delay $\int ds/(c+\mathbf v_{\rm flow}\cdot\hat{\mathbf s})$ (G04 regularized core $r_0=2\,r_s$, flow evaluated at the moment the ray passes): static delays (equal $+11.9\%$, unequal $-15.1\%$ / $+54.2\%$, $\pm\sqrt d$, log growth for equal masses), the three G08 orbit modes re-run (residual rescaled by $(\Delta t_{\rm asym}/\Delta t_{\rm flat})^p$, $p=1/3$, to $<1\%$; COM drift improves for unequal masses), $v/c$ scaling slopes shifted only by the decaying delay fraction ($1.020/2.977/2.991\to1.087/3.169/3.187$) | **done** |
| **G09** | **Tensor field and 1PN** — Einstein–Infeld–Hoffmann 1PN two-body dynamics (verified against the harmonic 1PN Lagrangian): circular 1PN orbit stationary to $3\times10^{-12}$, perihelion precession $0.4856/0.1965/0.0983$ vs $3\pi r_s/[a(1-e^2)]$ (ratios $0.989/1.001/1.001$, exact GR $13.5/4.9/2.4\%$ higher), no $O(\epsilon)$/$O(\epsilon^3)$ drift (EIH circular grid $2.7\times10^{-12}$ vs G08 $0.91/7.6\times10^{-3}/-4.1\times10^{-3}$), 1PN Noether charges conserved to the $O((v/c)^2)$ truncation residual, term ablation (removing the gravitomagnetic velocity-difference term flips the precession sign, removing $4v_i\cdot v_j$ costs 40 %) | **done** |
| **G10** | **Quantum graph flow** — discrete Schrödinger evolution on the Gflux flow potential ($i\hbar\partial_t\psi=[-(\hbar^2/2m)L+V_{\rm eff}]\psi$, $V_{\rm eff}=-\tfrac12mv^2$ from the G03 flow / G04 core), Crank–Nicolson: norm $|\,\|\psi\|^2-1\,|=6\times10^{-15}$, energy drift $1\times10^{-15}$, Ehrenfest centroid $|\langle r\rangle-r_{\rm cl}|=3.5\times10^{-5}$ (displacement $0.25$), $\dot{\langle p\rangle}=-\langle V'\rangle$ to $0.2\%$; COW phase $\Delta\phi=-mg\Delta hT/\hbar$ to $0.18\%$ ($r=20\,r_s$), $0.008\%$ at $r=60\,r_s$, linear in $\Delta h$ ($5\times10^{-5}$) and $T$ ($1\times10^{-3}$); ground-state spectrum: the Coulomb ground state is finite (hydrogen $E_H=-m(GMm)^2/2\hbar^2$) on the 3D shell graph and the 1D chain as $r_0\to0$ — no UV divergence; only the naive unweighted graph Laplacian diverges ($\propto-1/r_0$), and a fixed core radius $r_c$ bounds it at $-3GMm/2r_c$ | **done** |
| **G11** | **Horizon entropy and backreaction** — area-law cut capacity on the G01 shell graph (graded $h_k\propto r_k$: $N_{\rm cut}$ constant, slope 0, $\sum G\propto r_h$, slope 1.001; uniform spacing: $N_{\rm cut}$ and $\sum G$ slope 2.000, interior nodes slope 3.000) and the Gaussian vacuum entanglement entropy across the cut (correlation matrix: uniform $S_{\rm radial}=0.319$ constant, capacity-entropy slope 2.010; graded $S_{\rm radial}$ falls $0.612\to0.274$ with $r_h$); Schrödinger–Newton self-gravitating ground state (3D radial, imaginary-time SCF): $E=-0.054725$, $\mu=-0.164717$ (literature $\approx-0.163$), $R_{90}/L=6.77$ with $L=\hbar^2/(Gm^3)$ (slope 1.0016 vs $L$; $|E|\propto m^{5.006}$; $\Phi(0)\propto m^{4}$), regular at $r=0$ with no core cutoff; breathing evolution: norm to $1.5\times10^{-13}$, energy to $2.8\times10^{-5}$ (halves with $dt$), $R_{90}\in[6.51,7.11]$ around the ground radius 6.77 | **done** |
| G12 | Optical metric from the graph conductances instead of the acoustic-medium interpretation | open |
| G13 | Time-dependent discrete Poisson (discrete wave equation) → dynamical $v(r,t)$ and $O((v/c)^5)$ radiation reaction | open |
| G14 | Multi-body non-linear solver with regularized cores (G02 two-body + G04 core) | open |
| G15 | Vorticity / twist current from the graph conductances (frame dragging beyond the phenomenological vortex profile) | open |
| G16 | Discrete action: show the Poisson equation is the stationarity condition of a discrete action $\tfrac12\sum c_{ij}(\Phi_i-\Phi_j)^2-Q\Phi_0$ so the rule is derived, not postulated | next |

## How to run

```powershell
# full test suite (Release)
dotnet test Gflux.slnx -c Release

# experiments + CSV diagnostics (writes Gflux/Diagnostics/*.csv)
dotnet run --project Gflux.Sim -c Release
```
