# Gflux — Final Synthesis (G01–G09)

**Gflux** (Gravitational Flux) starts from verified General Relativity — the Gullstrand–Painlevé river metric,
the Schwarzschild/Kerr optical metrics and conservation laws — and asks how far a discrete, emergent flux model
can be driven from non-negative energy flow and directional propagation asymmetry. G01–G09 are complete;
this is the summary of what works, what was refuted, and what minimal structure any viable emergent gravity
theory must possess. All numbers are traced to `Gflux.Sim` CSVs and to the xUnit suite
(`Gflux.Tests/BenchmarkTests.cs`, 16 tests, Release, ~13 s).

## 1. What works (emergent from the discrete / fluid rules)

| result | milestone | key numbers |
|---|---|---|
| discrete graph-Laplacian Poisson solve on the graded isotropic Fibonacci-shell graph gives $\Phi\propto1/r$; $m$-exponent 1.000060 | G01 | photon sphere 1.499959 $r_s$, $b_c=2.598004$, deflection rel. err $\le9.3\times10^{-5}$, CG residual $1.1\times10^{-11}$ |
| two-body linear superposition on the axisymmetric mesh | G02 | saddle $z^*=89.988$ (81:1, analytic 90), $50.000$ (1:1); superposition residual $2.7\times10^{-14}$ |
| kinetic-energy closure $\tfrac12v^2=\Phi$ from $dW/dr=2\,d\Phi/dr$ only | G03 | $W/(2\Phi)=1$ to $3.87\times10^{-7}$; $c_0=0.01$ boundary shifts the horizon as predicted |
| Unruh acoustic metric derived from the *solved* flow (no hard-coded PG ansatz) | G04 | $c\pm v$ null cone, round trip $\equiv c$, horizon $0.999973\,r_s$, Shapiro delay vs exact GR $1.7$–$2.7\times10^{-4}$ |
| test-particle geodetics on the flow metric reproduce exact Schwarzschild | G07 | perihelion precession agrees with the exact GR orbit to $3.6$–$5.3\times10^{-5}$ for $a=20$–$100\,r_s$, $e=0.2$–$0.5$; the $1/[a(1-e^2)]$ law holds asymptotically |
| scalar wave propagation on the acoustic / effective metric | G05 | GR ringdown identical; a reflecting core at $r_0$ produces echoes with $\Delta t\approx2\int_{r_0}^{r_{\rm ph}}dr/(1-v^2)$ (3 %, log slope $-2.17$ vs $-2$); the G04 core as it is gives *no* echoes; $r_0=2\,r_s$ reflects promptly (1.58× $\ell=2$); closed-cavity energy drift $1.1\times10^{-14}$ |
| 1PN two-body dynamics (Einstein–Infeld–Hoffmann equations = Euler–Lagrange of the harmonic 1PN Lagrangian) | G09 | 1PN circular orbit stationary to $3\times10^{-12}$; perihelion precession $0.485597$ vs $3\pi r_s/[a(1-e^2)]=0.490875$ (ratio 0.989 at $a=20\,r_s$; 1.001 at $50$ and $100\,r_s$); no secular drift |

## 2. What was refuted (prefer refutation)

| refuted ansatz | milestone | measurement |
|---|---|---|
| **irrotational vortex** $v_\varphi\propto1/r$ as Kerr frame dragging | G06 | $\Omega/\omega_{\rm Kerr}=r/r_s$ (10.0 at $10\,r_s$), Sagnac delay $+901\%$; matching Kerr needs vorticity $\omega_z\ne0$ (Kerr-matched profile reproduces $\omega_{\rm Kerr}$ exactly and the Sagnac delay to 0.07 %, but the acoustic horizon stays at $r_s$, the equatorial ergosphere lies outside $r_s$, and $r_{\rm ph+}$ is displaced up to $+54\%$ at $\chi=0.9$) |
| **point-source nonlinear self-gravity** $\lambda|\nabla\Phi|^2/8\pi$ | G02, G04 | amplification $\propto\lambda/h$: no continuum limit, no fixed point for $\lambda/h\gtrsim3$; a regularized core $r_0$ restores convergence and matches $1/(1-\lambda M/(2r_0))$ to 0.6 %, but $r_0$ and $\lambda$ are free inputs and $\lambda_c\approx6.2$–$6.4$ vs analytic 8 |
| **naive retarded point-to-point flux** (position only) | G07, G08 | $O(v/c)$ tangential aberration $F_t/F_r=+0.082$ (equal) / $+0.144$ (asymmetric) → outspiral $a:20\to92\,r_s$ in 10 orbits, $\Delta E$ growth, COM drift 6.26 for the asymmetric pair |
| **linear / quadratic position extrapolation** of the retarded partner | G08 | linear cancels $O(v/c)$ but leaves an $O((v/c)^3)$ residual ($6.4\times10^{-4}$, $+0.76\%$/orbit, COM drift 1.14); quadratic halves and flips it (inspiral $-0.41\%$/orbit, COM 0.029); neither reaches GR's $O((v/c)^5)$ |
| **asymmetric one-way $c\pm v(r)$ delay** as aberration cancellation | G08b | multiplies each body's residual by $(\Delta t_{\rm asym}/\Delta t_{\rm flat})^p$ ($p=1$ naive, 3 linear/accel) — equal masses $\times1.11$/$\times1.35$, unequal $\times0.85$ (heavy) / $\times1.54$–$3.65$ (light); slopes $1.020/2.977/2.991\to1.087/3.169/3.187$ explained entirely by the decaying delay fraction ($d\ln f/d\ln\epsilon=+0.064$) |
| **scalar/radial ontology alone** | G06–G09 | a scalar retarded potential cannot supply momentum conservation, vorticity or $O((v/c)^5)$ radiation: the 1PN tensor (velocity-dependent) sector is the minimal structure that does |

## 3. What the surviving structure requires

1. **A scalar potential with a derived action.** G01/G02 solve $\Delta\Phi=-4\pi G\rho$ on a discrete graph; G03
   closes the dynamics with $\tfrac12v^2=\Phi$; but the Poisson equation is *postulated* (charge $Q=4\pi GM$ put
   in by hand). A discrete action whose stationarity gives the discrete Poisson equation is the next open item
   (G16).
2. **The flow metric.** The acoustic (Unruh) construction from the solved flow gives the Gullstrand–Painlevé
   form $g_{00}=-(c^2-v^2)$, $g_{0r}=v$, $g_{rr}=1$ — emergent in *form*, assumed in its ingredients (constant
   $c$, irrotational flow, the same medium for waves). An optical metric from the graph conductances is open
   (G12).
3. **A tensor (1PN) velocity-dependent coupling for the two-body sector.** The EIH system shows that the
   following are *necessary* and *sufficient at 1PN*:
   - the **gravitomagnetic (current–current) velocity-difference term**
     $(v_i-v_j)(4\,\mathbf n\cdot\mathbf v_i-3\,\mathbf n\cdot\mathbf v_j)$: removing it flips the sign of the
     apsidal advance ($-0.113$ vs $+0.486$), raises $|\dot P|$ 3.9× and $|\dot E|$ 4.3×, i.e. it is what makes
     the 1PN dynamics momentum-conserving and supplies the vorticity/frame-dragging equivalent that G06's
     irrotational vortex lacked;
   - the **$4\,\mathbf v_i\cdot\mathbf v_j$ current–current part**: removing it costs 40 % of the 1PN
     precession;
   - the **1PN potential terms** $5Gm_i/r+4Gm_j/r$: removing them doubles the precession and raises $|\dot P|$
     24×;
   - the **$(n\cdot v_j)^2$ convective term**: negligible for quasi-circular orbits.
   With the full structure the 1PN momentum is conserved to the $O((v/c)^2)$ truncation residual
   ($|\Delta P|\le4\times10^{-5}$), the COM drift drops from 6.26 (G08 naive) to 0.048 (1PN-circular) / 0.18
   (Newtonian IC, 2PN level), and every $O(\epsilon)$ and $O(\epsilon^3)$ aberration residual is **zero**
   (circular drift $2.7\times10^{-12}$ vs $0.91$ naive, $7.6\times10^{-3}$ linear, $-4.1\times10^{-3}$ accel).
4. **Rotation:** the flow must carry vorticity; the minimal 1PN structure is a gravitomagnetic vector potential
   $A_i\propto\sum m\,v_i/r$ (whose curl is the frame-dragging field). A discrete twist current from the graph
   primitives is open (G15).
5. **Beyond 1PN:** radiation reaction at $O((v/c)^5)$ is not reachable by any position extrapolation (G08) or
   by the 1PN EIH system (G09) — it needs a dynamical field equation for the metric perturbation (a discrete
   wave equation, G13) and multi-body non-linearity with the regularized core (G14).
6. **What is *not* needed at the level reached so far:** no hard-coded $v(r)$ (G04 derives the PG form from the
   solved flow), no hard-coded force law (G01 ray tracing uses the induced metric), no ad hoc aberration
   cancellation (G08/G09 show the 1PN tensor terms do it), no cutoff for the linear problem (only the nonlinear
   self-gravity needs $r_0$, G04).

## 3b. Quantum sector (G10, G11)

Beyond the classical arc, G10–G11 probe the quantum side on the same discrete structures.

| result | milestone | key numbers |
|---|---|---|
| discrete Schrödinger evolution on the Gflux flow potential (Crank–Nicolson) | G10 | norm $6\times10^{-15}$, energy $10^{-15}$, Ehrenfest centroid $3.5\times10^{-5}$ (displacement 0.25), $\dot{\langle p\rangle}=-\langle V'\rangle$ to 0.2 % |
| COW gravitationally induced phase | G10 | $\Delta\phi=-mg\Delta hT/\hbar$ to $0.18\%$ ($r=20\,r_s$) / $0.008\%$ ($r=60\,r_s$), linear in $\Delta h$ ($5\times10^{-5}$) and $T$ ($10^{-3}$) |
| Coulomb ground state on the 3D shell graph and the 1D chain | G10 | finite hydrogen value $-m(GMm)^2/(2\hbar^2)$ as $r_0\to0$ (no UV divergence); only the naive unweighted graded Laplacian diverges ($\propto-1/r_0$) |
| area-law horizon cut capacity | G11 | uniform spacing: $N_{\rm cut}$ and $\sum G$ slope **2.0000**, interior nodes 3.0003; G01 graded: $N_{\rm cut}$ constant (slope 0), $\sum G$ slope 1.0012 — no area law |
| Gaussian vacuum entanglement entropy across the cut | G11 | uniform: $S_{\rm radial}=0.319$ constant per channel, capacity entropy slope 2.010; graded: $S_{\rm radial}$ $0.612\to0.274$, capacity slope $-0.384$ |
| Schrödinger–Newton self-gravitating soliton (3D radial, SCF) | G11 | $E=-0.054725$, $\mu=-0.16472$ (literature $\approx-0.163$), $R_{90}/L=6.77$, $L=\hbar^2/(Gm^3)$; slopes: $R_{90}$ vs $L$ 1.0016, $|E|$ vs $m$ 5.006, $\Phi(0)$ vs $m$ 4; regular at $r=0$ with no core cutoff |
| breathing evolution of the soliton (Strang + CN) | G11 | norm $1.5\times10^{-13}$, energy relative $2.8\times10^{-5}$ ($\propto\Delta t$), $R_{90}\in[6.51,7.11]$ around 6.77 |

The quantum arc adds two boundary conditions for any *emergent* quantum gravity: (i) the area law is a
property of the discretisation — it appears iff the ultraviolet cutoff is a fixed physical length
(uniform spacing), not for the conformally graded G01 lattice; (ii) a self-consistent quantum source of the
Gflux potential (Schrödinger–Newton) is regular at the origin and reproduces the SN scaling, but $\hbar$, the
Born rule and the quantum state are imported — nothing here derives quantum mechanics from the flux
primitives.

## 4. Scoreboard

| milestone | verdict |
|---|---|
| G01 discrete Laplacian closure | **works** (linear Poisson, GR deflection to $9\times10^{-5}$) |
| G02 two-body & self-gravity | linear part **works**; nonlinear point-source part **refuted** (needs core $r_0$, $\lambda$) |
| G03 kinetic-energy closure | **works** ($W=2\Phi$ to $3.9\times10^{-7}$, conditional on $dW/dr=2\,d\Phi/dr$) |
| G04 river metric & cutoff | **works** (acoustic metric from the solved flow; cutoff study) |
| G05 horizon echoes | **works** (GR ringdown; echoes only with an assumed reflector; G04 core: no echoes) |
| G06 spin and vortex flow | irrotational vortex **refuted**; Kerr-matched profile phenomenological |
| G07 two-body dynamics | precession **works** to $5\times10^{-5}$; naive retardation **refuted** |
| G08 aberration cancellation | minimal packet = position + velocity + acceleration; $O(\epsilon^3)$ residual remains — **no reach to $O(\epsilon^5)$** |
| G08b asymmetric retardation | **rescaled only** — no cancellation, no new power law |
| G09 tensor field and 1PN | **works**: EIH = 1PN Lagrangian; precession to 1 %, no secular drift, momentum conservation restored, term ablation identifies the gravitomagnetic term |
| G10 quantum graph flow | **works**: unitary Schr. evolution, Ehrenfest, COW phase to 0.18 %, hydrogen ground state without UV divergence; QM imported, not derived |
| G11 horizon entropy and backreaction | area law **only for a uniform (Planck-like) spacing** (graded G01: slope 0/1); SN soliton regular at $r=0$, $R\propto\hbar^2/(Gm^3)$ to 0.2 %; backreaction semiclassical only |

## 5. Summary in one sentence

A scalar, irrotational, one-way flux model reproduces the *static* gravitational field (G01–G04, G07a) to
$10^{-4}$–$10^{-5}$, but the *dynamic* two-body sector requires from the outset a derivative (velocity-dependent,
1PN tensor/gravitomagnetic) coupling — position-only retardation fails at $O(v/c)$, position extrapolation
fails at $O((v/c)^3)$, and the one-way $c\pm v$ asymmetry is only a kinematic rescaling (G07b–G08b) — while the
1PN Einstein–Infeld–Hoffmann structure restores momentum conservation, the $3\pi r_s/[a(1-e^2)]$ precession and
the gravitomagnetic (vorticity/frame-dragging) content that G06 showed a vortex flow lacks. The minimal viable
emergent gravity therefore needs: a discrete action for $\Phi$ (G16), a tensor $g_{0i}$ (vorticity)
sector (G15), a dynamical metric equation for $O((v/c)^5)$ (G13), and a regularized core for multi-body
non-linearity (G14).
