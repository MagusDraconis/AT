# Gflux — Baseline Audit

Units: $c = G = 1$, $r_s = 2M = 1$ for the radial flow tests; Kerr quantities in units of $M$.
Every number below is produced by `Gflux.Core` and reproduced by `Gflux.Tests`
(`dotnet test Gflux.slnx -c Release`) and by `Gflux.Sim` (`Diagnostics/*.csv`).

---

## (a) Established GR equations (the reference baseline — not emergent)

These are analytical/continuum results of General Relativity, used only as the comparison standard.

| quantity | equation | measured check |
|---|---|---|
| GP river metric | $ds^2=-dt^2+(dr+v\,dt)^2+r^2d\Omega^2$, $v=\sqrt{r_s/r}$ | — |
| radial null speeds (coordinate) | $\dot r = -(1+v)$ inward, $+(1-v)$ outward | sums to $2c$ exactly |
| radial null speeds (local static observer) | $c/(1-a)$ inward, $c/(1+a)$ outward, $a=v/c$ | harmonic mean $=c$ |
| round-trip proper speed | $2\,dl/d\tau \equiv c$ | residual $\le 4.55\times10^{-15}$ (12 radii, `benchmarks_gp_oneway.csv`) |
| Schwarzschild null orbit | $u''+u=\tfrac32 u^2$, $u=1/r$ | — |
| weak-field deflection | $\alpha=\dfrac{2r_s}{b}+\dfrac{15\pi}{16}\dfrac{r_s^2}{b^2}+\dfrac{16r_s^3}{3b^3}+\dots$ | at $b=1000\,r_s$: $\alpha b=2.002951$; $(\alpha-2/b)b^2=2.950579$ vs $15\pi/16=2.945243$ |
| Soldner (Newtonian) | $\alpha=r_s/b$ | $\alpha/\alpha_{\rm Soldner}=2.002951$ → the factor-2 check |
| photon sphere | $r_{\rm ph}=1.5\,r_s$ | $1.500000$ |
| critical impact parameter | $b_c=3\sqrt3/2\ r_s$ | $2.598076$ |
| retro-lensing ($\alpha=\pi$) | $b_\pi\approx2.678479\,r_s$, $r_{\min}=1.760309\,r_s$ | $\alpha(b_\pi)=\pi$ |
| Kerr circular Sagnac (equatorial) | $\Delta t =\dfrac{8\pi M a}{r\,(1-2M/r)}$ | $r=20M,\ a=0.5M$: $\Delta t=0.69813170$ (rel. err. $<10^{-12}$ over $\chi\in[0,0.9]$) |
| Kerr equatorial photon orbits | $r_{\rm ph}=2M\,[1+\cos(\tfrac23\arccos(\mp\chi))]$ | $\chi=0.5$: $2.347296M$ (prograde), $3.532089M$ (retrograde) |
| flow-family weak-field coefficient | $v^2=A r^{-m}\Rightarrow\alpha=A b^{-m}c(m)$, $c(m)=\tfrac12[mI_1(m)+(m+2)I_2(m)]$ | $c(0.5)=1.797210$, $c(1)=2.000000$, $c(1.5)=2.185048$, $c(2)=2.356194$, $c(3)=2.666667$ |

The last row is the *only* place where the inverse-square flow exponent enters the GR benchmark:
$m=1$ is the unique exponent that reproduces the observed $1/b$ deflection with coefficient two.

---

## (b) Emergent results

### G01_DiscreteLaplacianClosure (this milestone)

Replaces the hard-coded radial sum $\Phi(R)=\sum_{R'\ge R}1/R'^2$ by a **discrete graph-Laplacian
Poisson solve** on the graded isotropic Fibonacci-shell graph.

**Rule.** Shells $r_k=r_0e^{k\,ds}$ ($K=1400$, $ds=0.01$, $r_0=1$); the interface $k+\tfrac12$ carries
$N_{k+1/2}=\mathrm{round}(4\pi r_{k+1/2}^2/h_k^2)$ Fibonacci points; the conductance of the shell edge is
$c_{k+1/2}=N_{k+1/2}\,h_k$. The graph Laplacian is
$$(L\Phi)_k=c_{k-1/2}(\Phi_k-\Phi_{k-1})+c_{k+1/2}(\Phi_k-\Phi_{k+1}),$$
with one source charge $Q=2\pi$ on the innermost shell, zero charge on every other interior shell (flux
conservation), and a grounded outer shell $\Phi_K=0$ (Dirichlet). The linear system is solved
matrix-free by Jacobi-preconditioned conjugate gradient (1400 iterations, relative residual
$1.105\times10^{-11}$ — the float64 limit for a graded graph with $\kappa\sim K^2$).

The flow speed follows from the local energy balance $v^2=2\Phi$ (the **only** closure input, see (c)),
and rays are integrated with the general GP null-orbit equation for a solved flow,
$$u''=-u\bigl(1-v^2(1/u)\bigr)-\tfrac12\,\partial_r v^2,\qquad u=1/r.$$

**Measured** (against the exact GR baseline of (a)):

| quantity | solved graph | GR reference | error |
|---|---|---|---|
| $\max|\Phi r-0.5|/0.5$ over $r\in[1.2,300]$ | — | $0$ | $2.751\times10^{-4}$ |
| log-log slope of $\Phi(r)$, $r\in[10,300]$ | $-1.000060$ | $-1$ | $6.0\times10^{-5}$ |
| $m$ in $v^2\propto r^{-m}$, $r\in[10,300]$ | $1.000060$ | $1$ | $6.0\times10^{-5}$ |
| photon sphere $r_{\rm ph}$ | $1.499959$ | $1.5$ | $2.74\times10^{-5}$ |
| critical impact parameter $b_c$ | $2.598004$ | $2.598076$ | $2.78\times10^{-5}$ |
| leading deflection coefficient at $b=100\,r_s$ | $2.000356$ | $2$ | $1.8\times10^{-4}$ |
| deflection $\alpha$ at $b=50\,r_s$ | $0.04122004$ | $0.04122254$ | $6.07\times10^{-5}$ |
| deflection $\alpha$ at $b=100\,r_s$ | $0.02029808$ | $0.02029997$ | $9.28\times10^{-5}$ |
| potential error at $r=10$ | $3.490\times10^{-5}$ | $0$ | vs old sum $5.166\times10^{-2}$ |
| potential error at $r=100$ | $1.097\times10^{-4}$ | $0$ | vs old sum $5.017\times10^{-3}$ |

So $\Phi\propto1/r$ **emerges cleanly** from the discrete Poisson solve: the old hard-coded sum was wrong
at the $O(1/(2r))$ level (5.2 % at $r=10$), the graph solution is wrong at the $10^{-4}$ level and
reproduces the GR photon sphere, critical impact parameter, and $2\times$ deflection coefficient to
$\sim10^{-4}$.

The remaining $10^{-4}$ is the discretization error of the graded graph (it shrinks with $ds$); it is not
a solver residual (the CG residual is $10^{-11}$).

### Carried over from the EmergentGravity prototype (commits bba3a1a1, 65392e4f)

| finding | measurement |
|---|---|
| GP river: one-way speeds $c/(1\mp a)$, round trip $\equiv c$ | residual $\le 4.6\times10^{-15}$ (T01) |
| acceleration slope from the GP profile | $-2.000000000$ (error $8\times10^{-12}$, T02) |
| single conserved binary `1`/`0` flux count fixes $J\propto r^{-2}$ only | closures: diffusion $m=2$, constant speed $m=0$, constant density $m=4$, energy closure $m=1$ (T07) |
| $m=1$ requires the extra kinetic-energy identification $\tfrac12v^2=\Phi$ | deterministic radial transport, $m=1.0154$ for the energy closure vs $1.9911$ diffusion (T07) |
| Fibonacci shells beat the cubic lattice in isotropy | shell-count ripples $3.83\%\to0.01\%$; cone anisotropy $3.97\%\to1.36\%$ (T08) |
| shell-count slopes | cubic $2.00312$, Fibonacci $1.99871$, Poisson $1.99568$ (T08) |

---

## (c) Open mathematical assumptions (what is NOT derived)

1. **The kinetic-energy closure $\tfrac12 v^2=\Phi$ is assumed.** The discrete Poisson solve gives the
   potential $\Phi$; identifying the flow speed through $v^2=2\Phi$ is an identification, not a
   consequence of the discrete rule. T07 measured that the exponent $m$ is fixed by this closure.
   → G03.
2. **The Poisson source charge $Q=4\pi GM$ is put in by hand** as a point charge at node 0. The
   mass→flux coupling is not derived. The linear equation itself is postulated, not obtained from an
   action/actualization rule. → G02.
3. **The graph discretization is a numerical scaffold.** The exponential shell grading, the Fibonacci
   point count $N=\mathrm{round}(4\pi r^2/h^2)$ and the conductance $c=Nh$ are discretization choices
   (as in the AT audit G_103, the ring is classified as a discretization, not physics). The continuum
   limit is $\Phi(r)=Q/(4\pi r)$.
4. **The GP river metric ansatz** $ds^2=-dt^2+(dr+v\,dt)^2+r^2d\Omega^2$ with radial $v(r)$ is
   assumed; G01 only shows that a solved $\Phi$ plugged into this ansatz reproduces the GR
   observables. → G04.
5. **No self-gravity / nonlinear backreaction.** Single central source only; superpositions and
   multi-source nonlinearities untested. → G06.
6. **No rotation / twist in the discrete picture.** The Kerr Sagnac baseline is exact GR only;
   discrete twist is open. → G07.
7. **No discrete action / actualization rule** connecting the graph to AT's Difference–Actualization–
   Spectrum primitives; the "update step" of the discrete dynamics is not derived either.
8. **One-way light-speed asymmetry is coordinate-level.** In the GP river the local one-way speeds
   differ, but the round trip is exactly $c$; no synchronization-independent one-way asymmetry exists
   in this construction (consistent with the AT G_123 audit: one-way is COORDINATE, round trip
   symmetric).
