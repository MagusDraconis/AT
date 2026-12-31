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

### G01_DiscreteLaplacianClosure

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

### G02_TwoBodyAndSelfGravity

Axisymmetric finite-volume mesh (`AxisymmetricMesh`) in $(R,z)$: cells centred at $R_i=(i+\tfrac12)h$,
$z_j=z_{\min}+(j+\tfrac12)h$; the flux-form graph Laplacian is a `WeightedGraph` with conductances
$w_R=(i+1)h$ (radial faces) and $w_z=R_i$ (z-faces), Poisson equation $(L\Phi)_{ij}=b_{ij}$ with
$b=2M$ for a point mass $M$ in one cell, Dirichlet data $\Phi=\sum_m M_m/r_m$ on the outer ring of cells.
Grid aligned so both sources sit exactly on cell centres; $M_1+M_2=0.5$ ($r_s=1$), $d=100\,r_s$.

**Linear two-body ($h=0.5\,r_s$, CG 661 iterations, residual $9.7\times10^{-12}$):**

| case | quantity | measured | analytic | rel. err. |
|---|---|---|---|---|
| earth–moon 81:1 | saddle $z^*$ | $89.988240$ | $d/(1+\sqrt{M_2/M_1})=90$ | $1.307\times10^{-4}$ |
| earth–moon 81:1 | $\Phi(z^*)$ | $0.00609758$ | $M_1/z^*+M_2/(d-z^*)=0.00609756$ | $3.02\times10^{-6}$ |
| earth–moon 81:1 | $|\partial_z\Phi|$ at the analytic saddle | $1.79\times10^{-8}$ | $0$ | — |
| equal mass 1:1 | saddle $z^*$ | $49.999995$ | $50$ | $1.09\times10^{-7}$ |
| equal mass 1:1 | $\Phi(z^*)$ | $0.01000008$ | $0.01$ | $7.5\times10^{-6}$ |
| equal mass 1:1 | $|\partial_z\Phi|$ at the analytic saddle | $3.57\times10^{-10}$ | $0$ | — |

At the zero-gravity point $\partial_z\Phi=0$ while $\Phi(z^*)=0.0061$ (81:1) and $0.0100$ (1:1) is
strictly non-zero. The discrete Poisson operator is exactly linear: the superposition residual
$|\Phi_{12}-(\Phi_1+\Phi_2)|/\max|\Phi|=2.65\times10^{-14}$.

**Non-linear self-gravity.** Field-energy source $\rho_{\rm field}=\lambda|\nabla\Phi|^2/(8\pi)$
($\lambda=1$ is the natural Newtonian coefficient; $G=c=1$), added as $b_{\rm field}=\lambda|\nabla\Phi|^2 R_i h^2/2$
and iterated (Picard, self-consistent far field carrying the effective mass) to a fixed point.
Two-body at $h=1\,r_s$ (linear baseline $z^*=89.95023$, $\Phi=0.00609763$):

| $\lambda$ | converged | iters | residual | $M_{\rm eff}/M$ | $z^*_{\rm nonlin}$ | shift | $\Phi(z^*)$ | rel. shift |
|---|---|---|---|---|---|---|---|---|
| 0.25 | yes | 6 | $8.5\times10^{-9}$ | $1.0694$ | $90.2219$ | $+0.2716$ | $0.006489$ | $+6.4\%$ |
| 0.50 | yes | 8 | $5.3\times10^{-9}$ | $1.1508$ | $90.5232$ | $+0.5729$ | $0.006947$ | $+13.9\%$ |
| 1.00 | yes | 12 | $3.0\times10^{-9}$ | $1.3667$ | $91.2238$ | $+1.2736$ | $0.008163$ | $+33.9\%$ |

The saddle moves **towards the lighter mass** ($z^*$ grows) because the field energy added around the
heavy source scales as $M_1^2$ and increases the effective mass ratio. The $1/r$ radial slope survives:
single source $h=1,\lambda=1$ slope $-1.00059$ (linear) $\to$ $-0.99514$ (nonlinear) over $[10,50]\,r_s$,
while the amplitude $\Phi\cdot r$ grows $0.0500\to0.0684$ ($+36.8\%$).

**Cutoff dependence — the non-linear term is not a universal 1PN prediction.** Single source $M=0.5$:

| $h$ | $\lambda$ | $\lambda/h$ | converged | $M_{\rm eff}/M$ |
|---|---|---|---|---|
| 1.0 | 0.25 | 0.25 | yes | 1.0696 |
| 0.5 | 0.125 | 0.25 | yes | 1.0711 |
| 1.0 | 0.5 | 0.5 | yes | 1.1511 |
| 0.5 | 0.25 | 0.5 | yes | 1.1547 |
| 1.0 | 1.0 | 1.0 | yes | 1.3672 |
| 0.5 | 0.5 | 1.0 | yes | 1.3772 |
| 0.5 | 1.0 | 2.0 | yes | 2.4337 |
| 1.0 | 2.0 | 2.0 | yes | 2.3722 |
| 0.5 | 2.0 | 4.0 | **no** (no fixed point) | — |
| 1.0 | 3.0 | 3.0 | **no** (no fixed point) | — |

The amplification is a function of $\lambda/h$ (rows with equal $\lambda/h$ agree to $<0.4\%$), so at fixed
$\lambda=1$ halving the grid spacing roughly doubles the field mass ($1.37\to2.43$) and above
$\lambda/h\approx3$ the fixed point disappears. This reproduces analytically: for a spherical source
$\mu'=\lambda\mu^2/(2r^2)$ gives $M_{\rm eff}=M/(1-\lambda M/(2r_0))$, which diverges as $r_0\to0$ and
exists only for $\lambda\le2r_0/M$. The continuum limit of a point source does not exist; the non-linear
self-gravity of a body needs a physical size (regularisation) $r_0$, i.e. a new length scale.

### G03_KineticEnergyClosure

The closure $v^2=2\Phi$ of G01 is replaced by the dynamical energy integral of the local Euler/Newton
equation $v\,dv/dr=d\Phi/dr$,
$$dW/dr=2\,d\Phi/dr,\qquad W=v^2,\qquad W(r_{\max})=v_\infty^2,$$
integrated inward over the 1400 graph shells with RK4 in $t=\ln r$ using only the tabulated solved
potential $\Phi$ and its interpolation derivative (no $\sqrt{2\Phi}$ in the solver).

| quantity | measured | reference | note |
|---|---|---|---|
| $\max|W/(2\Phi)-1|$ over $r\in[1.5,300]$ | $3.873\times10^{-7}$ | 0 | RK4 error |
| $W/(2\Phi)$ at $r=10$ / $r=100$ | $1.0000000121$ / $0.9999998870$ | 1 | |
| $m$ exponent from $W$ / from $2\Phi$ | $1.000060$ / $1.000060$ | 1 | identical to G01 |
| photon sphere | $1.499959$ | 1.5 | rel. err. $2.74\times10^{-5}$ |
| critical impact parameter $b_c$ | $2.598004$ | $2.598076$ | rel. err. $2.78\times10^{-5}$ |
| deflection at $b=100\,r_s$ | $0.02029808$ | $0.02029997$ | rel. err. $9.29\times10^{-5}$ |
| leading deflection coefficient | $2.000356$ | 2 | |

**Boundary-condition study** ($W(r_{\max})=c_0$):

| $c_0=v_\infty^2$ | horizon | $r_{\rm ph}$ | $b_c$ | $b_c/b_c^{\rm GR}$ | deflection(100) | sweep of the mass-free cone | deflection rel. to background |
|---|---|---|---|---|---|---|---|
| 0 | none in grid | 1.499959 | 2.598004 | 1.0000 | 0.02029808 | $\pi$ | 0.02029808 |
| 0.01 | 1.010075 | 1.515110 | 2.637467 | $0.99^{-3/2}=1.01519$ | 0.03654172 | $\pi/\sqrt{0.99}$ | 0.02071496 |
| 0.05 | 1.052603 | 1.578904 | 2.805785 | $0.95^{-3/2}=1.0800$ | 0.10413150 | $\pi/\sqrt{0.95}$ | 0.02251810 |

Only $c_0=0$ reproduces the GR observables; $c_0\neq0$ shifts the horizon to $1/(1-c_0)$, moves the photon
sphere to $1.5/(1-c_0)$, rescales $b_c$ by $(1-c_0)^{-3/2}$ and changes the deflection relative to the
mass-free conical background. The closure $\tfrac12v^2=\Phi$ is therefore **conditional**:
it follows from the local law $a=\nabla\Phi$ (unit coupling, an identification) **and** the boundary
condition $v(\infty)=0$ (asymptotic flatness); neither is derived from the primitives.

### G04_RiverMetricAndCutoff

**Part A — acoustic (Unruh) river metric from the solved flow.** The flow speed is $v(r)=\sqrt{W(r)}$
with $W$ from the G03 dynamical integration (never a hard-coded GP profile; `PainleveGullstrand.cs` is
not called). For an irrotational radial inflow $\mathbf{v}_{\rm fluid}=-v(r)\hat r$ with local signal
speed $c=1$ the Unruh fluid metric is
$$g_{00}=-(c^2-v^2),\qquad g_{0r}=+v,\qquad g_{rr}=1,\qquad g_{\varphi\varphi}=r^2$$
(the density conformal factor is dropped — null rays are conformally invariant). The null cone of that
metric, solved from $g_{00}+2g_{0r}\lambda+g_{rr}\lambda^2=0$, reproduces the propagation update rule
$\dot{\mathbf x}=\mathbf v_{\rm fluid}+c\hat n$ exactly (residual $0$): coordinate speeds $c+v$ inward,
$c-v$ outward. The static observer's proper time rate is $d\tau/dt=\sqrt{-g_{00}}/c=\sqrt{1-v^2}$, and the
radar-distance local speeds (two one-way coordinate times integrated over $[r,r(1+10^{-8})]$) are
$c/(1-u)$ inward and $c/(1+u)$ outward with round trip **exactly $c$** (residual $0$). The horizon
($v=c$) is located at $r_h=0.999973\,r_s$ (extrapolated; $|v^2(r_h)-1|=0$).

| $r/r_s$ | $v$ | $g_{tt}$ | $g_{tr}$ | $d\tau/dt$ | coord in / out | local in / out | round trip |
|---|---|---|---|---|---|---|---|
| 1.0 | 0.999153 | $-0.001694$ | 0.999153 | 0.041159 | 1.999153 / 0.000847 | 1180.12 / 0.500212 | 1.000000000 |
| 1.5 | 0.816485 | $-0.333352$ | 0.816485 | 0.577366 | 1.816485 / 0.183515 | 5.44915 / 0.550514 | 1.000000000 |
| 10 | 0.316222 | $-0.900003$ | 0.316222 | 0.948685 | 1.316222 / 0.683778 | 1.46246 / 0.759750 | 1.000000000 |
| 100 | 0.099995 | $-0.990001$ | 0.099995 | 0.994988 | 1.099995 / 0.900005 | 1.11110 / 0.909095 | 1.000000000 |
| 1000 | 0.031609 | $-0.999001$ | 0.031609 | 0.999500 | 1.031609 / 0.968391 | 1.03264 / 0.969359 | 1.000000000 |

(The innermost node $r=r_s$ carries the $0.17\%$ discretization error of the Poisson solution at the
source node; from $r=1.01$ outwards the error is $2.7\times10^{-5}$.)

**Shapiro delay** (coordinate travel time from $r_{\rm Ref}=1000\,r_s$ to $1000\,r_s$ minus the flat time
$2\sqrt{r_{\rm Ref}^2-b^2}$, integrated from the solved flow; exact Schwarzschild = the analytic GP flow in
the same quadrature, which agrees with the exact formula $d t/d r=[(1-r_s/r)\sqrt{1-b^2(1-r_s/r)/r^2}]^{-1}$
to the last digit):

| $b/r_s$ | delay flow | delay exact GR | delay weak $\ln(4r_{\rm Ref}^2/b^2)$ | flow vs GR | weak vs GR |
|---|---|---|---|---|---|
| 10 | 12.279373 | 12.281409 | 10.596635 | $1.66\times10^{-4}$ | $1.37\times10^{-1}$ |
| 100 | 7.047335 | 7.049202 | 5.991465 | $2.65\times10^{-4}$ | $1.50\times10^{-1}$ |

*Emergent from the fluid rule:* the metric components, the $c\pm v$ null cone, the redshift factor
$\sqrt{1-v^2}$, the horizon, and the Shapiro delay — all from the solved $\Phi$ + the G03 integration +
Unruh's construction. *Still assumed:* the constant local signal speed $c$ (a medium property), the
irrotational radial flow field $\mathbf v=-v(r)\hat r$ (an ansatz for the velocity field), the idea that
the same flowing medium is what waves propagate in, and the closure $v^2=2\Phi$ of G03.

**Part B — regularized core.** A uniform-density sphere of radius $r_0$ (total mass $M=0.5$, $\lambda=1$)
replaces the point mass. Non-linear self-gravity on the axisymmetric mesh:

| $r_0/r_s$ | $M_{\rm eff}/M$, $h=1$ | $M_{\rm eff}/M$, $h=0.5$ | $1/(1-\lambda M/2r_0)$ | $1/(1-0.6\lambda M/r_0)$ | $c_{\rm eff}$ ($h=0.5$) |
|---|---|---|---|---|---|
| 0.25 | 1.3678 | 2.4350 | $\infty$ | $\infty$ | 0.295 |
| 0.5 | 1.3673 | 1.9094 | 2.0000 | 2.5000 | 0.476 |
| 1.0 | 1.2818 | 1.3413 | 1.3333 | 1.4286 | 0.509 |
| 2.0 | 1.1363 | 1.1494 | 1.1429 | 1.1765 | 0.520 |

* $c_{\rm eff}=(1-M_{\rm eff}^{-1})r_0/(\lambda M)$.
* For a resolved core ($r_0\ge2h$) the amplification **converges under grid refinement** ($r_0=2$: 0.96 %
  between $h=1$ and $0.5$; $r_0=1$: 4.4 %), and matches $1/(1-\lambda M/(2r_0))$ to $0.57\%$ ($r_0=2$) and
  $0.60\%$ ($r_0=1$). The effective coefficient tends to $1/2$ — the hard-core value; the naive
  uniform-sphere resummation $1/(1-0.6\lambda M/r_0)$ does **not** match.
* An unresolved core ($r_0=0.25\,r_s$ with $h=1$ and $0.5$) still scales with the grid (1.368 vs 2.435):
  the core must be resolved, and $r_0=\lambda M/2=0.25\,r_s$ is precisely the analytic runaway threshold.
* **Coupling sweep** at $r_0=2\,r_s$, $h=0.5\,r_s$: $\lambda=1\to1.149$, $2\to1.356$, $4\to2.170$,
  $6\to6.309$, $6.2\to7.971$ (all converged), $\lambda=6.4$ and $7.0$ **diverge**. The numerical runaway
  threshold is $\lambda_c\approx6.2$–$6.4$, *below* the analytic $2r_0/M=8$ ($c_{\rm eff}$ grows from
  0.51 to 0.64 as the coupling rises).

**Interior structure and optics** (linear Poisson solution on the graded shell graph, $r=0.01\ldots
4.85\times10^6$; $v^2=2\Phi$):

| $r_0/r_s$ | horizon | $v^2(0.01\,r_s)$ | $r_{\rm ph}$ | $b_c$ | defl $b=2.5$ | defl $b=3$ | defl $b=10$ | defl $b=100$ |
|---|---|---|---|---|---|---|---|---|
| 0.25 | 0.999922 | 6.020 | 1.49986 | 2.597840 | captured | 1.718846 | 0.2361101 | 0.0202978 |
| 0.5 | 0.999978 | 3.014 | 1.49995 | 2.597986 | captured | 1.719180 | 0.2361259 | 0.0202989 |
| 1.0 | 0.999985 | 1.507 | 1.49996 | 2.598004 | captured | 1.719221 | 0.2361278 | 0.0202991 |
| 2.0 | **none** | 0.754 | 0.0099 (grid edge) | 0.01996 | 2.721449 | 1.719227 | 0.2361281 | 0.0202991 |
| GR | 1 | — | 1.5 | 2.598076 | captured | 1.719388 | 0.236136 | 0.020300 |

* Inside the core $v^2(r)=3M/r_0-Mr^2/r_0^3$, so $v^2(0)=3M/r_0=1.5/r_0$: the horizon **vanishes for
  $r_0>3r_s/2$** (here $r_0>1.5\,r_s$); for $1\le r_0<1.5\,r_s$ it moves inside the core to
  $r_h=r_0\sqrt{3-2r_0}$ ($r_h=1$ at $r_0=1\,r_s$, matching the measured 0.999985).
* For $r_0<1.5\,r_s$ the photon sphere ($1.5\,r_s$) and $b_c$ lie outside the core and are unchanged;
  the deflection for rays with $b>r_0$ agrees with GR to $\sim10^{-4}$.
* For $r_0=2\,r_s>1.5\,r_s$ the photon-sphere barrier is removed entirely
  ($f(r)=(1-v^2)/r^2\to\infty$ as $r\to0$, so $b_c\to0$): **no trapped rays**. Rays with $b>r_0$ still
  match GR to $\sim10^{-4}$, while $b=2.5\,r_s$ (captured in GR) now turns inside the core
  ($r\approx1.6\,r_s$) and escapes with $\alpha=2.7214$.

### G05_HorizonEchoes

**Setup.** 1D time-domain scalar wave on the G04 effective backgrounds. The flow $v(r)$ ($c=1$) defines the
static metric $ds^2=-(1-v^2)dt^2+dr^2/(1-v^2)+r^2d\Omega^2$, tortoise coordinate $dr_*=dr/(1-v^2)$ and the
Regge–Wheeler-type potential $V_\ell(r)=(1-v^2)\,[\ell(\ell+1)/r^2+\tfrac{d}{dr}(1-v^2)/r]$. Outside every
core ($r\ge r_0$) $v^2=1/r$ so $V_\ell$ is Schwarzschild and $r_*(r)=r+\ln(r-1)$; inside the uniform G04
core $v^2=3M/r_0-Mr^2/r_0^3$. Leapfrog $\psi_{tt}=\psi_{xx}-V\psi$ on a uniform $x=r_*$ grid
($h=0.05$, $dt=0.02$, CFL 0.4); Gaussian pulse $\sigma=1$ launched inward at $r_{\rm init}=8\,r_s$;
$\psi(t)$ recorded at $r_{\rm obs}=30\,r_s$; upwind absorbing outer boundary at $x=100$; echo
diagnostics from $D(t)=\psi_{\rm core}(t)-\psi_{\rm GR}(t)$ and its Hilbert envelope.

Models: **GrHorizon** (ingoing at $r_s$); **ReflectingCore** (Dirichlet mirror at $r=r_0$ — the echo-cavity
model); **AsIsCore** (the G04 core as it is: for $r_0<1.5\,r_s$ it still contains a horizon at
$r_h=r_0\sqrt{3-2r_0}$, ingoing; the core-interior potential $r_h<r<r_0$ included); **HorizonlessCore**
($r_0=2\,r_s$, regular centre $r=0$, Dirichlet $\psi=0$).

**Baseline.** GR $\ell=2$: main ringdown peak $t=43.66$, envelope $0.4414$. Closed cavity
(Dirichlet–Dirichlet): discrete energy drift $1.1\times10^{-14}$ over 10 000 steps.

**Reflecting core (echo cavity, $\ell=2$):**

| $r_0/r_s$ | $t_{\rm main}$ | $t_{\rm echo}$ | $\Delta t_{\rm echo}$ | $2\int_{r_0}^{r_{\rm ph}}\frac{dr}{1-v^2}$ | rel. err. | $A_{\rm echo}/A_{\rm main}$ | pre-echo $\max|D|$ | env$(D)$ at $t=80$ | GR env at 80 |
|---|---|---|---|---|---|---|---|---|---|
| 1.001 | 43.66 | 58.90 | 15.24 | 13.43 | 13.5 % | 0.598 | $5.2\times10^{-5}$ | 0.0760 | 0.00090 |
| 1.05 | 43.66 | 50.74 | 7.08 | 5.51 | 28.6 % | 0.595 | $3.0\times10^{-5}$ | 0.0110 | 0.00090 |
| 1.2 | 43.66 | 47.12 | 3.46 | 2.43 | 42.2 % | 0.613 | $2.6\times10^{-6}$ | 0.00059 | 0.00090 |
| 1.5 | 43.66 | 44.22 | 0.56 | 0.00 | — | 0.765 | $4.8\times10^{-7}$ | 0.00059 | 0.00090 |

* The initial ringdown is identical to GR (before the echo arrives $\max|D|<5.2\times10^{-5}$).
* Echoes: amplitude ratio $\approx0.60$ ($\ell=2$); the tail re-brightens — at $t=80$ the mirror waveform
  envelope is $0.0760$ vs the GR $0.00090$ (85×).
* The measured delay exceeds the bare tortoise round trip by a nearly constant offset $\approx1$–$2$ (the
  Wigner delay of the $\ell=2$ barrier); the **differences** match the tortoise integral:
  $t_{\rm echo}(1.001)-t_{\rm echo}(1.05)=8.16$ vs $7.92$ analytic (3.0 %), and the logarithmic divergence
  fit of $t_{\rm echo}$ against $x(r_0)=r_0+\ln(r_0-1)$ gives slope $-2.1745$ (tortoise $-2$).
* $\ell=0$ mirror at $1.001\,r_s$: delay 10.88 vs 13.43 (19 %), amplitude ratio 2.86 (the weak
  $\ell=0$ barrier passes most of the wave).

**The G04 core as it is (no added mirror):**

| $r_0/r_s$ | echo? | $A_{\rm echo}/A_{\rm main}$ | pre-echo $\max|D|$ |
|---|---|---|---|
| 1.001 | no | 0.0000 | $6.0\times10^{-9}$ |
| 1.05 | no | 0.0005 | $1.0\times10^{-5}$ |
| 1.2 | no | 0.0079 | $7.1\times10^{-4}$ |
| 1.5 | no | 0.076 | $2.0\times10^{-2}$ |

No echo train: the G04 uniform-density core keeps a horizon inside the core for $r_0<1.5\,r_s$ (G04), so a
classical wave is absorbed exactly as in GR; only the core-interior potential ($r_h<r<r_0$) produces a
small prompt reflection (≤ 7.6 % at $r_0=1.5$). Echoes are **not** a prediction of the G04 core — they
require an extra reflecting surface (the mirror model above).

**Horizonless regular core $r_0=2\,r_s$** (tortoise depth to the centre $x(2)-x(0)=\pi$):

| $\ell$ | GR peak $t$ / amp | core peak $t$ / amp | $A_{\rm core}/A_{\rm GR}$ | core env at 120 | GR env at 120 |
|---|---|---|---|---|---|
| 2 | 43.66 / 0.4414 | 45.64 / 0.6958 | 1.577 | 0.00013 | 0.00013 |
| 0 | 45.00 / 0.2606 | 45.88 / 0.9833 | 3.774 | 0.00681 | 0.00689 |

The wave passes into the regular core and re-emerges as a **prompt reflected pulse** (no absorption:
1.58× the GR ringdown for $\ell=2$, 3.77× for $\ell=0$), with no delayed echo train (tail matches GR).

### G06_SpinAndVortexFlow

**Setup.** Equatorial acoustic flow $\mathbf v=-v_r\hat r+v_\varphi\hat\varphi$ with $v_r^2=1/r$
($r_s=2M=1$, $M=0.5$, $c=1$; the G03/G04 radial flow) and two tangential profiles:
* **vortex** (irrotational): $v_\varphi=L/r$ with the circulation $L=a=\chi M$ ($\Gamma=2\pi L$);
* **kerr_matched**: $v_\varphi(r)=r\,\omega_{\rm Kerr}(r)=2Mar/(r^3+a^2r+2Ma^2)$, so that the fluid
  angular velocity equals Kerr's shift $\omega_{\rm Kerr}=2Ma/[r^3+a^2(r+2M)]$.

Acoustic metric: $ds^2=-(1-v^2)dt^2+2v_r\,dr\,dt-2v_\varphi r\,d\varphi\,dt+dr^2+r^2d\varphi^2$. Its null
cone is the update rule $\dot{\mathbf x}=\mathbf v+c\hat n$ (prograde $\dot\varphi=(v_\varphi+\sqrt{1-v_r^2})/r$,
retrograde $(v_\varphi-\sqrt{1-v_r^2})/r$). ZAMO angular velocity $\Omega=-g_{t\varphi}/g_{\varphi\varphi}=v_\varphi/r$.
Rays are the null geodesics integrated as a Hamiltonian system in $(r,\varphi,t,P)$ with conserved $E$,
$p_\varphi=L$ (adaptive RK4); `Kerr.cs` is used only for the benchmark values.

**Frame dragging and vorticity ($\chi=0.5$):**

| $r/r_s$ | vortex $\Omega/\omega_{\rm Kerr}$ | kerr $\Omega/\omega_{\rm Kerr}$ | vortex $\omega_z$ | kerr $\omega_z$ |
|---|---|---|---|---|
| 1.01 | 1.133 | 1.000000000 | 0 | $-1.58\times10^{-1}$ |
| 1.5 | 1.569 | 1.0 | 0 | $-6.33\times10^{-2}$ |
| 2 | 2.047 | 1.0 | 0 | $-2.89\times10^{-2}$ |
| 5 | 5.015 | 1.0 | 0 | $-1.98\times10^{-3}$ |
| 10 | 10.007 | 1.0 | 0 | $-2.50\times10^{-4}$ |
| 20 | 20.003 | 1.0 | 0 | $-3.12\times10^{-5}$ |

The irrotational vortex gives $\Omega=L/r^2$ vs $\omega_{\rm Kerr}\sim2Ma/r^3$: the ratio grows as
$r/(2M)=r/r_s$ (10.007 at $r=10$, 20.003 at $r=20$). The Kerr-matched flow has $\Omega\equiv\omega_{\rm Kerr}$
by construction but $\omega_z=(1/r)\,d(rv_\varphi)/dr\propto-2Ma/r^3\ne0$: **an irrotational vortex cannot
reproduce Kerr's frame dragging**.

**Horizon ($|v_r|=c$) and ergosphere ($|\mathbf v|=c$):**

| $\chi$ | $r_h$ acoustic (both) | Kerr $r_+$ | $r_{\rm erg}$ vortex | $r_{\rm erg}$ kerr-matched | Kerr $r_{\rm erg}$ (equatorial) |
|---|---|---|---|---|---|
| 0 | 1.000000 | 1.000000 | 1.000000 | 1.000000 | 1.000000 |
| 0.25 | 1.000000 | 0.984123 | 1.015388 | 1.014117 | 1.000000 |
| 0.5 | 1.000000 | 0.933013 | 1.059017 | 1.044359 | 1.000000 |
| 0.9 | 1.000000 | 0.717945 | 1.172681 | 1.088973 | 1.000000 |

The acoustic horizon ($v_r=c$) is spin-independent at $r_s$ while Kerr's $r_+$ shrinks with spin; the
acoustic ergosphere moves outward with spin while Kerr's equatorial ergosphere stays at $2M=r_s$.

**Sagnac loop $\Delta t=t_{\rm retro}-t_{\rm pro}=4\pi r v_\varphi/(1-v^2)$** (exact for the kinematic
circular loop of the update rule):

| $\chi$ | $r/r_s$ | vortex $\Delta t$ | kerr-matched $\Delta t$ | Kerr exact $\frac{8\pi Ma}{r(1-2M/r)}$ | vortex rel. | kerr rel. |
|---|---|---|---|---|---|---|
| 0 | 10, 5 | 0 | 0 | 0 | 0 | 0 |
| 0.25 | 10 (20M) | 1.745632 | 0.174503 | 0.174533 | $+900\%$ | $-0.017\%$ |
| 0.25 | 5 (10M) | 1.965031 | 0.392417 | 0.392699 | $+400\%$ | $-0.072\%$ |
| 0.5 | 10 (20M) | 3.493084 | 0.348828 | 0.349066 | $+901\%$ | $-0.068\%$ |
| 0.5 | 5 (10M) | 3.939301 | 0.783146 | 0.785398 | $+402\%$ | $-0.287\%$ |
| 0.9 | 10 | 6.297354 | 0.626936 | 0.628319 | $+902\%$ | $-0.220\%$ |
| 0.9 | 5 | 7.140885 | 1.400664 | 1.413717 | $+405\%$ | $-0.923\%$ |

The vortex overestimates $\Delta t$ by $\Delta t_{\rm vortex}/\Delta t_{\rm Kerr}=10.0$ at $r=10\,r_s$ and
$5.0$ at $r=5\,r_s$ (the ratio scales as $r$: $1/r^2$ vs $1/r^3$). The Kerr-matched profile reproduces
Kerr's Sagnac to $<0.1\%$ at $20M$ and $<0.3\%$ at $10M$ for $\chi=0.5$ ($<1\%$ up to $\chi=0.9$).

**Photon spheres and critical impact parameters** (ray tracing; $\chi=0$ sanity: $b_c=\pm2.598076$,
$r_{\rm ph}=1.4984\approx1.5$):

| $\chi$ | profile | $b_{c+}$ | $r_{\rm ph+}$ | $b_{c-}$ | $r_{\rm ph-}$ |
|---|---|---|---|---|---|
| 0.5 | vortex | 1.930205 | 1.26843 | $-3.408992$ | 1.83544 |
| 0.5 | kerr_matched | 2.095313 | 1.25956 | $-3.040242$ | 1.76293 |
| 0.5 | Kerr ($\times M$) | 2.048133 | 1.173648 | $-3.069078$ | 1.766044 |
| 0.9 | vortex | 1.527561 | 1.16207 | $-4.119062$ | 2.15678 |
| 0.9 | kerr_matched | 1.827307 | 1.19657 | $-3.312862$ | 1.92012 |
| 0.9 | Kerr | 1.422211 | 0.778927 | $-3.416160$ | 1.955134 |

At $\chi=0.5$ kerr-matched: $b_{c+}$ $+2.3\%$, $r_{\rm ph+}$ $+7.3\%$, $b_{c-}$ $-0.94\%$, $r_{\rm ph-}$ $-0.18\%$;
vortex: $b_{c+}$ $-5.8\%$, $r_{\rm ph+}$ $+8.1\%$, $b_{c-}$ $+11.1\%$, $r_{\rm ph-}$ $+3.9\%$. At $\chi=0.9$
kerr-matched: $b_{c+}$ $+28.5\%$, $r_{\rm ph+}$ $+53.6\%$, $b_{c-}$ $-3.0\%$, $r_{\rm ph-}$ $-1.8\%$.

**Where the draining bathtub disagrees with Kerr:** (i) $v_\varphi\propto1/r$ vs Kerr's $\sim2Ma/r^2$ →
frame dragging $1/r^2$ vs $1/r^3$, Sagnac overestimated $\propto r$; (ii) matching Kerr's frame dragging
needs vorticity $\nabla\times\mathbf v\ne0$; (iii) the acoustic horizon stays at $r_s$ while Kerr's $r_+$
shrinks; (iv) the acoustic equatorial ergosphere lies outside $r_s$ and grows with spin, while Kerr's is
at $r_s$; (v) the retrograde photon sphere is close but the prograde one is displaced outward — strongly
so at high spin ($\chi=0.9$: $r_{\rm ph+}=1.197$ vs $0.779$), because the acoustic horizon cannot move
inward.

### G07_TwoBodyDynamics

**Task 1 — perihelion precession** (test particle, $GM=0.5$, $r_s=1$, 10 orbits). Turning points
$r_p=a(1-e)$, $r_a=a(1+e)$ fix $L^2=[f(r_a)-f(r_p)]/[f(r_p)/r_p^2-f(r_a)/r_a^2]$, $E^2=f(r_p)(1+L^2/r_p^2)$.
Three equations of motion: Newtonian; **acoustic_flow** geodesic of the G04 flow metric with
$f=1-W(r)$ from the G03 integration (no `Schwarzschild.cs`), $p_r'=-\tfrac12\,d[f(1+L^2/r^2)]/dr$;
**schwarzschild_exact** with the closed-form $f=1-1/r$ (same integrator). Perihelia from $p_r=0$ crossings.

| $a$ | $e$ | model | $\Delta\phi$/orbit | $3\pi r_s/[a(1-e^2)]$ | ratio | vs exact GR | $\|dE\|/E$ |
|---|---|---|---|---|---|---|---|
| 20 | 0.2 | newtonian | $10^{-7}$ | 0.490874 | 0.00 | — | $6.7\times10^{-11}$ |
| 20 | 0.2 | acoustic_flow | 0.5572561 | 0.490874 | 1.13523 | $-3.56\times10^{-5}$ | $9.5\times10^{-11}$ |
| 20 | 0.2 | schwarzschild_exact | 0.5572759 | 0.490874 | 1.13527 | 0 | $1.4\times10^{-12}$ |
| 50 | 0.2 | acoustic_flow | 0.2060760 | 0.196350 | 1.04954 | $-4.17\times10^{-5}$ | $6.1\times10^{-11}$ |
| 50 | 0.2 | schwarzschild_exact | 0.2060846 | 0.196350 | 1.04958 | 0 | $4.1\times10^{-13}$ |
| 100 | 0.2 | acoustic_flow | 0.1005375 | 0.098175 | 1.02407 | $-5.29\times10^{-5}$ | $5.4\times10^{-12}$ |
| 100 | 0.2 | schwarzschild_exact | 0.1005428 | 0.098175 | 1.02412 | 0 | $9.7\times10^{-14}$ |
| 20 | 0.5 | acoustic_flow | 0.7438913 | 0.628319 | 1.18394 | $-3.62\times10^{-5}$ | $1.1\times10^{-10}$ |
| 20 | 0.5 | schwarzschild_exact | 0.7439182 | 0.628319 | 1.18398 | 0 | $1.7\times10^{-11}$ |
| 50 | 0.5 | acoustic_flow | 0.2677357 | 0.251327 | 1.06529 | $-3.92\times10^{-5}$ | $4.5\times10^{-10}$ |
| 50 | 0.5 | schwarzschild_exact | 0.2677461 | 0.251327 | 1.06533 | 0 | $3.2\times10^{-12}$ |
| 100 | 0.5 | acoustic_flow | 0.1296155 | 0.125664 | 1.03145 | $-4.91\times10^{-5}$ | $3.4\times10^{-11}$ |
| 100 | 0.5 | schwarzschild_exact | 0.1296218 | 0.125664 | 1.03150 | 0 | $7.1\times10^{-13}$ |

* Newtonian: closed ellipse ($|\Delta\phi|\lesssim10^{-7}$ per orbit).
* The flow-metric geodesic reproduces the exact Schwarzschild precession to $3.6$–$5.3\times10^{-5}$ (the
  residual is the G03 flow vs $1/r$ difference): the Einstein precession is **emergent** from the flow.
* The first-order formula $3\pi r_s/[a(1-e^2)]$ is exceeded by the exact second-order correction
  ($O(r_s/p)$): ratio 1.135 at $a=20,e=0.2$ ($p=19.2$) down to 1.024 at $a=100$ ($p=96$) — the
  $1/[a(1-e^2)]$ scaling holds in the weak-field limit, the deviation is the expected $r_s/p$ term.
* $E$ conserved to $\le 2\times10^{-9}$, $L$ exact by construction.

**Task 2 — two-body orbits** ($d=20\,r_s$, 10 orbits, $G=1$; superposition potential of G02 = Newtonian
pair force):

| case | mode | $T$ measured | $T$ Kepler | COM drift | $\Delta E$ | $\Delta L$ | $a_0\to a_{\rm end}$ | $da/a$/orbit | $F_t/F_r$ |
|---|---|---|---|---|---|---|---|---|---|
| equal | instantaneous | 794.7671 | 794.7671 | 0 | $-2.7\times10^{-14}$ | $-3.4\times10^{-12}$ | 20 → 20.000000 | $-0.0$ | 0 |
| equal | retarded | 1817.72 | 794.7671 | 0 | $+1.223\times10^{-3}$ | $+0.4341$ | 20 → 92.097 | $+0.360$ | $+0.0653$ |
| asymmetric | instantaneous | 794.7671 | 794.7671 | $2.3\times10^{-13}$ | $-9.6\times10^{-15}$ | $-1.2\times10^{-12}$ | 20 → 20.000000 | $-0.0$ | 0 |
| asymmetric | retarded | 1040.57 | 794.7671 | **6.268** | $+3.654\times10^{-4}$ | $+0.1000$ | 20 → 56.993 | $+0.185$ | $+0.1310$ |

* Instantaneous superposition: Kepler III holds to $<10^{-6}$, COM drift $\le2.3\times10^{-13}$, $E$
  conserved to $3\times10^{-14}$, $L$ to $3\times10^{-12}$, no semi-major-axis drift.
* Naive retarded force ($c_{\rm flux}=c$, no aberration cancellation): strong **outspiral** —
  $a:20\to92$ over 10 orbits ($+36\%$/orbit, equal masses) and $20\to57$ ($+18\%$/orbit, asymmetric);
  energy and angular momentum **increase** ($F_t/F_r=+0.065$/$+0.131$, tangential force along the
  motion); for unequal masses the COM **drifts** by 6.27 because the retarded pair force violates
  momentum conservation.
* Why it fails: the retarded position lags in azimuth by $\omega\Delta=\omega d/c\approx0.158=v_{\rm rel}/c$;
  the force toward the lagging position acquires $F_t\approx(v/c)F_r$, doing positive work and positive
  torque. Scaled to a planet ($v/c\sim10^{-4}$) the fractional drift per orbit is $\sim2\pi v/c\sim10^{-3}$,
  against the observed $\sim10^{-10}$ stability — a naive retarded 1/0 flux violates solar-system
  stability unless the velocity/aberration cancellation (as in GR's 1PN/quadrupole sector) is supplied.

### G08_AberrationCancellation

Two masses on circular orbits of separation $d$ ($G=c=1$), RK4 with $dt=T/1000$, history of $(x,y,v,a)$
at every step **pre-filled with the exact circular orbit for $t\in[-d,0]$** (no start-up transient).
Four force-evaluation modes for the partner position:
**instantaneous** $\mathbf r_j(t)$; **retarded_naive** $\mathbf r_j(t_{\rm ret})$,
$t_{\rm ret}=t-|\mathbf r_i(t)-\mathbf r_j(t_{\rm ret})|$;
**retarded_linear** $\mathbf r_{\rm ret}+\mathbf v_{\rm ret}\Delta t$;
**retarded_accel** $\mathbf r_{\rm ret}+\mathbf v_{\rm ret}\Delta t+\tfrac12\mathbf a_{\rm ret}\Delta t^2$.
With $\omega\Delta t\approx v_{\rm rel}/c\equiv\epsilon$:
$$r(t-\Delta t)=r-v\Delta t+\tfrac12a\Delta t^2-\tfrac16\dot a\Delta t^3+\dots$$
$$r_{\rm ret}+v_{\rm ret}\Delta t=r-\tfrac12a\Delta t^2+\tfrac13\dot a\Delta t^3+\dots,\qquad
r_{\rm ret}+v_{\rm ret}\Delta t+\tfrac12a_{\rm ret}\Delta t^2=r-\tfrac16\dot a\Delta t^3+\dots$$
On a circular orbit the $O(\Delta t^2)$ residual is purely **radial** (collinear with the separation) — it does
not produce a tangential force — so the tangential aberration is the $O(\Delta t^3)$ $\dot a$ term:
coefficient $+1/3$ (linear) and $-1/6$ (quadratic extrapolation).

**Task 1 — four modes, $d=20\,r_s$, 10 orbits:**

| case | mode | $T$ meas | $T$ Kepler | $a(1\,{\rm orb})$ | $a_{\rm end}$ | $da/a$ @1 orb | $da/a$ @10 orb | COM drift | $\Delta E$ | $\Delta L$ | $F_t/F_r$ |
|---|---|---|---|---|---|---|---|---|---|---|---|
| equal | instantaneous | 794.767 | 794.767 | 20.00000 | 20.000000 | $-1.7\times10^{-12}$ | $-1.7\times10^{-12}$ | 0 | $-2.7\times10^{-14}$ | $-3.4\times10^{-12}$ | 0 |
| equal | retarded_naive | 1843.379 | 794.767 | 38.25431 | 92.218462 | $+9.13\times10^{-1}$ | $+3.61\times10^{-1}$ | 0 | $+1.224\times10^{-3}$ | $+0.4344$ | $+8.19\times10^{-2}$ |
| equal | retarded_linear | 818.934 | 794.767 | 20.15293 | 21.448950 | $+7.65\times10^{-3}$ | $+7.25\times10^{-3}$ | 0 | $+1.056\times10^{-4}$ | $+0.0140$ | $+6.41\times10^{-4}$ |
| equal | retarded_accel | 792.449 | 794.767 | 19.91780 | 19.145509 | $-4.11\times10^{-3}$ | $-4.27\times10^{-3}$ | 0 | $-6.97\times10^{-5}$ | $-8.54\times10^{-3}$ | $-3.26\times10^{-4}$ |
| asymmetric | instantaneous | 794.767 | 794.767 | 20.00000 | 20.000000 | $-1.7\times10^{-12}$ | $-1.7\times10^{-12}$ | $2.3\times10^{-13}$ | $-9.6\times10^{-15}$ | $-1.2\times10^{-12}$ | 0 |
| asymmetric | retarded_naive | 1047.047 | 794.767 | 26.33187 | 57.016855 | $+3.17\times10^{-1}$ | $+1.85\times10^{-1}$ | **6.261** | $+3.655\times10^{-4}$ | $+0.1000$ | $+1.44\times10^{-1}$ |
| asymmetric | retarded_linear | 803.457 | 794.767 | 20.05693 | 20.556395 | $+2.85\times10^{-3}$ | $+2.78\times10^{-3}$ | **1.136** | $+1.527\times10^{-5}$ | $+2.25\times10^{-3}$ | $+1.16\times10^{-3}$ |
| asymmetric | retarded_accel | 793.926 | 794.767 | 19.97030 | 19.698902 | $-1.49\times10^{-3}$ | $-1.51\times10^{-3}$ | $0.029$ | $-8.6\times10^{-6}$ | $-1.08\times10^{-3}$ | $-5.87\times10^{-4}$ |

* The **linear** extrapolation cancels the $O(\epsilon)$ aberration: $F_t/F_r$ drops from $8.2\times10^{-2}$
  to $6.4\times10^{-4}$, the one-orbit drift from $+91\%$ to $+0.76\%$ (a factor 120), energy/angular
  momentum pumping from $1.2\times10^{-3}$ to $1.1\times10^{-4}$.
* The **quadratic** extrapolation does *not* remove the residual: it halves it and **reverses the sign** —
  $F_t/F_r=-3.3\times10^{-4}$, a slow **inspiral** ($-0.41\%$ per orbit) instead of an outspiral.
* **COM drift** (unequal masses): naive 6.26, linear 1.14, quadratic 0.029 — only the quadratic
  extrapolation (which includes $\mathbf a_{\rm ret}$) is approximately momentum-conserving; the linear
  extrapolation still violates momentum conservation.

**Task 2 — $v/c$ scaling** (equal masses, 1 orbit, $d\in\{20,40,80,160\}\,r_s$,
$\epsilon=\sqrt{M_{\rm tot}/d}$):

| $d/r_s$ | $\epsilon$ | naive $F_t/F_r$ | linear $F_t/F_r$ | accel $F_t/F_r$ | naive $da/a$ | linear $da/a$ | accel $da/a$ |
|---|---|---|---|---|---|---|---|
| 20 | 0.15811 | $8.188\times10^{-2}$ | $6.408\times10^{-4}$ | $-3.259\times10^{-4}$ | $9.127\times10^{-1}$ | $7.647\times10^{-3}$ | $-4.110\times10^{-3}$ |
| 40 | 0.11180 | $5.738\times10^{-2}$ | $2.296\times10^{-4}$ | $-1.158\times10^{-4}$ | $6.137\times10^{-1}$ | $2.814\times10^{-3}$ | $-1.458\times10^{-3}$ |
| 80 | 0.07906 | $4.029\times10^{-2}$ | $8.176\times10^{-5}$ | $-4.106\times10^{-5}$ | $4.320\times10^{-1}$ | $1.015\times10^{-3}$ | $-5.163\times10^{-4}$ |
| 160 | 0.05590 | $2.834\times10^{-2}$ | $2.901\times10^{-5}$ | $-1.454\times10^{-5}$ | $3.106\times10^{-1}$ | $3.624\times10^{-4}$ | $-1.827\times10^{-4}$ |
| **slope** | | **1.020** | **2.977** | **2.991** | **1.034** | **2.934** | **2.994** |

* **retarded_naive** $\propto\epsilon^{1}$: the $O(v/c)$ tangential aberration.
* **retarded_linear** $\propto\epsilon^{3}$ (slope 2.98/2.93): the $O(\epsilon^2)$ residual is radial, the
  tangential/energy drift is the $O(\epsilon^3)$ $\dot a\Delta t^3$ term.
* **retarded_accel** also $\propto\epsilon^{3}$ (slope 2.99/2.99), coefficient $-1/6$ instead of $+1/3$:
  the quadratic extrapolation removes the radial $O(\epsilon^2)$ offset but not the tangential
  $O(\epsilon^3)$ term.
* GR's quadrupole radiation is $O(\epsilon^5)$: no polynomial position extrapolation reaches it — a
  consistent flux packet must carry the **retarded field itself** (positions + velocities + accelerations
  with the full Liénard–Wiechert structure, i.e. a field equation, not a particle extrapolation).

**What a Gflux flux packet must carry:** position only (instantaneous or retarded) → $O(v/c)$
aberration, solar-system outspiral $da/a\sim 4\epsilon$ per orbit ($\sim4\times10^{-4}$ for a planet) —
ruled out. Position + velocity → cancels $O(v/c)$, residual $O(\epsilon^3)\sim 2\epsilon^3$ per orbit
($\sim2\times10^{-12}$ for Earth) but the COM still drifts for unequal masses (1.14) — momentum is not
conserved. Position + velocity + acceleration → momentum conserved to 0.03, residual still $O(\epsilon^3)$
with the opposite sign (inspiral). Consistency with solar-system stability therefore requires *at least*
position + velocity + acceleration and, to reach the observed $O(\epsilon^5)$ level, the full retarded
field structure.

### G08b_AsymmetricRetardation

G08 used the flat light-cone delay $\Delta t=|\mathbf r_i-\mathbf r_j|/c$. G08b replaces it by Gflux's own
one-way river delay — the Painlevé–Gullstrand null-cone condition — along the straight segment from the
retarded source to the receiver:
$$\Delta t=\int_0^{d}\frac{ds}{c+\mathbf v_{\rm flow}(\mathbf r(s),t_s)\cdot\hat{\mathbf s}},\qquad
\mathbf v_{\rm flow}(\mathbf r,t)=-\sum_k v_k(|\mathbf r-\mathbf r_k(t)|)\,\hat{\mathbf r}_k,$$
with the G04 regularized uniform-sphere core ($v^2=3M/r_0-Mr^2/r_0^3$ inside, $2M/r$ outside,
$r_0=4M=2\,r_s$, horizonless) superposed over both masses, each mass's flow taken at its position at the
moment the ray passes ($t_s=t_{\rm ret}+\int_0^s ds'/(c+\mathbf v\cdot\hat{\mathbf s})$ accumulated along the
ray, read from the history), and the fixed point $t_{\rm ret}=t-\Delta t(\mathbf r_j(t_{\rm ret}))$ solved in
3 iterations. Everything else is G08: masses $0.25/0.25$ and $0.45/0.05$, $d=20\,r_s$, 10 orbits, RK4 with
$dt=T/1000$, history pre-filled with the circular orbit, modes retarded_naive / linear / accel. The
flat-delay rows reproduce G08 to $<5\times10^{-3}$ in $a_{\rm end}$ and $F_t/F_r$ (the delay is re-evaluated
once per step instead of once per RK4 stage).

**Task 1 — static one-way delay along the separation** ($\Delta(2\!\to\!1)$ = signal from body 2 to body 1):

| case | $d/r_s$ | flat | $\Delta(2\!\to\!1)$ | $\Delta(1\!\to\!2)$ | $\delta(2\!\to\!1)$ | $\delta(1\!\to\!2)$ | $\delta/d$ $(2\!\to\!1)$ | $\delta/d$ $(1\!\to\!2)$ |
|---|---|---|---|---|---|---|---|---|
| equal | 20 | 20 | 22.370941 | 22.370941 | $+2.3709$ | $+2.3709$ | $+1.1855\times10^{-1}$ | $+1.1855\times10^{-1}$ |
| equal | 40 | 40 | 43.382845 | 43.382845 | $+3.3828$ | $+3.3828$ | $+8.4571\times10^{-2}$ | $+8.4571\times10^{-2}$ |
| equal | 80 | 80 | 84.436031 | 84.436031 | $+4.4360$ | $+4.4360$ | $+5.5450\times10^{-2}$ | $+5.5450\times10^{-2}$ |
| equal | 160 | 160 | 165.482589 | 165.482589 | $+5.4826$ | $+5.4826$ | $+3.4266\times10^{-2}$ | $+3.4266\times10^{-2}$ |
| asymmetric | 20 | 20 | 16.984428 | 30.849441 | $-3.0156$ | $+10.8494$ | $-1.5078\times10^{-1}$ | $+5.4247\times10^{-1}$ |
| asymmetric | 40 | 40 | 35.221864 | 54.703233 | $-4.7781$ | $+14.7032$ | $-1.1945\times10^{-1}$ | $+3.6758\times10^{-1}$ |
| asymmetric | 80 | 80 | 72.537555 | 99.402730 | $-7.4624$ | $+19.4027$ | $-9.3281\times10^{-2}$ | $+2.4253\times10^{-1}$ |
| asymmetric | 160 | 160 | 148.513384 | 185.345237 | $-11.4866$ | $+25.3452$ | $-7.1791\times10^{-2}$ | $+1.5841\times10^{-1}$ |

* **Equal masses: the delay is longer than $d$ and direction-symmetric.** The signal is slowed near the
  source and sped up near the receiver; the $O(v)$ terms cancel **exactly** ($\int_0^d \mathbf v\cdot\hat{\mathbf s}\,ds=0$
  to machine precision since the two endpoint contributions are equal and opposite), the surviving $O(v^2)$
  term $\int(\mathbf v\cdot\hat{\mathbf s})^2ds$ grows logarithmically — asymptotically $4M\ln(d/r_0)=2r_s\ln(d/r_0)$
  — and the higher ($O(v^4)$) terms add and slowly saturate: measured $d\delta/d\ln d=1.46$–$1.51$ over
  $d=20$–$160\,r_s$ ($r_s=0.5$).
* **Unequal masses: the delay is direction-dependent and $O(v)$-dominated.** Light$\to$heavy is **shorter**
  ($-15.1\%$ at $d=20$), heavy$\to$light **longer** ($+54.2\%$): the heavy mass's inflow drags the ray in
  near the receiver and holds it back near the source. Both grow $\sim\sqrt d$ (weak-field leading term
  $\pm2\sqrt d(\sqrt{2M_j}-\sqrt{2M_i})$, reduced in magnitude by the core regularisation: measured
  $-3.02\to-11.49$ and $+10.85\to+25.35$ over $d=20\to160$).
* **Core-radius sensitivity** ($r_0=1.6/2.0/3.0\,r_s$, $d=20$): equal $|\delta|/d=0.162/0.119/0.078$;
  asymmetric $1\!\to\!2$: $0.731/0.542/0.413$, $2\!\to\!1$: $-0.146/-0.151/-0.153$. The **sign and the
  direction asymmetry are robust**; the magnitude of the near-horizon part is core-model dependent at the
  $\pm30\%$ level — the same cutoff dependence as in G04.

**Task 2 — two-body orbit, $d=20\,r_s$, 10 orbits, flat vs asymmetric delay** ($\Delta t_1,\Delta t_2$ = the
delays seen by body 1 / body 2):

| case | mode | delay | $\Delta t_1$ | $\Delta t_2$ | $\Delta t/d$ (1 / 2) | $a_{\rm end}$ | $da/a$ @1 orb | COM | $\Delta E$ | $\Delta L$ | $F_t/F_r$ |
|---|---|---|---|---|---|---|---|---|---|---|---|
| equal | naive | flat | 20.0382 | 20.0382 | 1.0019 / 1.0019 | 92.242754 | $+9.123\times10^{-1}$ | 0 | $+1.224\times10^{-3}$ | $+0.4345$ | $+8.187\times10^{-2}$ |
| equal | naive | asym | 22.1390 | 22.1390 | 1.1070 / 1.1070 | 90.358642 | $+1.022$ | 0 | $+1.217\times10^{-3}$ | $+0.4306$ | $+9.076\times10^{-2}$ |
| equal | linear | flat | 19.9778 | 19.9778 | 0.9989 / 0.9989 | 21.448915 | $+7.646\times10^{-3}$ | 0 | $+1.055\times10^{-4}$ | $+0.0140$ | $+6.407\times10^{-4}$ |
| equal | linear | asym | 22.1030 | 22.1030 | 1.1051 / 1.1051 | 21.879057 | $+1.017\times10^{-2}$ | 0 | $+1.342\times10^{-4}$ | $+0.0181$ | $+8.633\times10^{-4}$ |
| equal | accel | flat | 19.9377 | 19.9377 | 0.9969 / 0.9969 | 19.145503 | $-4.110\times10^{-3}$ | 0 | $-6.974\times10^{-5}$ | $-8.537\times10^{-3}$ | $-3.259\times10^{-4}$ |
| equal | accel | asym | 22.0565 | 22.0565 | 1.1028 / 1.1028 | 18.821526 | $-5.571\times10^{-3}$ | 0 | $-9.783\times10^{-5}$ | $-1.182\times10^{-2}$ | $-4.411\times10^{-4}$ |
| asymmetric | naive | flat | 20.0098 | 20.0169 | 1.0005 / 1.0008 | 57.014532 | $+3.165\times10^{-1}$ | 6.260 | $+3.655\times10^{-4}$ | $+0.1000$ | $+1.442\times10^{-1}$ |
| asymmetric | naive | asym | 16.9366 | 30.7825 | 0.8468 / 1.5391 | 61.063772 | $+3.686\times10^{-1}$ | 4.389 | $+3.786\times10^{-4}$ | $+0.1061$ | $+1.224\times10^{-1}$ |
| asymmetric | linear | flat | 19.9920 | 19.9921 | 0.9996 / 0.9996 | 20.556391 | $+2.846\times10^{-3}$ | 1.136 | $+1.527\times10^{-5}$ | $+2.245\times10^{-3}$ | $+1.163\times10^{-3}$ |
| asymmetric | linear | asym | 16.9283 | 30.7821 | 0.8464 / 1.5391 | 21.130608 | $+5.978\times10^{-3}$ | 0.5608 | $+3.012\times10^{-5}$ | $+3.941\times10^{-3}$ | $+7.077\times10^{-4}$ |
| asymmetric | accel | flat | 19.9775 | 19.9775 | 0.9989 / 0.9989 | 19.698900 | $-1.485\times10^{-3}$ | 0.0292 | $-8.598\times10^{-6}$ | $-1.075\times10^{-3}$ | $-5.872\times10^{-4}$ |
| asymmetric | accel | asym | 16.9105 | 30.7551 | 0.8455 / 1.5378 | 19.350489 | $-3.133\times10^{-3}$ | 0.0066 | $-1.888\times10^{-5}$ | $-2.330\times10^{-3}$ | $-3.584\times10^{-4}$ |

The orbit delays agree with the static ones to $\sim1\%$ (equal $1.107$ vs $1.119$; asymmetric $0.847/1.539$
vs $0.847/1.542$): the segment now starts at the *retarded* partner position, so the retarded geometry only
shifts the delay at the percent level, and on a circular orbit it is constant in time.

**Each body's residual is rescaled by $(\Delta t_{\rm asym}/\Delta t_{\rm flat})^{p}$, $p=1$ (naive) or
$p=3$ (linear, accel) — verified to $<1\%$ in all six cases:**

| case | mode | $F_t/F_r$ ratio asym/flat | $(\Delta t_{\rm asym}/\Delta t_{\rm flat})^p$ |
|---|---|---|---|
| equal | naive | 1.1086 | 1.1048 |
| equal | linear | 1.3474 | 1.3542 |
| equal | accel | 1.3535 | 1.3538 |
| asymmetric | naive | 0.8488 | 0.8464 |
| asymmetric | linear | 0.6085 | 0.6071 |
| asymmetric | accel | 0.6104 | 0.6065 |

* **Equal masses — every residual grows** (the delay is $+10.7\%$): $F_t/F_r$ $\times1.11$ (naive),
  $\times1.35$ (linear/accel); $|da/a|$ @1 orb: $0.912\to1.022$, $0.7646\%\to1.017\%$, $-0.411\%\to-0.557\%$;
  $a_{\rm end}$ $92.243\to90.359$ (naive), $21.449\to21.879$ (linear), $19.1455\to18.8215$ (accel).
  COM drift stays **exactly 0** (equal masses — symmetry).
* **Unequal masses — the direction asymmetry splits the two bodies.** Body 1 (heavy) receives over the
  short light$\to$heavy delay ($-15\%$): its $F_t/F_r$ drops $0.1442\to0.1224$ (ratio $0.849$). Body 2
  (light) receives over the long heavy$\to$light delay ($+54\%$): its residual scales $\times1.54$ (naive)
  or $\times3.65$ (linear/accel). The **relative orbit** responds to the mass-weighted mean delay
  ($23.86$ vs $20$): $da/a$ @1 orb increases $+16\%$ (naive, $0.3165\to0.3686$), $\times2.10$ (linear,
  $2.846\times10^{-3}\to5.978\times10^{-3}$) and $\times2.11$ (accel, $-1.485\times10^{-3}\to-3.133\times10^{-3}$);
  $a_{\rm end}$ $57.015\to61.064$ (naive), $20.556\to21.131$ (linear), $19.699\to19.350$ (accel).
  The **COM drift shrinks** ($6.260\to4.389$, $1.136\to0.5608$, $0.0292\to0.00661$) because the two
  bodies' tangential forces become more balanced when the two delays differ.
* Signs are unchanged in all six cases: naive/linear outspiral ($F_t/F_r>0$), accel inspiral
  ($F_t/F_r<0$); $\Delta E$ and $\Delta L$ follow the sign of the drift in every row.

**Task 2b — $v/c$ scaling sweep** (equal masses, 1 orbit, $d\in\{20,40,80,160\}\,r_s$,
$\epsilon=\sqrt{M_{\rm tot}/d}$):

| delay | naive $F_t/F_r$ | linear $F_t/F_r$ | accel $F_t/F_r$ | naive $da/a$ | linear $da/a$ | accel $da/a$ |
|---|---|---|---|---|---|---|
| flat (G08) | 1.020 | 2.977 | 2.991 | 1.034 | 2.934 | 2.994 |
| asymmetric | 1.087 | 3.169 | 3.187 | 1.116 | 3.114 | 3.191 |

* The flat-delay slopes reproduce G08 (1.020/2.977/2.991, 1.034/2.934/2.994) with the delay solved once
  per step instead of once per RK4 stage — the integrator change is immaterial.
* The shift is **entirely** the decay of the fractional delay: $\Delta t/d=1.107$ at $\epsilon=0.158\to
  1.036$ at $\epsilon=0.056$, i.e. $d\ln(\Delta t/d)/d\ln\epsilon=+0.0641$; the residual scales as
  $(\Delta t/d)^p$ with **constant** $p$, so $\text{slope}_{\rm asym}=\text{slope}_{\rm flat}\,(1+0.0641)$
  — $1.020\times1.0641=1.085$ (obs 1.087), $2.977\times1.0641=3.168$ (3.169), $2.991\times1.0641=3.183$
  (3.187), drift $1.034\times1.0641=1.100$ (1.116), $2.934\times1.0641=3.122$ (3.114),
  $2.994\times1.0641=3.186$ (3.191). **The power-law orders are unchanged: $O(\epsilon)$, $O(\epsilon^3)$,
  $O(\epsilon^3)$.** No new scaling law appears and nothing approaches GR's $O(\epsilon^5)$.

**Verdict — the asymmetric one-way delay neither cancels nor creates aberration; it is a kinematic
rescaling of the existing residual by $(\Delta t_{\rm asym}/\Delta t_{\rm flat})^p$.** It adds a genuine
Shapiro-like timing shift (logarithmic in $d$ for equal masses, $\pm\sqrt d$ for unequal masses and
direction-dependent), but that shift enters the force law only through the same $\Delta t^p$ the
retarded-position offset already carries. It *worsens* the equal-mass aberration ($\times1.11$ naive,
$\times1.35$ linear/accel), *splits and mostly worsens* the unequal-mass case (heavy-body residual
$\times0.85$, light-body residual $\times1.54$–$3.65$, relative drift $\times1.16$–$2.1$, COM drift
improves), and leaves the required packet content of G08 unchanged — position + velocity (+ acceleration),
with the full retarded field needed for $O(\epsilon^5)$.

### G09_TensorFieldAnd1PN

The minimal energy–momentum (tensor) coupling for a self-consistent two-body theory: the Einstein–Infeld–Hoffmann
1PN equations of motion,
$$\mathbf a_i=-\frac{Gm_j}{r^2}\mathbf n_{ij}
+\frac{Gm_j}{c^2r^2}\Big[\mathbf n_{ij}\Big(-v_i^2-2v_j^2+4\,\mathbf v_i\!\cdot\!\mathbf v_j
+\tfrac32(\mathbf n_{ij}\!\cdot\!\mathbf v_j)^2+\frac{5Gm_i}{r}+\frac{4Gm_j}{r}\Big)
+(\mathbf v_i-\mathbf v_j)\big(4\,\mathbf n_{ij}\!\cdot\!\mathbf v_i-3\,\mathbf n_{ij}\!\cdot\!\mathbf v_j\big)\Big],$$
$\mathbf n_{ij}=(\mathbf x_i-\mathbf x_j)/r$. Verified numerically (complex-step derivatives) to be the
Euler–Lagrange acceleration of the harmonic-coordinate 1PN Lagrangian
$$L=\tfrac12m_1v_1^2+\tfrac12m_2v_2^2+\frac{Gm_1m_2}{r}
+\frac1{c^2}\Big[\tfrac18(m_1v_1^4+m_2v_2^4)
+\frac{Gm_1m_2}{2r}\big(3(v_1^2+v_2^2)-7\,\mathbf v_1\!\cdot\!\mathbf v_2-(\mathbf n\!\cdot\!\mathbf v_1)(\mathbf n\!\cdot\!\mathbf v_2)\big)
-\frac{G^2m_1m_2(m_1+m_2)}{2r^2}\Big]$$
to $10^{-12}$ (for both bodies). Conservation diagnostics are the 1PN Noether charges of that Lagrangian:
$E=\sum\mathbf v_i\!\cdot\!\mathbf p_i-L$, $\mathbf P=\sum\mathbf p_i$, $J=\sum\mathbf x_i\times\mathbf p_i$,
$\mathbf p_i=\partial L/\partial\mathbf v_i$.

**Task 1 — orbits, $d=20\,r_s$, 10 orbits, same masses as G08.** Two initial conditions: the G08 data
("newtonian_ic", Newtonian circular speed) and the 1PN-consistent circular orbit ("1pn_circular_ic": the
relative speed solved so that $a_{\rm rel}=-v_c^2/d$, velocities in the 1PN frame $\mathbf P=0$).

| case | IC | $T$ meas | $T$ Kep | $a_0$ | $a(1\,{\rm orb})$ | $a_{\rm end}$ | $da/a$ @1 | $da/a$ @10 | COM | $\Delta P$ | $|\Delta E|/E$ | $|\Delta J|/J$ | $F_t/F_r$ |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| equal | newtonian_ic | 949.008 | 794.767 | 20.000000 | 20.432061 | 20.08719 | $+2.160\times10^{-2}$ | $+4.360\times10^{-4}$ | 0 | 0 | $4.300\times10^{-3}$ | $1.119\times10^{-3}$ | $3.691\times10^{-3}$ |
| equal | 1pn_circular_ic | 824.976 | 794.767 | 18.658537 | 18.658537 | 18.658537 | $-2.659\times10^{-12}$ | $-1.484\times10^{-12}$ | 0 | 0 | $1.394\times10^{-11}$ | $6.382\times10^{-12}$ | $-8.512\times10^{-13}$ |
| asymmetric | newtonian_ic | 959.560 | 794.767 | 20.000000 | 20.526556 | 20.36085 | $+2.633\times10^{-2}$ | $+1.804\times10^{-3}$ | 0.1808 | $3.921\times10^{-5}$ | $5.442\times10^{-3}$ | $1.621\times10^{-3}$ | $3.472\times10^{-3}$ |
| asymmetric | 1pn_circular_ic | 826.423 | 794.767 | 18.602261 | 18.602260 | 18.60217 | $-3.589\times10^{-8}$ | $-5.025\times10^{-7}$ | 0.0483 | $1.187\times10^{-5}$ | $8.730\times10^{-7}$ | $3.706\times10^{-6}$ | $1.098\times10^{-6}$ |

* **1pn_circular_ic — the 1PN circular orbit is an exact stationary solution**: $a(t)$ constant to
  $3\times10^{-12}$ (equal) / $5\times10^{-7}$ (asymmetric), $F_t/F_r\le10^{-6}$, $|\Delta E|/E\le9\times10^{-7}$,
  $|\Delta J|/J\le4\times10^{-6}$, $|\Delta P|\le1.2\times10^{-5}$, COM drift $0$ / $0.048$. The 1PN circular
  speed is **slower** than Newtonian ($v_c/v_N=0.9635$, $T=824.98$ vs Kepler $794.77$): at $v_N$ the 1PN
  correction to the radial balance is $(3-\eta)(GM/c^2d)=2.75\times0.025=6.9\%$ in the force, so the
  Newtonian osculating $a$ of the 1PN circular orbit (radius 20) is $18.66$, not 20.
* **newtonian_ic — the G08 initial data are 1PN-eccentric**: the Newtonian circular speed in the 1PN dynamics
  excites $e\approx0.07$ ($r$ oscillates $20\to23.7$), the orbit precesses $0.43$–$0.47$ rad/orbit, and the
  polar-angle sweep time is $949$–$960$ (not the orbital period). $a(t)$ oscillates ($da/a$@1 orbit
  $2.2/2.6\times10^{-2}$) but the average per-orbit drift over 10 orbits is 49× (equal) / 15× (asymmetric)
  smaller — a **bounded oscillation, not a secular drift**.
* **Conservation level**: $|\Delta P|$, $|\Delta E|/E$, $|\Delta J|/J$ are the $O((v/c)^2)$ truncation residual
  of the 1PN-truncated Euler–Lagrange system (the 1PN-truncated dynamics is not exactly Hamiltonian with
  respect to the truncated $L$): with the Newtonian IC it scales as $d^{-3.0}$
  ($|\Delta E|/E=4.3\times10^{-3}\to5.2\times10^{-4}\to6.4\times10^{-5}\to7.9\times10^{-6}$ for
  $d=20\to160\,r_s$). The COM drift for unequal masses (0.18) is the same effect: $\mathbf P$ has drifted to
  $\sim3.5\times10^{-5}$ (2PN level) and the Newtonian centroid moves at $\mathbf P/M$ — 130× smaller than G08's
  naive 6.26.

**Task 1b — two-body perihelion precession** (equal masses $0.25/0.25$, $e=0.2$, initial condition solved by
Newton iteration on the turning radii so that the 1PN orbit has the target $(a,e)$: $a_{\rm meas}=20.000/50.000/100.000$,
$e_{\rm meas}=0.200$):

| $a/r_s$ | $\Delta\phi$ meas | $3\pi r_s/[a(1-e^2)]$ | ratio | exact GR | 2PN+ excess |
|---|---|---|---|---|---|
| 20 | 0.485597 | 0.490875 | 0.98925 | 0.557082 | +13.5 % |
| 50 | 0.196549 | 0.196349 | 1.00102 | 0.206060 | +4.9 % |
| 100 | 0.098298 | 0.098175 | 1.00125 | 0.100538 | +2.4 % |

The 1PN EIH precession reproduces $3\pi r_s/[a(1-e^2)]$ to 1.1 % at $20\,r_s$ and 0.1 % at $50,100\,r_s$; the
exact GR value (2PN+ terms) exceeds it by 13.5 % / 4.9 % / 2.4 % — the same ratios as the G07 test-particle
flow metric (1.135/1.050/1.024) — the 1PN truncation, not the dynamics, is the limitation.

**Task 2 — term ablation** (eccentric equal-mass $a=20\,r_s$, $e=0.2$; charge violations measured on the
asymmetric $0.45/0.05$ eccentric orbit as $\max|\dot P|$, $\max|\dot E|$ of the 1PN charges):

| variant | $\Delta\phi$/orbit | ratio to 1PN | $\max|\dot P|$ | $\max|\dot E|$ |
|---|---|---|---|---|
| full EIH | 0.485597 | 0.98925 | $9.34\times10^{-8}$ | $6.84\times10^{-8}$ |
| drop $(v_i-v_j)(4\,n\!\cdot\!v_i-3\,n\!\cdot\!v_j)$ | $-0.113063$ | $-0.22279$ | $3.60\times10^{-7}$ | $2.95\times10^{-7}$ |
| drop $4\,v_i\!\cdot\!v_j$ | 0.287216 | 0.60282 | $1.03\times10^{-7}$ | $1.07\times10^{-7}$ |
| drop $\tfrac32(n\!\cdot\!v_j)^2$ | 0.485681 | 0.98917 | $1.49\times10^{-7}$ | $6.78\times10^{-8}$ |
| drop $5Gm_i/r+4Gm_j/r$ | 1.285015 | 2.22095 | $2.23\times10^{-6}$ | $2.01\times10^{-7}$ |
| Newtonian only | 0.000000 | 0 | $4.38\times10^{-7}$ | $4.17\times10^{-7}$ |

* **The gravitomagnetic (current–current, $g_{0i}$) velocity-difference term is essential**: removing it flips
  the sign of the apsidal advance ($-0.113$ vs $+0.486$), raises $|\dot P|$ 3.9× and $|\dot E|$ 4.3×. It is
  what makes the 1PN two-body dynamics momentum-conserving and supplies the vorticity/frame-dragging content
  that G06's irrotational vortex lacked (the 1PN gravitomagnetic vector potential $A_i\propto\sum m\,v_i/r$ has
  a nonzero curl).
* The **$4\,\mathbf v_i\!\cdot\!\mathbf v_j$** current–current part carries ~40 % of the 1PN precession;
  the **$(n\!\cdot\!v_j)^2$** convective term is negligible for quasi-circular orbits (0.02 %); the **1PN
  potential** terms $5Gm_i/r+4Gm_j/r$ more than double the precession when removed and raise $|\dot P|$ 24×;
  Newtonian only gives zero precession.

**Task 2b — $v/c$ scaling sweep** (equal masses, 1 orbit, $d\in\{20,40,80,160\}\,r_s$,
$\epsilon=\sqrt{M_{\rm tot}/d}$):

| $d/r_s$ | $\epsilon$ | EIH 1pn-circular $da/a$ | EIH Newtonian-IC $da/a$ | G08 naive | G08 linear | G08 accel |
|---|---|---|---|---|---|---|
| 20 | 0.15811 | $-2.659\times10^{-12}$ | $+2.160\times10^{-2}$ | $+9.127\times10^{-1}$ | $+7.647\times10^{-3}$ | $-4.110\times10^{-3}$ |
| 40 | 0.11180 | $-1.784\times10^{-12}$ | $+1.385\times10^{-3}$ | $+6.137\times10^{-1}$ | $+2.814\times10^{-3}$ | $-1.458\times10^{-3}$ |
| 80 | 0.07906 | $-1.688\times10^{-12}$ | $+8.171\times10^{-5}$ | $+4.320\times10^{-1}$ | $+1.015\times10^{-3}$ | $-5.163\times10^{-4}$ |
| 160 | 0.05590 | $-1.684\times10^{-12}$ | $+4.900\times10^{-6}$ | $+3.106\times10^{-1}$ | $+3.624\times10^{-4}$ | $-1.827\times10^{-4}$ |

* EIH 1pn-circular: $|da/a|=2.7\times10^{-12}$ and $|F_t/F_r|\le8.5\times10^{-13}$ at every $d$ (integrator
  tolerance), $|\Delta E|/E\le2\times10^{-12}$ — **the $O(\epsilon)$ and $O(\epsilon^3)$ aberration drifts of
  G08 vanish completely**; no secular drift at 1PN order.
* EIH Newtonian-IC: the bounded 1PN-eccentricity oscillation decays as $d^{-4.06}$ ($da/a$) and $d^{-2.03}$
  ($F_t/F_r$) — a bounded conservative oscillation, not a secular force (at $d=20$ the drift already drops 49×
  from orbit 1 to the 10-orbit average).

**Which term kills each failure mode of G06–G08b.** (i) G06's missing vorticity/frame-dragging is the
gravitomagnetic $g_{0i}$ coupling: the $\mathbf v_i\cdot\mathbf v_j$ and $(\mathbf v_i-\mathbf v_j)(\mathbf n\cdot\mathbf v)$
terms — without the latter the apsidal advance has the wrong sign. (ii) G07/G08's $O(v/c)$ aberration is
cancelled by the same velocity terms: the coefficient $4\,\mathbf n\!\cdot\!\mathbf v_i-3\,\mathbf n\!\cdot\!\mathbf v_j$
is the 1PN aberration cancellation, so the 1PN momentum is conserved to 2PN ($|\Delta P|\le4\times10^{-5}$) for
**unequal masses too** — the COM drift drops from 6.26 (G08 naive) to 0.048 (1PN circular) / 0.18 (Newtonian IC,
2PN truncation). (iii) G08's $O(\epsilon^3)$ residual and its COM drift are the signature of a
*position*-extrapolated force; the EIH acceleration is velocity-dependent (and the 1PN Lagrangian contains
$\mathbf v^4$ and $\mathbf v_i\!\cdot\!\mathbf v_j$ terms), which removes it at $O(\epsilon^3)$. (iv) What the
1PN EIH still cannot supply is $O(\epsilon^5)$ radiation reaction — that needs a dynamical field equation
(G11).

See `Docs/Final_Synthesis.md` for the G01–G09 summary.

### G10_QuantumGraphFlow

The bridge from the Gflux discrete flow graph to quantum mechanics:
$$i\hbar\,\partial_t\psi=\Big[-\frac{\hbar^2}{2m}\nabla^2+V_{\rm eff}(r)\Big]\psi,\qquad
V_{\rm eff}=m\Phi=-\tfrac12 m v^2(r),$$
with $v^2(r)$ from the **G03 discrete flow table** ($v^2=2\Phi=1/r$ for $GM=1/2$, interpolated with
`LogGridCubic`) and the **G04 regularized core** ($v^2=3GM/r_0-GMr^2/r_0^3$ inside $r_0$). Time evolution is
Crank–Nicolson on a uniform chain (`QuantumChain1D`: $(\mathbf 1+i\,\Delta t\,H/2\hbar)\psi^{n+1}
=(\mathbf 1-i\,\Delta t\,H/2\hbar)\psi^n$, complex tridiagonal Thomas sweep, Dirichlet ends). Units
$\hbar=c=1$; the mass $m$ is a stated parameter of each run.

**Task 1a — Ehrenfest** ($m=500$, Gaussian $\sigma=0.25$ at $r_0=20\,r_s$, chain $r\in[10,30]$ with $a=0.005$,
$\Delta t=0.01$, $T=20$; the classical orbit integrates $\ddot r=\tfrac12v^{2\prime}(r)=-GM/r^2$):

| quantity | value |
|---|---|
| norm drift $\max\,\big|\|\psi\|^2-1\big|$ | $6.2\times10^{-15}$ |
| energy drift $\max\,\big|\langle H\rangle-\langle H\rangle_0\big|$ | $1.2\times10^{-15}$ |
| centroid residual $\max\,\big|\langle r\rangle-r_{\rm cl}\big|$ | $3.5\times10^{-5}$ (displacement $0.251$, i.e. $1.4\times10^{-4}$ relative) |
| momentum residual $\max\,\big|\langle p\rangle-m v_{\rm cl}\big|$ | $2.7\times10^{-3}$ ($m v_{\rm cl}(T)=-12.605$, i.e. $2.2\times10^{-4}$ relative) |
| discrete Ehrenfest identity $\dot{\langle p\rangle}/(-\langle V'\rangle)$ at $T$ | 0.99794 |

The centroid tracks the classical trajectory to $10^{-4}$ of the displacement; the residual is the
$O(\sigma^2/r^2)$ curvature correction of the Ehrenfest expansion, not an integrator error (the energy and
norm drifts are at machine precision).

**Task 2 — COW neutron-interferometer phase** ($m=500$, $\sigma=0.25$, $a=0.005$, $\Delta t=0.005$; two
packets at $r_1$ and $r_1+\Delta h$ evolved for $T$, then recombined by shifting arm 2 back by $\Delta h$, an
integer number of grid steps; $\Delta\phi=\arg\langle\psi_1(T)|\,\text{shift}_{\Delta h}\psi_2(T)\rangle$):

| $r_1$ | $\Delta h$ | $T$ | $\Delta\phi_{\rm meas}$ | $\Delta\phi_{\rm COW}=-m g\Delta h T/\hbar$ | ratio | $\|\text{overlap}\|$ | $gT^2/r$ |
|---|---|---|---|---|---|---|---|
| 20 | 0.05 | 8 | $-0.249820$ | $-0.249376$ | 1.00178 | 0.99998 | $4.0\times10^{-3}$ |
| 20 | 0.10 | 8 | $-0.498394$ | $-0.497509$ | 1.00178 | 0.99992 | $4.0\times10^{-3}$ |
| 20 | 0.20 | 8 | $-0.991841$ | $-0.990075$ | 1.00178 | 0.99969 | $4.0\times10^{-3}$ |
| 20 | 0.40 | 8 | $-1.964186$ | $-1.960592$ | 1.00183 | 0.99881 | $3.9\times10^{-3}$ |
| 20 | 0.20 | 4 | $-0.495430$ | $-0.495037$ | 1.00079 | 0.99992 | $9.9\times10^{-4}$ |
| 20 | 0.20 | 16 | $-1.991602$ | $-1.980149$ | 1.00578 | 0.99973 | $1.6\times10^{-2}$ |
| 60 | 0.20 | 8 | $-0.110750$ | $-0.110742$ | 1.00008 | 1.00000 | $1.5\times10^{-4}$ |
| 60 | 0.20 | 16 | $-0.221533$ | $-0.221483$ | 1.00023 | 1.00000 | $5.9\times10^{-4}$ |
| 60 | 0.40 | 8 | $-0.220767$ | $-0.220748$ | 1.00009 | 1.00000 | $1.5\times10^{-4}$ |

* The measured phase matches the COW benchmark $-m g\Delta hT/\hbar$ (with $g=GM/\bar r^2$ at the midpoint
  $\bar r=r_1+\Delta h/2$) to $1.8\times10^{-3}$ at $r_1=20\,r_s$, $T=8$ and to $7.8\times10^{-5}$ at
  $r_1=60\,r_s$ ($g$ 9× smaller).
* **Linear in $\Delta h$**: the ratio $\Delta\phi_{\rm meas}/\Delta\phi_{\rm COW}$ is constant across
  $\Delta h=0.05$–$0.4$ to $5\times10^{-5}$.
* **Linear in $T$**: $\Delta\phi(8)/(2\Delta\phi(4))-1=1.0\times10^{-3}$;
  $\Delta\phi(16)/(2\Delta\phi(8))-1=4.0\times10^{-3}$.
* The residual deviation from the benchmark is the $O(gT^2/r)$ differential-fall/field-gradient term: it
  scales with the field strength (9× smaller at $r_1=60\,r_s$) and with $T$ — no additional phase term is
  needed. The packet width $\sigma$ is larger than the de Broglie wavelength at the final momentum and the
  grid resolves $k a\lesssim0.05$ at the largest $T$ ($m g T\,a/\hbar\approx0.05$).

**Task 1b — ground-state spectrum and the UV / core question.** Ground states are the lowest eigenvalues of
the symmetric tridiagonal Hamiltonian (Sturm bisection). Two discretizations of the same 3D G01
Fibonacci-shell graph are compared:
(i) the **physically consistent finite-volume operator** $T=\frac{\hbar^2}{2m}L_s/V_k$, the shell-graph
Laplacian divided by the cell volume $V_k=N_k h_k^3$ (symmetric in the cell-volume inner product; continuum
limit $-\frac{\hbar^2}{2m}\nabla^2$);
(ii) the **naive** operator $\frac{\hbar^2}{2m}L$ (the unweighted graph Laplacian on the geometrically graded
shell graph, whose kinetic scale at the innermost shell is $\propto r_0$);
and a 1D uniform chain (3-point Laplacian). Reference: the Coulomb ground state
$E_H=-m(GMm)^2/(2\hbar^2)$ (3D rows: $m=0.3162$, Bohr radius $a_B=1/(GMm^2)=20\,r_s$, $E_H=-3.9528\times10^{-3}$;
1D rows: $m=1$, $E_H=-0.125$).

| model | $r_{\rm core}$ | $r_{\rm inner}$ | $E_0$ | $E_0/E_H$ | $V(r_{\rm inner})$ |
|---|---|---|---|---|---|
| 3D finite-volume, singular | — | 1.0 | $-3.9388\times10^{-3}$ | 0.99645 | $-0.158$ |
| 3D finite-volume, singular | — | 0.3 | $-3.9692\times10^{-3}$ | 1.00413 | $-0.527$ |
| 3D finite-volume, singular | — | 0.1 | $-3.9722\times10^{-3}$ | 1.00490 | $-1.581$ |
| 3D finite-volume, singular | — | 0.03 | $-3.9726\times10^{-3}$ | 1.00499 | $-5.271$ |
| 3D finite-volume, singular | — | 0.01 | $-3.9726\times10^{-3}$ | 1.00499 | $-15.811$ |
| 3D finite-volume, G04 core | 40 | 0.8 | $-2.3263\times10^{-3}$ | 0.5885 | $-0.0059$ |
| 3D finite-volume, G04 core | 20 | 0.4 | $-3.0540\times10^{-3}$ | 0.7726 | $-0.0119$ |
| 3D finite-volume, G04 core | 10 | 0.2 | $-3.5705\times10^{-3}$ | 0.9033 | $-0.0237$ |
| 3D finite-volume, G04 core | 5 | 0.1 | $-3.8317\times10^{-3}$ | 0.9694 | $-0.0474$ |
| 3D finite-volume, G04 core | 2.5 | 0.05 | $-3.9305\times10^{-3}$ | 0.9943 | $-0.0949$ |
| 1D chain, singular | — | 1.0 | $-0.06105$ | 0.4884 | $-0.500$ |
| 1D chain, singular | — | 0.25 | $-0.09266$ | 0.7413 | $-2.000$ |
| 1D chain, singular | — | 0.05 | $-0.11502$ | 0.9201 | $-10.000$ |
| 1D chain, singular | — | 0.025 | $-0.11953$ | 0.9562 | $-20.000$ |
| 1D chain, G04 core | 2.0 | 0.005 | $-0.09600$ | 0.7680 | $-0.375$ |
| 1D chain, G04 core | 0.25 | 0.005 | $-0.12269$ | 0.9816 | $-3.000$ |
| **naive** Laplacian, singular | — | 1.0 | $+0.19723$ | $-49.9$ | $-0.158$ |
| naive Laplacian, singular | — | 0.3 | $-0.24881$ | 62.9 | $-0.527$ |
| naive Laplacian, singular | — | 0.1 | $-1.20670$ | 305 | $-1.581$ |
| naive Laplacian, singular | — | 0.03 | $-4.73259$ | 1197 | $-5.271$ |
| naive Laplacian, singular | — | 0.01 | $-15.0797$ | 3815 | $-15.811$ |
| naive Laplacian, G04 core $r_c=1$ | 1.0 | 0.1 | $-0.20157$ | 51 | $-0.237$ |
| naive Laplacian, G04 core $r_c=1$ | 1.0 | 0.01 | $-0.23417$ | 59.2 | $-0.237$ |
| naive Laplacian, G04 core $r_c=1$ | 1.0 | 0.003 | $-0.23630$ | 59.8 | $-0.237$ |

* **There is no UV divergence of the Coulomb ground state in the physically consistent discretization.**
  On the 3D finite-volume shell graph $E_0\to E_H=-m(GMm)^2/(2\hbar^2)$ as $r_0\to0$ (while $V(r_0)$ drops
  as $-1/r_0$ from $-0.16$ to $-15.8$): $E_0/E_H=0.9965\to1.00499$, stable to $10^{-5}$ between $r_0=0.03$
  and $0.01$. The discretization error is first order in $ds$: $E_0/E_H-1=1.0100,1.0050,1.0025,1.00125$ for
  $ds=0.02,0.01,0.005,0.0025$ (exactly $0.5\,ds$), extrapolating to $1.0000$.
* The **1D chain** agrees: $E_0/E_H\to1$ as $r_{\min}\to0$ ($0.488\to0.956$ for $r_{\min}=1\to0.025$) — the 1D
  half-line $-GMm/r$ problem is the s-wave hydrogen problem and has the same finite ground state; the
  eigenfunction spreads over the Bohr radius ($|E_0|\ll|V(r_{\min})|$: $0.12$ vs $20$ at $r_{\min}=0.025$).
* The **G04 core radius** shifts $E_0$ by $O(r_c/a_B)$ only: at $r_c=40,20,10,5,2.5\,r_s$
  (3D, $r_0=r_c/50$) $E_0/E_H=0.589,0.773,0.903,0.969,0.994$ → finite for every $r_c$ and → $E_H$ as
  $r_c\to0$; a $r_c=a_B$ core costs 23 % of the binding energy, $r_c=a_B/8$ costs 0.6 %.
* **The divergence appears only for the naive operator** $\frac{\hbar^2}{2m}L$ on the graded shell graph:
  because the geometric grading makes the kinetic scale of the innermost shell vanish as $\propto r_0$ while
  $V\sim-1/r_0$, $E_0\to V(r_0)=-GMm/r_0$: $+0.20$ ($r_0=1$) $\to-15.08$ ($r_0=0.01$, $V=-15.81$). This is a
  discretization artefact (the unweighted Laplacian on graded shells is not $-\nabla^2$). A fixed G04 core
  radius $r_c=1$ bounds the depth at $-3GMm/(2r_c)=-0.2372$ and makes this naive $E_0$ finite
  ($\to-0.2363$ as $r_0\to0$).
* **Refutation of the stated expectation** ("the regularized core prevents a quantum-mechanical UV
  divergence of the binding energy"): for the correct finite-volume operator the $-GMm/r$ ground state is
  finite in 1D and 3D (the $\hbar^2/2m$ kinetic term regularizes $1/r$) and the G04 core is not needed for
  finiteness; the core radius is what the *classical* flow requires (horizonless core, finite self-energy,
  $v<c$) and what bounds the potential depth against the *naive* graded-Laplacian divergence.

### G11_HorizonEntropyAndBackreaction

**Task 1 — area-law cut capacity and entanglement entropy on the G01 shell graph** ($r_h\in\{1,2,4,8\}\,r_s$).

The cut is the shell interface nearest $r_h$; the number of edges crossing it is $N_{\rm cut}=\text{InterfaceCount}$
and the cut capacity is the summed conductance $\sum G = c_{k+1/2} = N_{k+1/2} h_k$.

| lattice | $r_h$ | $N_{\rm cut}$ | $\sum G$ | $N_{\rm inside}$ | shells |
|---|---|---|---|---|---|
| G01 graded ($h_k\propto r_k$, $ds=0.01$) | 1 / 2 / 4 / 8 | 125666 (const) | 1262.96 / 2517.99 / 5070.61 / 10109.36 | $1.24\times10^{5}$ / $8.71\times10^{6}$ / $1.73\times10^{7}$ / $2.59\times10^{7}$ | 1 / 70 / 140 / 209 |
| uniform $h=0.05$ | 1 / 2 / 4 / 8 | 5026.5 / 20106.2 / 80424.8 / 321699.1 | 251.33 / 1005.31 / 4021.24 / 16084.95 | $3.35\times10^{4}$ / $2.68\times10^{5}$ / $2.14\times10^{6}$ / $1.72\times10^{7}$ | 20 / 40 / 80 / 160 |

log-log slopes: **G01 graded**: $N_{\rm cut}$ **0.0000** (constant: $N_k=4\pi/ds^2$ is scale-invariant),
$\sum G$ **1.0012** ($\propto r_h$), $N_{\rm inside}$ 2.41 (not a power law — logarithmic: $\approx
(4\pi/ds^2)(1+\ln(r_h/r_0)/ds)$, 1 → 70 → 139 → 208); **uniform**: $N_{\rm cut}$ **2.0000**, $\sum G$ **2.0000**,
$N_{\rm inside}$ **3.0003** — the area law (and $r_h^2$ capacity) holds for a fixed Planck-like spacing, the
volume law for the interior node count; the graded graph is *holographic* (conformal): its cut has the same
number of edges at every $r_h$.

**Discrete Gaussian-vacuum entanglement entropy across the cut.** A free scalar of mass $\mu$ on the shell
chain, Hamiltonian $H=\tfrac12\sum p_i^2+\tfrac12\sum c_{ij}(\varphi_i-\varphi_j)^2+\tfrac12\mu^2\sum V_i\varphi_i^2$,
symmetric operator $K=V^{-1/2}LV^{-1/2}+\mu^2$; ground-state correlators $Q=\tfrac12K^{-1/2}$,
$P=\tfrac12K^{1/2}$; region $A$ = the shells inside $r_h$; entropy from the symplectic eigenvalues of the
restricted covariance, $S=\sum_k[(\nu_k+\tfrac12)\ln(\nu_k+\tfrac12)-(\nu_k-\tfrac12)\ln(\nu_k-\tfrac12)]$,
$\nu_k^2=\operatorname{eig}(Q_A P_A)$ (computed with a dense cyclic-Jacobi eigensolver).

| lattice | $r_h$ | cut channels | $S_{\rm radial}$ | $N_{\rm cut}\,S_{\rm radial}$ |
|---|---|---|---|---|
| graded, $ds=0.025$, $\mu=1$ | 1 / 2 / 4 / 8 | 20108 (const) | 0.6119 / 0.5007 / 0.3880 / 0.2743 | 12304 / 10068 / 7802 / 5516 |
| uniform $h=0.1$, $\mu=1.5$ | 1 / 2 / 4 / 8 | 1256.6 / 5026.5 / 20106.2 / 80424.8 | 0.3121 / 0.3186 / 0.3189 / 0.3192 | 392 / 1602 / 6411 / 25670 |

* Uniform spacing: the per-channel (radial) entropy is **constant** ($S_{\rm radial}=0.319$, translation
  invariant ✓) and the capacity entropy $N_{\rm cut}S_{\rm radial}$ scales as $r_h^{2.01}$ — the **area law**.
* Graded G01 graph: the radial entropy falls with $r_h$ (the local cutoff $h\propto r_h$ grows, so the
  correlation length in lattice units shrinks) while the channel count stays constant: capacity entropy
  slope $-0.384$ — no area law.
* The area law of the entanglement entropy is therefore carried entirely by the **area-law cut capacity**
  $N_{\rm cut}\propto r_h^2$ (uniform lattice); the per-channel entropy is an $O(0.3)$ UV number. This is the
  standard "number of cut channels $\times$ entropy per channel" structure, now computed rather than assumed.

**Task 2 — semiclassical backreaction: 3D radial Schrödinger–Newton** (finite-volume shell grid:
$i\hbar\partial_t\psi=[-(\hbar^2/2m)\nabla^2+m\Phi]\psi$, $\nabla^2\Phi=4\pi Gm|\psi|^2$, $v^2=-2\Phi$;
the Poisson equation solved by the shell theorem, $P$ solved with the same radial finite-volume weights;
imaginary-time normalised gradient-flow SCF for the ground state; symmetric Strang splitting
$e^{-iV\Delta t/2}e^{-iT\Delta t}e^{-iV\Delta t/2}$ with Crank–Nicolson kinetic steps for the dynamics).

**Ground state (boson-star-like soliton), $\hbar=G=1$, $L=\hbar^2/(Gm^3)$:**

| $m$ | grid $a$ | $E$ | $\mu$ | $T$ | $V$ | $\vert2T+\tfrac12V\vert$ | $R_{90}$ | $R_{90}/L$ | $E/(G^2m^5)$ | $\Phi(0)$ | $\psi(0)$ |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 0.5 | 0.1 | $-0.00170468$ | $-0.0051340$ | 0.001725 | $-0.006859$ | $2.0\times10^{-5}$ | 54.25 | 6.781 | $-0.05455$ | $-0.01988$ | 0.00297 |
| 1.0 | 0.02 | $-0.05472513$ | $-0.1647166$ | 0.055266 | $-0.219983$ | $5.4\times10^{-4}$ | 6.77 | 6.770 | $-0.05473$ | $-0.31836$ | 0.06716 |
| 2.0 | 0.004 | $-1.76033816$ | $-5.305941$ | 1.785265 | $-7.091206$ | $2.5\times10^{-2}$ | 0.842 | 6.736 | $-0.05501$ | $-5.11756$ | 1.52940 |

* **Regular at $r=0$ with no hard core cutoff**: $\Phi(0)$ and $\psi(0)$ are finite (e.g. $m=1$:
  $\Phi(0)=-0.31836$, $\psi(0)=0.06716$); the finite-volume shell grid has no node at $r=0$ and the
  self-consistent potential is smooth.
* **Schrödinger–Newton scaling**: $R_{90}\propto L=\hbar^2/(Gm^3)$ (log-log slope **1.0016**),
  $|E|\propto m^{5.006}$ ($\propto G^2m^5/\hbar^2$), $-\mu\propto m^{5.007}$, $\Phi(0)\propto m^4$ (ratios
  $16.08$ and $0.0624$ for $m=2$ and $m=0.5$); the dimensionless ground-state energy is
  $E/(G^2m^5/\hbar^2)=-0.0547$ and $R_{90}/L=6.77$ for all three masses.
* The ground-state chemical potential $\mu(m=1)=-0.164717$ agrees with the known Schrödinger–Newton ground
  state ($\mu\approx-0.163$ in these units); the virial identity $2T+\tfrac12V=0$ holds to $5.4\times10^{-4}$
  (grid discretisation, $a=0.02$).

**Time evolution** (5 % radial breathing perturbation of the $m=1$ ground state; $\Delta t=0.01$, $T=40$):

| quantity | value |
|---|---|
| $\max\big|\|\psi\|^2-1\big|$ | $1.5\times10^{-13}$ |
| $\max|E-E_0|$ | $1.5\times10^{-6}$ (relative $2.8\times10^{-5}$) |
| same with $\Delta t/2$ | relative $1.4\times10^{-5}$ (halves with $\Delta t$: first-order, from the frozen-potential splitting) |
| $R_{90}$ range | $[6.51, 7.11]$ around the ground-state radius $6.77$ (bounded breathing oscillation, amplitude $\pm4\%$) |
| $\mu(t)$ | drifts $-0.159\to-0.169$ (the perturbation's instantaneous chemical potential; $\langle H\rangle$ itself conserved) |

The quantum probability density sources the Gflux Poisson/flow self-consistently; the energy functional
$E=\langle T\rangle+\tfrac12\langle V_{\rm self}\rangle$ (the factor $\tfrac12$ removes the self-interaction
double count) is conserved and the soliton is stable (bounded breathing) — the Jeans/soliton scale is the
analytical $R\propto\hbar^2/(Gm^3)$ confirmed numerically to $0.2\%$.

**What is and is not derived.** This is the *semiclassical* (Schrödinger–Newton) backreaction: the quantum
state is a given wavefunction, $\hbar$ and the Born rule are imported, and the gravitational potential is the
Gflux Poisson solution driven by $m|\psi|^2$ — no quantum gravity, no quantised metric, no derivation of
$\hbar$ or of the entropy from the flux primitives. The graph supplies the UV regulator (the cut capacity) and
the Poisson operator; the area law appears iff the shell spacing is fixed (Planck-like) rather than graded.

### G12_TimeDeficitGeometry

**Premise:** every lattice node starts with a unit proper-time rate $\alpha_0=1$; concentrated energy creates a
local **time deficit** $\delta\alpha(r)=1-\alpha(r)>0$ with $\alpha(r)=\sqrt{1-r_s/r}$ ($G=c=1$, $r_s=1$,
$GM=1/2$). The milestone measures what gravity follows from the clock rate alone, and where spatial stretching
is required. Metrics compared:
$$ds^2_{\rm time}=-\alpha^2dt^2+dr^2+r^2d\Omega^2, \qquad
ds^2_{\rm GR}=-\alpha^2dt^2+\frac{dr^2}{\alpha^2}+r^2d\Omega^2.$$

**Task 1a — radial free fall and the proper-time variational principle.** A slow test particle maximizes
$\int\alpha(r)\sqrt{1-v^2}\,dt$; its Euler–Lagrange equation is $\dot v=-(1-v^2)\alpha'/\alpha$, so at rest
$a=-\alpha'/\alpha=-GM/[r^2\alpha^2]$. The ratio $a/(-GM/r^2)=1/\alpha^2$ is independent of the field strength
at leading order and tends to 1 in the weak field. Extracting the acceleration directly by maximizing the
discretized proper-time action over the fixed-endpoint family $r(t)=r_0+\tfrac12c(t^2-\delta^2)$ (root of
$dS/dc=0$ by bisection) agrees with the Euler–Lagrange value to $1.3\times10^{-5}$ at $r=20\,r_s$ and
$<10^{-8}$ for $r\ge100\,r_s$.

| $r_0/r_s$ | $\alpha$ | $a_{\rm metric}$ | $a_{\rm Newton}$ | $a_{\rm metric}/a_{\rm Newton}$ | $\vert a/a_N-1\vert$ |
|---|---|---|---|---|---|
| 20 | 0.974679 | $-1.315789\times10^{-3}$ | $-1.250000\times10^{-3}$ | 1.052632 | $5.26\times10^{-2}$ |
| 50 | 0.989949 | $-2.040816\times10^{-4}$ | $-2.000000\times10^{-4}$ | 1.020408 | $2.04\times10^{-2}$ |
| 100 | 0.994987 | $-5.050505\times10^{-5}$ | $-5.000000\times10^{-5}$ | 1.010101 | $1.01\times10^{-2}$ |
| 1000 | 0.999500 | $-5.005005\times10^{-7}$ | $-5.000000\times10^{-7}$ | 1.001001 | $1.00\times10^{-3}$ |
| 10000 | 0.999950 | $-5.000500\times10^{-9}$ | $-5.000000\times10^{-9}$ | 1.000100 | $1.00\times10^{-4}$ |

**Task 1b — light bending (Fermat).** In the pure time-deficit metric the optical index is $n=1/\alpha$; the
null orbit equation is $u''+u=r_s/[2b^2(1-r_su)^2]$ (with $b$ the impact parameter), integrated by RK4 exactly
as the Schwarzschild tracer. The weak field gives **exactly $1\times$ the Newtonian (Soldner) deflection**
$r_s/b=2GM/(bc^2)$; full Schwarzschild gives $2r_s/b=4GM/(bc^2)$. The ratio time-deficit/Schwarzschild tends to
$\mathbf{1/2}$: the second factor of 2 is spatial curvature.

| $b/r_s$ | $\alpha_{\rm time}$ | $\alpha_{\rm GR}$ | $\alpha_{\rm Soldner}$ | time/Soldner | GR/Soldner | time/GR |
|---|---|---|---|---|---|---|
| 10 | 0.11937433 | 0.23613600 | 0.10000000 | 1.193743 | 2.361360 | 0.505532 |
| 20 | 0.05433278 | 0.10810408 | 0.05000000 | 1.086656 | 2.162082 | 0.502597 |
| 50 | 0.02065264 | 0.04122254 | 0.02000000 | 1.032632 | 2.061127 | 0.501004 |
| 100 | 0.01016006 | 0.02029997 | 0.01000000 | 1.016006 | 2.029997 | 0.500496 |
| 200 | 0.00503964 | 0.01007430 | 0.00500000 | 1.007928 | 2.014861 | 0.500247 |
| 1000 | 0.00100157 | 0.00200295 | 0.00100000 | 1.001574 | 2.002951 | **0.500049** |

**Task 1c — perihelion precession.** Timelike geodesics of both metrics use the *same* $\alpha(r)$ and the same
turning-point $(E,L)$ ($r_p=a(1-e)$, $r_a=a(1+e)$); the radial equation $\ddot r=\tfrac12F'(r)$ differs only by
the spatial factor $B=1$ vs $B=1/\alpha^2$. Pericentre passages are located by $dr/d\tau$ zero crossings, RK4
adaptive tolerance $10^{-10}$, 10 orbits, energy drift $\le2.7\times10^{-12}$. At $e=0.2$, $a=50\,r_s$:
$\Delta\phi_{\rm time}=0.13810989$, $\Delta\phi_{\rm GR}=0.20608458$ (the weak 1PN value
$6\pi GM/[a(1-e^2)]=3\pi r_s/[a(1-e^2)]=0.19634954$; exact GR is 4.96 % higher), so the **clock-rate deficit
alone accounts for $0.670161$ of the full Schwarzschild precession** — the PPN combination
$(2+2\gamma-\beta)/3$ with $\beta=\gamma=0$ gives $\mathbf{2/3}$; the remaining $\approx1/3$ ($0.329839$) comes
from spatial stretching. At $a=100$ the fraction is $0.6685$ (approaching $2/3$).

| model | $a/r_s$ | $e$ | $\Delta\phi$ | $\Delta\phi/\Delta\phi_{\rm weak}$ |
|---|---|---|---|---|
| time_deficit_flat | 20 | 0.2 | 0.37659371 | 0.767190 |
| schwarzschild_full | 20 | 0.2 | 0.55727594 | 1.135273 |
| time_deficit_flat | 50 | 0.2 | 0.13810989 | 0.703388 |
| schwarzschild_full | 50 | 0.2 | 0.20608458 | 1.049580 |
| time_deficit_flat | 100 | 0.2 | 0.06720200 | 0.684514 |
| schwarzschild_full | 100 | 0.2 | 0.10054282 | 1.024121 |

**Task 2 — time-budget quantum phase (COW + Ehrenfest).** On the uniform `QuantumChain1D` grid
($m=500$, $\sigma=0.25$, $a=0.005$, $\Delta t=0.005$ for COW; $\Delta t=0.01$ for Ehrenfest) two Gaussian
packets at $r_1$ and $r_1+\Delta h$ evolve under $H=-(\hbar^2/2m)\partial_r^2+m(\alpha(r)-1)$ (exact time
budget) or $H=-(\hbar^2/2m)\partial_r^2+m\Phi$, $\Phi=-GM/r$ (weak-field linear version). The recombined
overlap phase is compared with the COW benchmark $\Delta\phi=-mg\Delta hT/\hbar$.

* **Weak linear Hamiltonian** reproduces G10: max $|\text{ratio}-1|=1.860\times10^{-3}$ at $r_1=20\,r_s$,
  far field $1.041\times10^{-4}$ at $r_1=60\,r_s$, linear in $\Delta h$ ($4.87\times10^{-5}$) and $T$
  ($9.91\times10^{-4}$); overlaps $>0.998$.
* **Exact time-budget $\alpha(r)$** multiplies the phase by $1/\alpha(r_{\rm mid})$ (the force is
  $-m\alpha'=-mGM/(r^2\alpha)$): ratios $1.02777$ at $r_1=20$, $T=8$ and $1.00853$ at $r_1=60$, $T=8$;
  dividing by $\alpha_{\rm mid}$ leaves the same COW residual ($1.925\times10^{-3}$ max, $1.052\times10^{-4}$
  far field). The excess $1/\alpha-1\approx GM/(rc^2)$ is the nonlinear clock term, vanishing far away.
* **Ehrenfest:** exact and weak Hamiltonians both give norm drift $\le2.8\times10^{-14}$, energy drift
  $\le2\times10^{-15}$, $|\langle r\rangle-r_{\rm cl}|\le3.6\times10^{-5}$ (displacement $0.25$),
  $|\langle p\rangle-mv_{\rm cl}|\le3.1\times10^{-3}$, and $\dot{\langle p\rangle}/(-\langle V'\rangle)=0.9978$–$0.9979$.
  Acceleration/Newtonian $=1.000000$ (weak) and $1.025978=1/\alpha(20)$ (exact).

**Verdict — what time deficit alone gives, and what requires spatial stretching:**

| phenomenon | pure time deficit $\alpha(r)$ | full Schwarzschild | missing piece |
|---|---|---|---|
| Newtonian free fall $-\nabla\Phi$ | recovered ($a/a_N=1/\alpha^2\to1$; error $10^{-4}$ at $r=10^4r_s$) | same leading limit | — (spatial curvature enters only at $O(GM/r)$) |
| light deflection (weak field) | $1\times$ Soldner $=r_s/b$ | $2\times=2r_s/b$ | **the second factor of 2** (ratio time/GR $\to0.500049$): spatial curvature |
| perihelion precession ($a=50r_s$, $e=0.2$) | 67.0 % (67.5 % at $20r_s$, 66.8 % at $100r_s$) | 100 % | **$\approx1/3$ (binary 0.3298)**: spatial stretching ($g_{rr}=1/\alpha^2$) |
| COW phase / Ehrenfest (quantum) | recovered from $m(\alpha-1)$ (weak $0.2\%$; exact $1/\alpha$ factor) | same weak limit | — (everyday gravity is the clock deficit) |

### G13_GalaxyRotationAndClusters

**Task 1 — direct parsers for the external `../Data/` folder** (files never copied into Gflux; parsed in place,
with a compact deterministic synthetic spiral + LSB dwarf fallback when the folder is absent):

| file | parsed content |
|---|---|
| `SPARC_Lelli2016c.mrt` | **175 galaxies** (distance, inclination, $L[3.6]$, $R_{\rm eff}$, $SB_{\rm eff}$, $R_{\rm disk}$, $SB_{\rm disk}$, $M_{\rm HI}$, $R_{\rm HI}$, $V_{\rm flat}$, $e_{V_{\rm flat}}$, quality $Q$) |
| `MassModels_Lelli2016c.mrt` | **3391 rotation-curve points** across 175 galaxies ($R$, $V_{\rm obs}$, $e_{V_{\rm obs}}$, $V_{\rm gas}$, $V_{\rm disk}$, $V_{\rm bul}$) |
| `coma_v3344_ready.csv` | **689 Coma member galaxies** (RA, Dec, $z$, $v_{\rm rest}$) |
| `Coma_Cluster_Chandra_temperature_accept_main.tab` | **241 clusters** (name, $z$, $T_X$, $L_{\rm bol}$, $L_{\rm rad}$) |
| `Coma_Cluster_Chandra_temperature_all_profiles.dat` | **242 clusters, 11164 radial profile rows** ($R_{\rm in}, R_{\rm out}, n_e, T_X, M_{\rm grav}$) |

**Coma itself is not in the ACCEPT Chandra cluster table/profiles** ($\text{ComaInChandra}=0$); the cluster check
therefore uses the parsed member catalog plus the clean hydrostatic benchmark below.

**Task 2 — field laws on the real SPARC sample.** Baryonic velocity
$v_{\rm bar}^2=|V_{\rm gas}|V_{\rm gas}+\Upsilon_d|V_{\rm disk}|V_{\rm disk}+\Upsilon_b|V_{\rm bul}|V_{\rm bul}$
with $\Upsilon_d=0.5$, $\Upsilon_b=0.7$ at $3.6\,\mu$m; zero free parameters; $\chi^2/\text{dof}$ uses
$V_{\rm pred}=\sqrt{r\,a}$ and the observed $(V_{\rm obs},e_{V_{\rm obs}})$ (171 galaxies with $\ge5$ valid points;
two inner UGC01281 points have negative $v_{\rm bar}^2$ and are clamped at 0).

| model | median $\chi^2/\text{dof}$ | mean $\chi^2/\text{dof}$ |
|---|---|---|
| pure baryonic Newtonian / G12 time-deficit | **85.65** | **379.47** |
| Gflux cosmic IR floor $a_0=1.2\times10^{-10}$ m/s² | **11.35** | **37.50** |
| Verlinde-style apparent DM ($M_D=\sqrt{cH_0 r^2M_{\rm bar}/6G}$, $a_D=\sqrt{a_Na_{0V}}$, $a_{0V}=cH_0/6=1.133\times10^{-10}$) | **15.57** | **58.94** |

* **Outer velocity deficit:** the outermost two points of each galaxy give
  $V_{\rm obs}/V_{\rm bar}$ median **2.0217** (mean 2.0723, $n=171$) — a factor $\sim2$ missing in the outer regions.
* **Representative galaxies** (high-SB spiral vs LSB dwarf):

| galaxy | $N$ | $\chi^2/\text{dof}$ Newton | $\chi^2/\text{dof}$ MOND | $\chi^2/\text{dof}$ Verlinde | outer $V_{\rm obs}/V_{\rm bar}$ |
|---|---|---|---|---|---|
| NGC3198 (spiral, $SB_{\rm eff}=179$) | 43 | 759.1 | 14.18 | 52.50 | 2.284 |
| NGC2403 (spiral, $SB_{\rm eff}=341$) | 73 | 4374.2 | 69.56 | 19.37 | 2.608 |
| DDO154 (LSB dwarf, $SB_{\rm eff}=20$) | 12 | 5866.3 | 90.34 | 155.64 | 2.800 |
| UGC01281 (LSB dwarf, $SB_{\rm eff}=14$) | 25 | 24.4 | 0.37 | 0.53 | 2.377 |

* **BTFR** on the actual SPARC flat-velocity sample ($V_{\rm flat}>0$, $L[3.6]>0$, $M_{\rm HI}\ge0$, $Q\le1$,
$M_{\rm bar}=0.5L[3.6]+1.33M_{\rm HI}$): $n=87$, log–log slope **3.5578**, intercept $-6.4143$,
scatter 0.2287 dex — close to the $M_{\rm bar}\propto V_{\rm flat}^4$ law (scatter/systematics and the fixed
$M/L$ shift it below 4); the built-in synthetic sweep $M_{\rm bar}=V_{\rm flat}^4/(G a_0)$ gives slope **4.000000**.

**Solar-system safety check** (exact deviations from Newtonian at 1 AU and 30 AU):

| orbit | $a_N$ [m/s²] | MOND $\Delta a$ abs | MOND rel | Verlinde $\Delta a$ abs | Verlinde rel | G12 time-deficit rel |
|---|---|---|---|---|---|---|
| Earth 1 AU | $5.9303\times10^{-3}$ | $1.200\times10^{-10}$ | **$2.024\times10^{-8}$** | $8.199\times10^{-7}$ | **$1.383\times10^{-4}$** | $1.974\times10^{-8}$ |
| Neptune 30 AU | $6.5892\times10^{-6}$ | $1.200\times10^{-10}$ | **$1.821\times10^{-5}$** | $2.733\times10^{-8}$ | **$4.148\times10^{-3}$** | $6.581\times10^{-10}$ |

* **Result of the stated $<10^{-8}$ requirement:** the MOND-like floor has an additive deflection
$a-a_N\simeq a_0=1.2\times10^{-10}$ m/s² (absolute $<10^{-8}$ ✓) but its **relative** deviation is
$2.02\times10^{-8}$ at Earth and $1.82\times10^{-5}$ at Neptune — **not $<10^{-8}$** (it exceeds the target at
both orbits; Neptune is $1.8\times10^{-5}$). The Verlinde-style profile ($\Delta a=\sqrt{a_Na_{0V}}$) is far less
safe: relative $1.38\times10^{-4}$ at 1 AU and $4.15\times10^{-3}$ at 30 AU. G12 time deficit is $1.97\times10^{-8}$ at
1 AU and $6.58\times10^{-10}$ at 30 AU. The literal $<10^{-8}$ relative solar-system criterion is therefore
**not satisfied** by either IR extension (or by G12 at 1 AU); only the MOND absolute correction is below $10^{-8}$
m/s². Screening / external-field suppression or a sharper interpolation would be required.

**Task 3 — Coma Cluster mass discrepancy.** From `coma_v3344_ready.csv`: **689 members**, mean $z=0.02325$,
line-of-sight velocity dispersion $\sigma_{\rm los}=946.70$ km/s, projected 90th-percentile radius
$R_{90}=2.023$ Mpc (angular median center, $cz/H_0$ distance). Hydrostatic baryonic benchmark
$M_{\rm bar}=1.5\times10^{14}M_\odot$, $R=1$ Mpc:
$a_N=GM_{\rm bar}/R^2=2.0908\times10^{-11}$ m/s², $a_{\rm MOND}=2.9473\,a_N$; member kinematics give
$M_{\rm dyn}=3R\sigma_{\rm los}^2/G$.

| aperture | $M_{\rm dyn}$ [$10^{14}M_\odot$] | $M_{\rm pred}/M_{\rm obs}$ Newtonian | missing factor | $M_{\rm pred}/M_{\rm obs}$ MOND | missing factor |
|---|---|---|---|---|---|
| $R=1$ Mpc benchmark | 6.251 | **0.2400** | $\times4.168$ | **0.7072** | $\times1.414$ |
| $R=R_{90}=2.023$ Mpc | 12.65 | **0.1186** | $\times8.433$ | **0.3495** | $\times2.861$ |

* A single universal $a_0=1.2\times10^{-10}$ m/s² **does not close the Coma Cluster gap**: at $R=1$ Mpc MOND
still misses a factor 1.41 of the dynamical mass, and at the recovered member extent $R_{90}\approx2.0$ Mpc it
misses a factor **2.86** — the well-known factor ~2–3 cluster missing-mass residual. Pure baryonic Newtonian/G12
misses a factor 4.2–8.4.

### G14_CosmologyNoExpansion

**Task 1 — direct parser for `../Data/Pantheon+SH0ES.dat`** (in place, not copied): **1701 SNe Ia** (1543 unique
CIDs), $z_{\rm HD}\in[0.00122,2.26137]$, **210 SNe with $z>0.5$**, median $\sigma_\mu=0.2190$ mag;
$\mu_{\rm obs}=\text{MU\_SH0ES}$, $\sigma_\mu=\text{MU\_SH0ES\_ERR\_DIAG}$ (equivalently $m_{b,\rm corr}$ with the
SH0ES calibration offset). A deterministic 50-SN synthetic flat-$\Lambda$CDM fallback keeps `dotnet test`
self-contained. Fits use the diagonal uncertainties (no full covariance) and $H_0$ is fitted analytically for
each distance shape (constant $M_B$ / calibration absorbed).

**Task 2 — four model fits** ($N=1701$):

| model | $k$ | $H_0$ [km/s/Mpc] | $\Omega_m$ | $\beta$ | $\chi^2$ | dof | $\chi^2/$dof | RMS | RMS $z>0.5$ | mean res $z>0.5$ | AIC | BIC |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| flat $\Lambda$CDM | 2 | 72.974 | 0.3508 | — | 745.400 | 1699 | **0.4387** | 0.1723 | **0.1563** | −0.0088 | 749.40 | 760.28 |
| simple tired light | 1 | 64.405 | — | — | 2580.331 | 1700 | **1.5178** | 0.2985 | **0.5099** | +0.4556 | 2582.33 | 2587.77 |
| static + global clock drift | 1 | 70.587 | — | — | 839.294 | 1700 | **0.4937** | 0.1799 | **0.1744** | +0.0760 | 841.29 | 846.73 |
| Gflux IR optical field | 2 | 72.720 | — | **0.1930** | 745.909 | 1699 | **0.4390** | 0.1726 | **0.1577** | −0.0238 | 749.91 | 760.79 |

Models:
1. **flat $\Lambda$CDM:** $d_L=(1+z)(c/H_0)\int_0^z dz'/\sqrt{\Omega_m(1+z')^3+1-\Omega_m}$.
2. **simple tired light:** $d_L=(c/H_0)\ln(1+z)\sqrt{1+z}$ (static Euclidean, **no** $(1+z)$ time dilation).
3. **static space + global clock-rate drift:** $1+z=\alpha_{\rm now}/\alpha(t_{\rm emit})$,
   $d_L=(c/H_0)\ln(1+z)(1+z)$.
4. **Gflux overlapping energy-profile / optical-field response:**
   $d_L=(c/H_0)\ln(1+z)(1+z)F(z)$ with saturating optical/time-budget dimming
   $F(z)=1+\beta z/(1+z)$ (linear at low $z$, saturating to $1+\beta$).

* The Gflux IR field fits the Hubble diagram essentially identically to flat $\Lambda$CDM:
  $\Delta\chi^2=745.909-745.400=0.51$ for the same $k=2$, $\Delta$AIC $=0.51$, high-$z$ RMS 0.1577 vs 0.1563.
* Pure global clock drift is worse by $\Delta\chi^2=93.9$ (and has worse high-$z$ bias +0.076 mag);
  simple tired light is catastrophically worse ($\Delta\chi^2=1834.9$, high-$z$ RMS 0.510, mean residual +0.456 mag).
* The high-$z$ ($z>0.5$, $n=210$) residuals: $\Lambda$CDM RMS 0.1563 / max 0.5165; IR field RMS 0.1577 /
  max 0.4944; clock drift RMS 0.1744 / max 0.6136; tired light RMS 0.5099 / max 1.1964.

**Task 3 — verdict table on the three classic tests of cosmic expansion:**

| model | Hubble diagram $\mu(z)$ (this fit) | SN Ia time dilation $\Delta t_{\rm obs}=(1+z)\Delta t_{\rm emit}$ | Tolman surface brightness $I(z)$ |
|---|---|---|---|
| flat $\Lambda$CDM | **fits** ($\chi^2/$dof 0.439; RMS$_{z>0.5}$ 0.156) | **predicts** $(1+z)$ | **predicts** $(1+z)^{-4}$ ($d_A=d_c/(1+z)$) |
| simple tired light | **fails** ($\chi^2/$dof 1.518; RMS$_{z>0.5}$ 0.510) | **fails**: predicts no dilation | **fails**: predicts $(1+z)^{-1}$ |
| static + global clock drift | **poor/fails** ($\Delta\chi^2=+93.9$ vs $\Lambda$CDM; RMS$_{z>0.5}$ 0.174) | **preserves** $(1+z)$ by construction | **fails Tolman**: static $d_A=d_c$ gives $(1+z)^{-2}$, not $(1+z)^{-4}$ |
| Gflux IR optical field | **fits as well as $\Lambda$CDM** ($\Delta\chi^2=+0.51$; RMS$_{z>0.5}$ 0.158) | **preserves** $(1+z)$ (inherits clock drift) | **fails Tolman**: static $d_A=d_c$ gives $(1+z)^{-2}/F(z)^2$, not $(1+z)^{-4}$ |

**Verdict.** A decaying overlapping energy-profile optical field with one extra saturation parameter
($\beta=0.193$) reproduces the Pantheon+ Hubble diagram as well as flat $\Lambda$CDM ($\Delta\chi^2=0.5$ on
1701 SNe) and far better than pure tired light ($\Delta\chi^2=+1835$) or pure global clock drift
($\Delta\chi^2=+94$). **But** fitting $\mu(z)$ alone does not establish the physical mechanism: all static-space
models leave the angular-diameter distance Euclidean ($d_A=d_c$), so their Tolman surface-brightness scaling is
$(1+z)^{-2}$ (plus field dimming $F^{-2}$ for the IR field) rather than the observed $(1+z)^{-4}$; simple tired
light additionally fails the SN light-curve time-dilation test. Within the three-test table only expanding
flat $\Lambda$CDM passes all three; the Gflux IR field is a viable Hubble-diagram *parameterization* that tracks
$\Lambda$CDM, not a derivation of expansion or a Tolman-consistent static cosmology.

### G15_ExpandingTimeDeficit

**Hybrid hypothesis:** accept spatial expansion $a(t)=1/(1+z_{\rm exp})$ (so $d_A=d_c/(1+z)$ and the Tolman
$(1+z)^{-4}$ law are preserved), remove $\Lambda$, and attribute the apparent late-time acceleration to a
cumulative Gflux time-deficit / energy-profile field modifying the apparent luminosity-distance/clock
response by $F(z)=1+\gamma z/(1+z)$. Same 1701 Pantheon+SH0ES SNe Ia (diagonal uncertainties; 1543 unique
CIDs; 210 at $z>0.5$; synthetic 50-SN fallback), $H_0$ fitted analytically per distance shape.

| model | $k$ | $H_0$ | $\Omega_m$ | $\gamma$ | $\chi^2$ | dof | $\chi^2/$dof | RMS | RMS $z>0.5$ | mean res $z>0.5$ | AIC | BIC | age [Gyr] | Tolman factor $z=1$ |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| flat $\Lambda$CDM | 2 | 72.974 | 0.3508 | — | 745.400 | 1699 | 0.4387 | 0.1723 | 0.1563 | −0.0088 | 749.40 | 760.28 | **12.358** | 1.000 |
| matter-only EdS | 1 | 67.466 | 1 | — | 1413.518 | 1700 | 0.8315 | 0.2251 | 0.3161 | +0.2603 | 1415.52 | 1420.96 | **9.662** | 1.000 |
| hybrid EdS + Gflux | 2 | 73.158 | 1 | **+0.5468** | 746.605 | 1699 | 0.4394 | 0.1724 | 0.1567 | −0.0002 | 750.61 | 761.48 | **8.910** | 0.617 |
| hybrid $\Lambda$CDM + $\gamma$ | 3 | 72.832 | 0.2531 | **−0.1051** | 745.062 | 1698 | 0.4388 | 0.1723 | 0.1561 | −0.0143 | 751.06 | 767.38 | **13.565** | 1.114 |

Models:
1. **flat $\Lambda$CDM:** $d_L=(1+z)(c/H_0)\int_0^z dz'/\sqrt{\Omega_m(1+z')^3+1-\Omega_m}$.
2. **matter-only EdS:** $d_c=2(c/H_0)(1-1/\sqrt{1+z})$, $d_L=d_c(1+z)$.
3. **hybrid EdS + Gflux time-deficit:** $d_L=d_c(1+z)[1+\gamma z/(1+z)]$,
   $\gamma=+0.5468$ (positive = extra dimming); removing $\Lambda$ costs $\Delta\chi^2=+668.12$ (EdS vs
   $\Lambda$CDM); the time-deficit term recovers $\Delta\chi^2=-666.91$, leaving hybrid EdS at
   $\chi^2=746.605$, only $+1.205$ above $\Lambda$CDM for the same $k=2$ (AIC $+1.205$, BIC $+1.205$).
4. **hybrid $\Lambda$CDM + residual $\gamma$:** $\gamma=-0.1051$; $\Delta\chi^2=-0.338$ relative to
   $\Lambda$CDM, not significant — AIC **$+1.662$** and BIC **$+7.101$** penalize it as redundant with
   $\Omega_\Lambda$ (and $\Omega_m$ shifts $0.351\to0.253$).

**Task 2 — consistency matrix:**

| model | $\mu(z)$ (this fit) | SN time dilation $(1+z)$ | Tolman $I\propto(1+z)^{-4}$ | $t_0$ [Gyr] |
|---|---|---|---|---|
| flat $\Lambda$CDM | fits ($\chi^2/$dof 0.4387) | ✓ | ✓ exact | 12.358 |
| matter-only EdS | fails ($\chi^2/$dof 0.8315; high-$z$ RMS 0.316; mean bias +0.260) | ✓ | ✓ exact | **9.662** |
| hybrid EdS + Gflux | fits as well as $\Lambda$CDM ($\Delta\chi^2=+1.205$; high-$z$ RMS 0.157) | ✓ | **mild deviation**: $I/(1+z)^{-4}=F^{-2}=0.617$ at $z=1$, $0.537$ at $z=2$ (extra dimming) | 8.910 (matter-only geometry; clock drift not altering integrated time) |
| hybrid $\Lambda$CDM + $\gamma$ | fits ($\Delta\chi^2=-0.338$, penalized by AIC/BIC) | ✓ | **mild deviation**: $F^{-2}=1.114$ at $z=1$, $1.156$ at $z=2$ (11–16 % brighter) | 13.565 |

* **Universe age:** matter-only EdS gives $t_0=2/(3H_0)=9.662$ Gyr at its best-fit $H_0=67.47$, versus
  $\Lambda$CDM $t_0=12.358$ Gyr at $H_0=72.97$, $\Omega_m=0.351$ (13.57 Gyr for the $\Omega_m=0.253$ hybrid);
  the hybrid EdS geometry gives 8.910 Gyr at $H_0=73.16$. This is the classic EdS age problem ($\sim9$ Gyr
  vs $\sim12$–$13.5$ Gyr); unless the Gflux clock-rate drift also alters integrated cosmic time (not modeled
  in the geometric age integral), the hybrid EdS + time-deficit model is in tension with the oldest stars.
* **Tolman verdict:** expanding geometry keeps the exact $(1+z)^{-4}$ law for $\gamma=0$; a nonzero
  $\gamma$ multiplies it by $F(z)^{-2}$ — for hybrid EdS $\gamma=+0.547$ that is a 38 % (46 %) deviation at
  $z=1$ ($z=2$), for hybrid $\Lambda$CDM $\gamma=-0.105$ a 12 % (16 %) deviation. Thus the hybrid fit to
  $\mu(z)$ only works by introducing a mild Tolman deviation; only pure expanding $\Lambda$CDM/EdS keep
  Tolman exactly, and among the fits with $\gamma$ the time-deficit parameter is either significant (EdS,
  but with an age problem and 38–46 % Tolman deviation) or statistically redundant ($\Lambda$CDM, AIC/BIC
  penalized).

### G17_OpticalMediumMetric

**One scalar field as an effective optical medium** in isotropic Schwarzschild coordinates ($r_s=2M=1$):
$$n_{\rm iso}(r)=\frac{(1+r_s/(4r))^3}{1-r_s/(4r)}\approx1+\frac{r_s}{r}=1+\frac{2GM}{rc^2},$$
which modifies both the clock rate and the spatial step length of the same field without invoking curved empty
space. Fermat's principle for a static isotropic medium ($h_{ij}=n^2\delta_{ij}$) gives the optical orbit
equation $u''+u=-n r^2 n'(r)/b^2$, $r=1/u$, integrated by RK4 exactly as in the Schwarzschild tracer. Fields
compared: (1) G12 pure time deficit $n_{\rm time}=1/\sqrt{1-r_s/r}\approx1+r_s/(2r)$; (2) exact isotropic
$n_{\rm iso}$; (3) saturated finite-capacity medium
$n_{\rm sat}(r;r_0)=(1+x)^3/[\sqrt{(1-x)^2+(r_0x)^2}(1+(r_0x)^2)]$, $x=r_s/(4r)$, with
$r_0\in\{0.01,0.1,0.5\}\,r_s$ — smooth, finite at $r=0$ with $n(0)=1/[r_0^2\sqrt{1+r_0^2}]$, and preserving the
linear weak-field coefficient $n=1+r_s/r+O(r_s^2/r^2)$.

**Task 1a — light deflection (Fermat):**

| $b/r_s$ | $n_{\rm time}$ | $n_{\rm iso}$ | sat $r_0=0.01$ | sat $r_0=0.1$ | sat $r_0=0.5$ | exact GR | Soldner | iso/Soldner | time/Soldner | time/iso |
|---|---|---|---|---|---|---|---|---|---|---|
| 1000 | 0.001001574 | **0.002002951** | 0.002002951 | 0.002002948 | 0.002002877 | 0.002002951 | 0.001000000 | **2.00295** | 1.001574 | 0.500049 |
| 100 | 0.010160057 | **0.020299967** | 0.020299964 | 0.020299660 | 0.020292297 | 0.020299966 | 0.010000000 | **2.029997** | 1.016006 | 0.500496 |
| 10 | 0.119374328 | **0.236136005** | 0.236135539 | 0.236089431 | 0.234972969 | 0.236135995 | 0.100000000 | **2.361360** | 1.193743 | 0.505532 |

$n_{\rm iso}$ reproduces the exact GR deflection to $<10^{-6}$ at all three impact parameters — **closing the
factor-2 gap of G12** (time-deficit/Soldner $\to1$, isotropic/Soldner $\to2$, time/iso $\to0.500$). The
saturated core changes the exterior deflection by $<10^{-5}$ ($r_0=0.01$), $<2\times10^{-4}$ ($r_0=0.1$) and
$<0.5\%$ ($r_0=0.5$ at $b=10$). Weak-field slope $(n-1)/(r_s/r)$ at $r=1000\,r_s$: iso 1.000438, time-deficit
0.500375 (the excess is the known $O(r_s^2/r^2)$ term).

**Task 1b — Shapiro delay** (one-way optical excess and round trip $2\times$, $R_1=R_2=10^5\,r_s$; GR
one-way formula $r_s\ln(4R_1R_2/b^2)$, task round-trip formula $2r_s\ln$):

| $b/r_s$ | field | one-way [$r_s$] | round-trip [$r_s$] | GR one-way | GR round-trip | round-trip/GR | residual |
|---|---|---|---|---|---|---|---|
| 1000 | time deficit | 5.2994636 | 10.5989272 | 10.5966347 | 21.1932695 | **0.500108** | $-49.99\%$ |
| 1000 | isotropic | 10.5979507 | 21.1959014 | 10.5966347 | 21.1932695 | **1.000124** | $1.24\times10^{-4}$ |
| 1000 | sat $r_0=0.01$ / 0.1 / 0.5 | 10.5979506 / 10.5979477 / 10.5978775 | 21.1959013 / 21.1958955 / 21.1957549 | 10.5966347 | 21.1932695 | 1.000124 / 1.000124 / 1.000117 | $1.24/1.24/1.17\times10^{-4}$ |
| 100 | time deficit | 7.6127386 | 15.2254772 | 15.2018049 | 30.4036098 | **0.500779** | $-49.92\%$ |
| 100 | isotropic | 15.2155652 | 30.4311304 | 15.2018049 | 30.4036098 | **1.000905** | $9.05\times10^{-4}$ |
| 100 | sat $r_0=0.01$ / 0.1 / 0.5 | 15.2155649 / 15.2155355 / 15.2148239 | 30.4311298 / 30.4310711 / 30.4296477 | 15.2018049 | 30.4036098 | 1.000905 / 1.000903 / 1.000856 | $9.05/9.03/8.56\times10^{-4}$ |

The isotropic medium matches the exact GR logarithmic Shapiro formula to $1.2\times10^{-4}$ ($b=1000$) and
$9.1\times10^{-4}$ ($b=100$); time-deficit alone gives exactly half; saturated cores are indistinguishable at
$b\ge100\,r_s$.

**Task 1c — photon sphere and critical impact parameter** (extremum $\min_r r\,n(r)$, $b_{\rm crit}=r\,n(r)$):

| field | $r_0/r_s$ | $r_{\rm ph}/r_s$ | $b_{\rm crit}/r_s$ | shift from GR | relative shift | $n(0)$ |
|---|---|---|---|---|---|---|
| isotropic exact | 0 | **0.9330127** | **2.5980762** | 0 | 0 | — (pole at $r_s/4$) |
| time-deficit G12 | 0 | 1.5000000 | 2.5980762 | 0 | 0 | $\infty$ |
| sat $r_0=0.01$ | 0.01 | 0.9329822 | 2.5980402 | $-3.61\times10^{-5}$ | $-1.39\times10^{-5}$ | $1.000\times10^{4}$ |
| sat $r_0=0.1$ | 0.1 | 0.9299533 | 2.5944609 | $-3.62\times10^{-3}$ | $-1.39\times10^{-3}$ | $9.95\times10^{1}$ |
| sat $r_0=0.5$ | 0.5 | 0.8472247 | 2.5008512 | $-9.72\times10^{-2}$ | $-3.74\times10^{-2}$ | $3.578$ |

$n_{\rm iso}$ gives the exact isotropic photon sphere $0.933013\,r_s$ and $b_{\rm crit}=3\sqrt3/2=2.598076\,r_s$;
time-deficit also has $b_{\rm crit}=2.598076\,r_s$ but at $r_{\rm ph}=1.5\,r_s$ in its different radial
coordinate. The finite-capacity regulator lowers $b_{\rm crit}$ monotonically: negligible ($-1.4\times10^{-5}$)
for $r_0=0.01\,r_s$, $-0.14\%$ for $r_0=0.1\,r_s$ and a measurable $-3.74\%$ for $r_0=0.5\,r_s$.

**Verdict.** A single scalar density field encoded as the isotropic optical index $n_{\rm iso}(r)$ reproduces
*all* of the GR light sector — the full $2\times$ Soldner deflection, the logarithmic Shapiro delay, the
$0.933\,r_s$ isotropic photon sphere and $b_{\rm crit}=2.598\,r_s$ — closing the G12 factor-2 gap. The
saturated finite-capacity core keeps the weak-field coefficient intact and only shifts $b_{\rm crit}$ once the
core radius approaches the photon sphere. What is still missing is a derivation of this scalar $n(r)$ from the
Gflux graph conductances (G27 derives the weak-field $k=2$ slope from a conductance graph, but only with a
free edge-conductance exponent $q=2$; the exact functional form remains an input): G17 tests the optical-medium
*interpretation* of a scalar field, not its microscopic origin.

### G18_BulletClusterLensing

**2D projected Bullet Cluster (1E 0657-558) toy model** (no external data; exact analytic projected Plummer
lenses $\Sigma(R)=Ma^2/[\pi(R^2+a^2)^2]$, $\alpha_i(R)=MR/[\pi\Sigma_{\rm crit}(R^2+a^2)]$):
- main cluster: X-ray gas $1.2\times10^{14}M_\odot$ at $x=-200$ kpc ($a=150$ kpc), collisionless galaxies
  $2.0\times10^{13}M_\odot$ at $x=-400$ kpc ($a=120$ kpc);
- bullet: gas $6.0\times10^{13}M_\odot$ at $x=+150$ kpc ($a=100$ kpc), galaxies $1.0\times10^{13}M_\odot$ at
  $x=+350$ kpc ($a=90$ kpc);
- fiducial $\Sigma_{\rm crit}=2.5\times10^9M_\odot/\mathrm{kpc}^2$ (peak positions and mass ratios independent
  of it); aperture $R=500$ kpc centred on the galaxy peaks.

Models: (1) baryonic Newtonian/GR ($\kappa=\kappa_{\rm bar}$); (2) Gflux IR/MOND-like boost
$\alpha_{\rm eff}=\mu^{-1}(a_N)\alpha_{\rm bar}$ with
$\mu^{-1}=\tfrac12+\sqrt{\tfrac14+a_0/a_N}$, $a_0=1.2\times10^{-10}$ m/s² and
$\kappa_{\rm eff}=\tfrac12\nabla\cdot\alpha_{\rm eff}$; (3) CDM reference adding collisionless Plummer DM halos
at the galaxy peaks with $M_{\rm DM}=5M_{\rm bar}$ per subcluster (main $7.0\times10^{14}M_\odot$,
bullet $3.5\times10^{14}M_\odot$, cores 120/90 kpc).

| model | $x_{\rm peak,L}$ | $x_{\rm peak,R}$ | offset from gas L/R | offset from galaxies L/R | $\kappa_{\rm peak,L/R}$ | $\kappa_{\rm peak}/\kappa_{\rm bar}$ L/R | $M_{\rm lens}/M_{\rm bar}$ L/R |
|---|---|---|---|---|---|---|---|
| baryonic Newtonian/GR | $-201.16$ | $149.71$ | $-1.16 / -0.29$ | $198.84 / -200.29$ | 0.696 / 0.785 | 1.000 / 1.000 | **1.000 / 1.000** |
| Gflux IR/MOND boost | $-198.00$ | $148.00$ | $+2.00 / -2.00$ | $202.00 / -202.00$ | 1.235 / 1.534 | 1.775 / 1.954 | **1.770 / 1.972** |
| CDM reference | $-399.35$ | $349.81$ | $-199.35 / +199.81$ | $+0.65 / -0.19$ | 6.457 / 5.697 | 9.277 / 7.256 | **5.773 / 4.594** |

**Verdict.** The non-linear local IR boost increases the peak convergence by a factor 1.77–1.95 and the total
lensing-to-baryonic mass ratio to 1.77–1.97 inside the $R=500$ kpc apertures, but it shifts the lensing peaks
only $\sim2$ kpc (inward/away from the galaxies) — the peaks remain **trapped on the X-ray gas** at
$-198/+148$ kpc, $\sim202$ kpc from the collisionless galaxy peaks. No local modification of the baryonic field
can move the lensing potential to the galaxies. The CDM reference aligns the peaks with the galaxies to
$<1$ kpc ($-399.35/+349.81$) and reproduces the $\sim200$ kpc gas–lens offset with $M_{\rm lens}/M_{\rm bar}
\approx4.6$–$5.8$. The Bullet Cluster therefore requires a collisionless mass component spatially offset from
the shock-heated gas, as in the standard CDM interpretation.

### G19_BAOSoundHorizon

**Self-contained representative BAO table** (15 measurements, $z=0.15$–$2.33$, SDSS-MGS/BOSS-DR12/eBOSS-era
representative values, standard $r_d=147.09$ Mpc): $D_V/r_d=4.47\pm0.17$ at $z=0.15$; $D_M/r_d,D_H/r_d$ pairs at
$z=0.38$ ($10.27\pm0.15$, $24.89\pm0.54$), $0.51$ ($13.38\pm0.18$, $22.43\pm0.44$), $0.61$ ($15.45\pm0.20$,
$20.66\pm0.41$), $0.70$ ($17.86\pm0.33$, $19.33\pm0.53$), $0.85$ ($21.00\pm0.60$, $17.50\pm0.60$), $1.48$
($30.69\pm0.80$, $13.26\pm0.55$), $2.33$ ($37.60\pm1.10$, $8.93\pm0.28$). Parameters from the G15/G14
Pantheon+ fits are kept fixed; $r_d$ is either fixed to 147.09 Mpc or fitted as a free ruler scale
($D_V=[zD_M^2D_H]^{1/3}$).

| model | $\chi^2$ fixed $r_d$ (dof 15) | $\chi^2/$dof | free $r_d$ [Mpc] | $\chi^2$ free (dof 14) | $\chi^2/$dof | $F_{\rm AP}(0.5)$ | $F_{\rm AP}(1.5)$ | $F_{\rm AP}(2.3)$ | rel. AP error (0.5/1.5/2.3) vs $\Lambda$CDM |
|---|---|---|---|---|---|---|---|---|---|
| flat $\Lambda$CDM | 272.25 | 18.15 | 134.50 | **18.12** | **1.294** | 0.5869 | 2.4329 | 4.5470 | 0 / 0 / 0 |
| matter-only EdS | 1837.69 | 122.51 | 116.25 | **325.85** | **23.275** | 0.6742 | 2.9057 | 5.3895 | $+14.9\% / +19.4\% / +18.5\%$ |
| hybrid EdS + Gflux (G15 $\gamma=+0.5468$) | 2854.32 | 190.29 | 107.20 | **325.85** | **23.275** | 0.6742 | 2.9057 | 5.3895 | $+14.9\% / +19.4\% / +18.5\%$ |
| hybrid EdS + Gflux, $D_H\to D_H F(z)$ | 1957.44 | 130.50 | 113.03 | **101.75** | **7.268** | 0.5703 | 2.1879 | 3.9022 | $-2.8\% / -10.1\% / -14.2\%$ |
| static Gflux IR field (G14) | 745.50 | 49.70 | 125.98 | **31.22** | **2.230** | 0.6082 | 2.2907 | 3.9399 | $+3.6\% / -5.9\% / -13.4\%$ |

* **Fixed vs free $r_d$:** fixed $r_d=147.09$ Mpc is a calibration mismatch for the G15 best-fit $H_0=72.97$
  (all distances ~8 % short; $\Lambda$CDM $\chi^2=272.25$), removed by the free scale $r_d=134.50$ Mpc
  ($\chi^2=18.12$, $\chi^2/$dof $=1.294$). For EdS the residual is **shape**, not scale: even with free
  $r_d=116.25$ Mpc, $\chi^2=325.85$ ($\chi^2/$dof $=23.28$) — an 18× worse fit than $\Lambda$CDM. The hybrid
  EdS+Gflux model with the pure EdS spatial ruler has exactly the same shape ($\chi^2_{\rm free}=325.85$);
  its fixed-$r_d$ value is worse because $H_0=73.16$ requires an even smaller ruler.
* **Does the G15 $\gamma$ help?** With the EdS ruler it does not enter $D_M,D_H$ at all. Adding a radial
  clock-rate rescaling $D_H\to D_H[1+\gamma z/(1+z)]$ improves the free-$\chi^2$ from 325.85 to 101.75
  ($\chi^2/$dof $=7.27$), but it is still 5.6× worse than $\Lambda$CDM and **breaks the Alcock–Paczyński
  ratio**: the AP error flips from $+14.9/+19.4/+18.5\%$ to $-2.8/-10.1/-14.2\%$ at $z=0.5/1.5/2.3$
  (the sign changes and the high-$z$ mismatch remains). Fitting $\gamma$ directly to BAO gives
  $\gamma=+0.489$ for $D_H[1+\gamma z/(1+z)]$ ($\chi^2=98.95$) or $\gamma=-0.410$ for $D_H/[1+\gamma z/(1+z)]$
  ($\chi^2=89.31$) — neither reproduces the $\Lambda$CDM shape.
* **Static Gflux IR field:** static $D_M=d_c=(c/H_0)\ln(1+z)$, $D_H=d d_c/dz=(c/H_0)/(1+z)$ gives
  $\chi^2_{\rm free}=31.22$ ($\chi^2/$dof $=2.23$ at $r_d=125.98$ Mpc) — better than EdS but still worse than
  $\Lambda$CDM; its AP ratio is within 3.6 % at $z=0.5$ but drops to $-5.9\%$ at $z=1.5$ and $-13.4\%$ at
  $z=2.3$, and the fixed-$r_d$ fit is $\chi^2=745.50$ ($\chi^2/$dof $=49.7$).
* **Verdict:** the BAO ruler confirms that removing dark energy (EdS / hybrid EdS + Gflux $\gamma$) produces a
  true redshift-shape failure that cannot be removed by rescaling $r_d$ or by a simple radial clock-rate factor;
  the G15 $\gamma$ neither helps the plain EdS ruler nor leaves the AP ratio intact when applied to $D_H$. The
  static IR field is the best of the alternatives on BAO shape but remains statistically disfavoured relative to
  flat $\Lambda$CDM.

### G20_EmergentEquivalence

**Weak Equivalence Principle on a discrete time-budget lattice** (1D chain, fixed spacing $h$, no force law
inserted). Every node evolves by its local clock rate with weak-field
$\alpha(x)=1-r_s/[2(r_0+x)]$ ($r_s=1$, $r_0=1000$, $x_0=0$):
$$\ddot\psi_i=\alpha_i^2\left[\frac{\psi_{i+1}-2\psi_i+\psi_{i-1}}{h^2}-\mu^2\psi_i\right].$$
Canonical momentum $p=M\dot\psi$ ($M=1/\alpha^2$) makes the system a separable Hamiltonian with energy
$E=\tfrac12\sum\alpha_i^2|p_i|^2-\tfrac12\psi^\dagger L\psi$, conserved by symplectic velocity-Verlet. Packets
are positive-frequency rest-mass wave packets $\psi(x,0)=\exp[-(x-x_0)^2/(2\sigma^2)]$,
$\dot\psi(0)=-i\mu\alpha\psi$, with $\sigma=50$, $T=100$, CFL 0.1; centroid is the conserved-charge centroid
$\langle x\rangle=\sum x_i\,\mathrm{Im}(\psi_i^*p_i)/\sum\mathrm{Im}(\psi_i^*p_i)$ and the free-fall
acceleration is the $t^2$ coefficient of the trajectory.

Predictions at $x_0$: $\alpha_0=0.9995$, $\alpha'_0=5.0\times10^{-7}$,
$a_{\rm pred}=-\alpha\alpha'=-4.9975\times10^{-7}$ m/s², $-\nabla\ln\alpha=-5.0025\times10^{-7}$ m/s²,
$-\nabla\Phi=-5.0\times10^{-7}$ m/s².

| $h$ | $\mu h_{\max}$ | $a(\mu=1)$ | $a(\mu=2)$ | $a(\mu=4)$ | $a/a_{\rm pred}$ (1/2/4) | $\eta_{12}$ | $\eta_{14}$ | $\eta_{24}$ | $\max|\Delta E/E|$ | $\max|\Delta Q/Q|$ |
|---|---|---|---|---|---|---|---|---|---|---|
| 1.0 | 4.0 | $-5.0264\times10^{-7}$ | $-5.0660\times10^{-7}$ | $-5.2246\times10^{-7}$ | 1.00579 / 1.01371 / 1.04545 | $7.84\times10^{-3}$ | $3.87\times10^{-2}$ | $3.08\times10^{-2}$ | $8.32\times10^{-4}$ | $2.9\times10^{-15}$ |
| 0.5 | 2.0 | $-5.0174\times10^{-7}$ | $-5.0283\times10^{-7}$ | $-5.0668\times10^{-7}$ | 1.00398 / 1.00616 / 1.01386 | $2.18\times10^{-3}$ | $9.80\times10^{-3}$ | $7.62\times10^{-3}$ | $5.04\times10^{-5}$ | $3.3\times10^{-15}$ |
| 0.25 | 1.0 | $-5.0151\times10^{-7}$ | $-5.0190\times10^{-7}$ | $-5.0288\times10^{-7}$ | 1.00352 / 1.00430 / 1.00626 | $7.68\times10^{-4}$ | $2.72\times10^{-3}$ | $1.95\times10^{-3}$ | $3.11\times10^{-6}$ | $5.3\times10^{-15}$ |
| 0.125 | 0.5 | $-5.0146\times10^{-7}$ | $-5.0166\times10^{-7}$ | $-5.0194\times10^{-7}$ | 1.00341 / 1.00383 / 1.00438 | $4.17\times10^{-4}$ | $9.60\times10^{-4}$ | $5.43\times10^{-4}$ | $1.91\times10^{-7}$ | $7.3\times10^{-15}$ |

* **WEP emerges from the shared clock rate:** all three masses $\mu=1,2,4$ fall inward with the same acceleration
  $a\approx-5.015\times10^{-7}$ m/s² at the finest lattice, matching $-\alpha\alpha'$ / $-\nabla\ln\alpha$ /
  $-\nabla\Phi$ to within 0.4 % (the residual $+0.34\%$ is the packet finite-width curvature average of the
  $1/r^2$ gradient, common to all $\mu$).
* **Discrete lattice dispersion Eötvös violation:** $\eta_{14}$ falls from $3.87\times10^{-2}$ at $h=1$ to
  $9.60\times10^{-4}$ at $h=0.125$ (factor 40 reduction; scaling exponent 1.85 between $h=0.5$ and $0.25$),
  with finest $\eta_{12}=4.17\times10^{-4}$ and $\eta_{24}=5.43\times10^{-4}$ — the violation vanishes in the
  continuum limit as $\mu h\to0$.
* **Massless pulse ($\mu=0$, traveling $k_0=0.2$, $h=0.5$, $T=30$):** propagates at speed 1.004 vs
  $\alpha_0=0.9995$ (lattice group speed $\alpha\cos(k_0h/2)=0.9983$), displacement 30.12 — it travels rather
  than falling; energy drift $5.9\times10^{-7}$.
* **Energy and stability:** symplectic velocity-Verlet conserves the canonical energy to $\le8.3\times10^{-4}$
  at $h=1$ and $1.9\times10^{-7}$ at $h=0.125$; the conserved KG charge drifts only $\sim10^{-15}$.
* **Verdict:** a purely local clock-rate lattice with no inserted force reproduces free fall with a common
  acceleration for all rest masses — the weak equivalence principle is automatic at leading order — while the
  only Eötvös violation is a lattice-dispersion artifact that shrinks to zero as $h\to0$.

### G21_InformationFieldDynamics

**Task 1 — Bullet Cluster collision with a dynamical information field $I(x,t)$** (same G18 Plummer geometry
along $y=0$; 1D grid $-800\ldots800$ kpc, $dx=1$ kpc; initial $t=0$ pre-collision alignment at main $-100$ kpc
and bullet $+50$ kpc; collision reaches $t_{\rm coll}=150$ Myr with slowed gas at $-200/+150$ kpc and galaxies at
$-400/+350$ kpc, galaxy speed 2.0 kpc/Myr, gas 0.667 kpc/Myr; relaxation $\tau\dot I+I=\rho_{\rm bar}$ solved with
implicit Euler $dt=0.05$ Myr; peaks by parabolic interpolation; aperture ratios integrated over $|x-x_{\rm gal}|<500$ kpc):

| regime | $\tau$ [Myr] | $x_{\rm peak,L/R}$ [kpc] | offset from gas L/R [kpc] | offset from galaxies L/R [kpc] | $I/M_{\rm bar}$ L/R | $M_{\rm lens}/M_{\rm bar}$ L/R |
|---|---|---|---|---|---|---|
| causal $c$ / fast relaxation | 0.652 | $-200.74 / 149.28$ | $-0.74 / -0.72$ | $199.26 / -200.72$ | 1.001 / 1.001 | 1.001 / 1.001 |
| slow relaxation | 10 | $-195.09 / 143.23$ | $+4.91 / -6.77$ | $204.91 / -206.77$ | 1.016 / 1.021 | 1.016 / 1.021 |
| slow relaxation | 100 | $-145.25 / 92.52$ | $+54.75 / -57.48$ | $254.75 / -257.48$ | 1.172 / 1.213 | 1.172 / 1.213 |
| slow relaxation | 300 | $-105.25 / 51.56$ | $+94.75 / -98.44$ | $294.75 / -298.44$ | 1.276 / 1.344 | 1.276 / 1.344 |
| collisionless comoving ($I_{\rm init}=5\rho_{\rm bar}$) | — | $-398.71 / 349.73$ | $-198.71 / +199.73$ | $+1.29 / -0.27$ | 4.440 / 3.875 | **5.440 / 4.875** |

* **Causal $c$-propagation** ($\tau=L/c=0.652$ Myr $\ll t_{\rm coll}$): the field tracks the slowed X-ray gas
  almost instantaneously (gas offset $<0.75$ kpc), peak trapped on the gas $\sim200$ kpc from the galaxies.
* **Slow relaxation / inertial memory:** the lag grows with $\tau$: offsets from gas $4.9/-6.8$ ($\tau=10$),
  $54.7/-57.5$ ($\tau=100$), $94.8/-98.4$ kpc ($\tau=300$); the peaks move toward the initial collision centre
  and never reach the galaxy peaks ($\sim255$–$298$ kpc away).
* **Collisionless comoving information component:** $I(x,0)=5\rho_{\rm bar}$, advected rigidly with the
  collisionless galaxy velocity, gives lensing peaks at $-398.71/+349.73$ kpc — aligned with the galaxies to
  $+1.29/-0.27$ kpc and $\sim200$ kpc from the gas — with effective aperture ratios
  $M_{\rm lens}/M_{\rm bar}=5.440/4.875$ ($I/M_{\rm bar}=4.440/3.875$). The information field behaves as the
  collisionless dark component required by G18 only if it is decoupled from the gas and carries its own inertia.

**Task 2 — microscopic two-branch superposition** (1D lattice $h=0.1$, $c=1$, $L=4$,
$\sigma=1.2$, $dt=0.05$; $\psi=(\psi_A+\psi_B)/\sqrt2$; probe at $x=0$; $t_{\rm share}=2L/c=8$, first causal
arrival $L/c=4$):

* **Probe**: instantaneous density $\rho=1.405\times10^{-5}$ with interference cross term $7.027\times10^{-6}$
  (**50.0 %** of the local density); instantaneous 1D Poisson potential $\Phi_{\rm inst}=2.000$. Causal wave
  field at the probe: $I=1.45\times10^{-3}$ at $t=2$ (pre-arrival, Gaussian tails only),
  $I=1.513$ at $t=7$ (before branch exchange), $I=4.013$ at $t=12$ (after $t_{\rm share}$).
* **Probe phase shifts** (instantaneous $\alpha$ vs causal $I$ coupling):
  causal $4.15\times10^{-4}$ at $t=2$ $\to$ $2.470$ at $t=7$ $\to$ $16.283$ at $t=12$; instantaneous
  (Poisson potential) $4.000$ at $t=2$ $\to$ $14.000$ at $t=7$ $\to$ $24.000$ at $t=12$. The instantaneous
  mean-field already acts at $t=2$ (no luminosity/causal delay), while the causal field is essentially silent
  until $L/c=4$ and grows through $t_{\rm share}=8$.
* **Linearity:** the causal wave equation is exactly linear in its source:
  $\max|I(A+B)-I(A)-I(B)|=3.6\times10^{-14}$; by contrast the instantaneous mean-field source
  $|\psi_A+\psi_B|^2/2$ carries the interference cross term $\mathrm{Re}(\psi_A^*\psi_B)$ (integral
  $1.495\times10^{-5}$, 50 % of the local density at the probe) that mixes the branches before any causal
  exchange.
* **Verdict:** promoting information to an independent field resolves the G18 Bullet Cluster offset *if* the
  field is collisionless/comoving with the galaxies ($M_{\rm lens}/M_{\rm bar}\approx4.9$–$5.4$); a causal
  relaxation with $\tau\sim L/c$ stays locked to the gas, and slow relaxation only lags toward the collision
  centre. On the microscopic lattice the causal information field enforces $t_{\rm share}=2L/c$, delays the
  probe phase until causal arrival, and is exactly linear in its source — unlike the instantaneous mean-field
  coupling, which acts immediately and carries the interference cross term.

### G22_PhaseTransitionInfoField

**Order parameter and model.** The information field is split into a normal (incoherent) phase and a
coherent (superfluid/pinned) phase with condensate fraction
$\phi(a,T)=1/(1+(a/a_0)^p)\cdot1/(1+(T/T_c)^q)$, $a_0=1.2\times10^{-10}$ m/s², and total source
$I=(1-\phi)I_{\rm norm}+\phi I_{\rm coh}$, lensing source $\rho_{\rm bar}+I$. $I_{\rm norm}$ is the G21 fast
causal relaxation ($\tau=L/c=0.652$ Myr) tracking the baryons; $I_{\rm coh}$ is the G21 collisionless comoving
component ($I(x,0)=5\rho_{\rm bar}$, advected rigidly with the galaxies). For the Bullet geometry the acceleration
entering $\phi$ is the cluster-scale smoothed Newtonian field
$a(x)=GM_{\rm tot}|x|/(|x|^2+R_c^2)^{3/2}$ with $M_{\rm tot}=2.1\times10^{14}\,M_\odot$, $R_c=400$ kpc, giving
$a\approx0.47$–$0.57\,a_0$ across the cluster (deep-MOND coherent phase allowed) while the Solar System has
$a\gg a_0$ (normal phase). The shock temperature is $T(x)=T_{\rm shock}\,S(x)$ with
$S(x)=\tfrac12[\tanh((250-x)/50)+\tanh((250+x)/50)]$, so the central $|x|\lesssim250$ kpc collision zone is hot
and the outer galaxy peaks ($|x|\approx350$–$400$ kpc) are cool ($S\approx0.0025$).

**Task 1 — Bullet Cluster automatic phase switch** (G18/G21 geometry; $t_{\rm coll}=150$ Myr; grid
$-800\ldots800$ kpc, $dx=1$ kpc; peaks by parabolic interpolation; aperture ratios integrated over
$|x-x_{\rm gal}|<500$ kpc, including baryons + information):

| transition | $T_{\rm shock}/T_c$ | peak L/R [kpc] | $\phi_{\rm gas}$ L/R | $\phi_{\rm gal}$ L/R | offset from galaxies L/R [kpc] | offset from gas L/R [kpc] | $M_{\rm lens}/M_{\rm bar}$ L/R |
|---|---|---|---|---|---|---|---|
| smooth $p=1,q=2$ | 0.5 | $-399.30 / 350.11$ | 0.5420 / 0.5484 | 0.6498 / 0.6375 | $+0.70 / +0.11$ | $-199.30 / +200.11$ | 4.282 / 3.866 |
| smooth $p=1,q=2$ | 1.0 | $-399.31 / 350.15$ | 0.3644 / 0.3465 | 0.6498 / 0.6373 | $+0.69 / +0.15$ | $-199.31 / +200.15$ | 4.332 / 3.941 |
| smooth $p=1,q=2$ | 2.0 | $-399.31 / 350.31$ | 0.1577 / 0.1401 | 0.6498 / 0.6367 | $+0.69 / +0.31$ | $-199.31 / +200.31$ | 4.367 / 3.980 |
| smooth $p=1,q=2$ | 5.0 | $-399.36 / 351.32$ | 0.0317 / 0.0271 | 0.6497 / 0.6324 | $+0.64 / +1.32$ | $-199.36 / +201.32$ | 4.328 / 3.880 |
| sharp $p=4,q=6$ | 0.5 | $-400.26 / 350.39$ | 0.9120 / 0.9406 | 0.9222 / 0.9054 | $-0.26 / +0.39$ | $-200.26 / +200.39$ | 5.189 / 4.603 |
| sharp $p=4,q=6$ | 1.0 | $-400.26 / 350.39$ | 0.6263 / 0.5028 | 0.9222 / 0.9054 | $-0.26 / +0.39$ | $-200.26 / +200.39$ | 5.307 / 4.807 |
| sharp $p=4,q=6$ | 2.0 | $-400.26 / 350.39$ | 0.0297 / 0.0163 | 0.9222 / 0.9054 | $-0.26 / +0.39$ | $-200.26 / +200.39$ | 5.414 / 4.948 |
| sharp $p=4,q=6$ | 5.0 | $-400.26 / 350.39$ | 0.0001 / 0.0001 | 0.9222 / 0.9054 | $-0.26 / +0.39$ | $-200.26 / +200.39$ | 5.313 / 4.724 |

* The phase switch needs **no manual decoupling**: the cool outer galaxies ($\phi_{\rm gal}=0.63$–$0.65$ for
  $p=1$, $0.91$–$0.92$ for $p=4$) stay coherent and anchor the lensing peaks to the galaxies within
  $\lesssim1.4$ kpc, while the central shocked gas is melted ($\phi_{\rm gas}$ drops from 0.54 to 0.032 for
  $p=1$ and from 0.91 to $10^{-4}$ for $p=4$ across $T_{\rm shock}/T_c=0.5\to5$). The peaks detach from the
  X-ray gas by $\sim199$–$202$ kpc in every case. The sharp model yields a stronger coherent component
  ($M_{\rm lens}/M_{\rm bar}\approx4.6$–$5.4$ vs $3.9$–$4.4$ for the smooth model).

**Task 2a — Solar System suppression** (1 $M_\odot$, $T_{\rm ambient}=2.725$ K, $T_c=10^7$ K):

| location | $a$ [m/s²] | $a/a_0$ | $\phi$ smooth $p=1,q=2$ | $\phi$ sharp $p=4,q=6$ |
|---|---|---|---|---|
| 1 AU | $5.9303\times10^{-3}$ | $4.9419\times10^7$ | $2.0235\times10^{-8}$ | $1.6766\times10^{-31}$ |
| 30 AU | $6.5892\times10^{-6}$ | $5.4910\times10^4$ | $1.8211\times10^{-5}$ | $1.1000\times10^{-19}$ |

* The sharp $p=4$ transition suppresses the coherent phase far below $10^{-6}$ at both radii
  ($\sim10^{-31}$ / $10^{-19}$). The smooth $p=1$ transition is below $10^{-6}$ at 1 AU
  ($2.02\times10^{-8}$) but **not** at 30 AU ($1.82\times10^{-5}$) — the same solar-system relative-safety
  tension found in G13: the smooth acceleration factor alone does not reach $<10^{-6}$ at 30 AU and would need
  a sharper $p$ or an additional density/acceleration screening factor.

**Task 2b — radial galaxy rotation toy** (dense stellar core $M_\star=2\times10^{10}\,M_\odot$, Plummer
$r_c=1.5$ kpc + diffuse outer component $3\times10^{10}\,M_\odot$, $r_c=8$ kpc; $a_{\rm eff}=a_N[1+\phi(\mu^{-1}-1)]$,
$v=\sqrt{r\,a_{\rm eff}}$):

| transition | transition width ($\phi\in[0.1,0.9]$) [kpc] | $\max|d^2v/dr^2|$ in $[4,10]$ kpc [km/s/kpc²] | flat $v$ in $[8,80]$ kpc [km/s] |
|---|---|---|---|
| smooth $p=1$ | 21.05 | 1.248 | 160.56–172.02 |
| sharp $p=4$ | 4.15 | 7.564 | 171.62–178.13 |

* Both models give a flattened outer rotation curve ($\sim160$–$178$ km/s) around $r_{50}=5.10$ kpc, but the
  sharp $p=4$ switch turns on within 4.15 kpc and produces a curvature kink $\sim6\times$ larger
  ($7.56$ vs $1.25$ km/s/kpc²) than the smooth $p=1$ transition, which spreads the turnover over 21 kpc.
  A smooth transition is therefore preferred for a kink-free rotation curve, while a sharp transition is what
  suppresses the coherent fraction in the Solar System.

### G23_DynamicExponentScreening

**Dynamic law (no piecewise switches).**
$$p(\rho)=p_{\min}+(p_{\max}-p_{\min})\frac{x}{1+x},\quad x=(\rho/\rho_s)^\gamma,$$
$$q(R)=q_{\min}+(q_{\max}-q_{\min})\frac{y}{1+y},\quad y=R/R_0,$$
with $p_{\min}=1.0$, $p_{\max}=4.0$, $\gamma=1.0$, $\rho_s\in\{10^{-20},10^{-18},10^{-16}\}\,\mathrm{kg/m^3}$, and
$q_{\min}=2.0$, $q_{\max}=6.0$, $R_0=50$ kpc. Both are strictly increasing functions of their arguments
(G23 explicitly checks $p'(\rho)>0$ and $q'(R)>0$: `True/True`). The same
$\phi(a,T)=1/(1+(a/a_0)^{p(\rho)})\cdot1/(1+(T/T_c)^{q(R)})$ is applied to all three benchmarks.

**Density/scale proxies.** Solar System: enclosed mean density
$\bar\rho(r)=M_\odot/(\tfrac43\pi r^3)$ (a local *mean-density* proxy, not the very low solar-wind particle
density; $\bar\rho=1.418\times10^{-4}$ kg/m³ at 1 AU and $5.252\times10^{-9}$ kg/m³ at 30 AU), $T_{\rm ambient}=2.725$ K,
$T_c=10^7$ K, $R=r$. Galaxy radial toy: local 3D Plummer density of the G22 stellar core + diffuse halo,
$R=r$, same G22 acceleration and G13 IR boost. Bullet Cluster: local 3D Plummer baryon density at the final
positions, $R=|x|$, G22 cluster-scale smoothed acceleration $a(x)$ ($R_c=400$ kpc), G22 shock profile
($T_{\rm shock}/T_c\in\{0.5,1,2,5\}$), $I=(1-\phi)I_{\rm norm}+\phi I_{\rm coh}$, lensing source
$\rho_{\rm bar}+I$.

**Task 1 — unified simultaneous results (sweet spot $\rho_s=10^{-18}$; all three $\rho_s$ in Task 2).**

| benchmark | result |
|---|---|
| Solar System | $p(1\text{ AU})=p(30\text{ AU})=4.0000$, $q=2.0000$; $\phi(1\text{ AU})=1.677\times10^{-31}$, $\phi(30\text{ AU})=1.100\times10^{-19}<10^{-6}$ |
| Galaxy radial | $r_{50}=5.10$ kpc, $p\in[1.000,1.208]$, width $(\phi\in[0.1,0.9])=21.05$ kpc, $\max|d^2v/dr^2|_{[4,10]}=1.239$ km/s/kpc² ($\le2$), flat $v_{[8,80]}=160.56$–$172.02$ km/s |
| Bullet Cluster | peaks $-399.30/+350.10$ kpc: offsets from galaxies $+0.70/+0.10$ kpc ($\le2$), from gas $-199.30/+200.10$ kpc; $p_{\rm gas,L}=1.002$, $p_{\rm gal,L}=1.001$, $q_{\rm gas,L}=5.20$, $q_{\rm gal,L}=5.56$; $\phi_{\rm gas}$ (L/R) $0.6383/0.6622$ at $T_{\rm shock}/T_c=0.5$ falls to $3\times10^{-4}/2\times10^{-4}$ at $T_{\rm shock}/T_c=5$ (melted cleanly), while $\phi_{\rm gal}=0.6499/0.6376$; $M_{\rm lens}/M_{\rm bar}=4.354/3.923$ |

**Task 2 — sensitivity across $\rho_s$** (all three choices pass Solar, galaxy and Bullet targets):

| $\rho_s$ [kg/m³] | $p$(1 AU) | $p$(30 AU) | $\phi$(30 AU) | galaxy $p$ range | width [kpc] | $\max|d^2v/dr^2|$ | flat $v$ [km/s] | Bullet $p_{\rm gas}/q_{\rm gas}$ | $\phi_{\rm gas}(T_5)$ | max galaxy offset [kpc] | $M_{\rm lens}/M_{\rm bar}$ L/R | pass S/G/B |
|---|---:|---:|---:|---|---:|---:|---|---:|---:|---:|---|---|
| $10^{-20}$ | 4.0000 | 4.0000 | $1.100\times10^{-19}$ | 1.000–3.645 | 19.30 | 0.685 | 160.92–172.02 | 1.165 / 5.20 | $3.003\times10^{-4}$ | 0.75 | 4.378 / 3.941 | True/True/True |
| $10^{-18}$ | 4.0000 | 4.0000 | $1.100\times10^{-19}$ | 1.000–1.208 | 21.05 | 1.239 | 160.56–172.02 | 1.002 / 5.20 | $2.903\times10^{-4}$ | 0.70 | 4.354 / 3.923 | True/True/True |
| $10^{-16}$ | 4.0000 | 4.0000 | $1.100\times10^{-19}$ | 1.000–1.002 | 21.05 | 1.248 | 160.56–172.02 | 1.000 / 5.20 | $2.902\times10^{-4}$ | 0.70 | 4.354 / 3.923 | True/True/True |

* **Sweet spot:** all three $\rho_s$ satisfy every target with the stated proxies; $\rho_s=10^{-18}$ kg/m³ gives
  the cleanest scale separation — the Solar System enclosed mean density ($10^{-9}$–$10^{-4}$ kg/m³) sits
  many orders above $\rho_s$ (so $p\to4$), while galaxy/cluster densities ($\lesssim10^{-19}$–$10^{-22}$ kg/m³)
  sit below or near $\rho_s$ ($p\approx1.0$–$1.21$, keeping the rotation curve smooth). This closes both G22
  trade-offs simultaneously without piecewise switches: galaxy curvature $1.239$ km/s/kpc² (comparable to
  G22 $p=1$'s $1.248$, far below G22 $p=4$'s $7.564$) and Solar System $\phi(30\text{ AU})=1.10\times10^{-19}$
  (G22 $p=4$ level, far below $10^{-6}$).
* **Monotonicity:** the law is strictly monotonic in both $\rho$ and $R$ (`PStrictlyMonotonic=True`,
  `QStrictlyMonotonic=True`).
* **Caveat:** the Solar-System result relies on the enclosed *mean-density* proxy; if one instead used the
  solar-wind particle density ($\sim10^{-20}$ kg/m³) at 30 AU, $p$ would stay near 1 and the G22 smooth
  residual would return. The dynamic law is phenomenological; $p_{\min},p_{\max},\rho_s,\gamma,R_0$ and the
  density proxies are inputs, not derived from Gflux.

### G24_SparcDynamicScreening

**Setup.** The exact G13 SPARC loader and baryonic model are reused (`SPARC_Lelli2016c.mrt` 175 galaxies,
`MassModels_Lelli2016c.mrt` 3391 points; 171 galaxies with $\ge5$ valid points, where valid means $e_{V_{\rm obs}}>0$
and $V_{\rm obs}>0$; $\Upsilon_{\rm disk}=0.5$, $\Upsilon_{\rm bulge}=0.7$,
$v_{\rm bar}^2=|V_{\rm gas}|V_{\rm gas}+0.5|V_{\rm disk}|V_{\rm disk}+0.7|V_{\rm bulge}|V_{\rm bulge}$,
$a_N=v_{\rm bar}^2/r$, $\mu^{-1}=1/2+\sqrt{1/4+a_0/a_N}$, $a_0=1.2\times10^{-10}$ m/s²). No G23 exponent
parameter is retuned: $p_{\min}=1$, $p_{\max}=4$, $\gamma=1$, $q_{\min}=2$, $q_{\max}=6$, $R_0=50$ kpc.
For each point the enclosed mean density is
$\rho(r)=3M_{\rm bar}(<r)/(4\pi r^3)=3v_{\rm bar}^2/(4\pi G r^2)$; the system radius is the galaxy's outermost
measured radius (`q_system`). Models: G13 baseline constant IR boost ($\phi=1$), G22 sharp fixed
$p=4,q=6$ ($\phi=1/(1+(a_N/a_0)^4)/(1+(T/T_c)^6)$), and G23 dynamic
($\phi=1/(1+(a_N/a_0)^{p(\rho)})/(1+(T/T_c)^{q(R)})$ with ambient $T/T_c=2.725/10^7$); all use
$v^2=v_{\rm bar}^2[1+\phi(\mu^{-1}-1)]$ (G13 baseline directly calls the G13 MOND formula).
Curvature diagnostic: nonuniform second derivative $\max|d^2v/dr^2|$ over interior points with
$0.2\le a_N/a_0\le5$ (fallback: full measured range), predicted curves.

**Task 1 — model comparison across the 171-galaxy SPARC sample ($\rho_s=10^{-18}$ kg/m³ for G23).**

| model | median $\chi^2/$dof | mean $\chi^2/$dof | median fractional RMS | mean fractional RMS | median $\max|d^2v/dr^2|$ | max $\max|d^2v/dr^2|$ |
|---|---:|---:|---:|---:|---:|---:|
| G13 baseline (constant IR boost) | 11.3499 | 37.4976 | 0.1840 | 0.2811 | 13.548 | 935.694 |
| G22 sharp fixed ($p=4,q=6$) | 11.3542 | 37.0128 | 0.1810 | 0.2763 | 14.289 | 941.810 |
| G23 dynamic ($p(\rho),q(R)$) | **9.3787** | 38.8175 | **0.1645** | **0.2676** | **13.159** | **923.133** |

* **$p(\rho)$ range inside galaxies:** $p\in[1.000000,3.5629]$; inner-point median $p_{\rm inner}=1.0096$ vs
  outer-point median $p_{\rm outer}=1.0002$; $q_{\rm system}\in[2.085,4.737]$ (outermost measured radii,
  ambient thermal factor negligible in cool disks). Dense inner cores reach $p\approx3.56$ only in a few points
  (about 1 % of points have $p>2$).
* **Beat/match counts:** G23 beats G22 sharp $p=4$ in **99/171 = 0.5789**; matches or beats G13 baseline in
  **98/171 = 0.5731** (103/171 within 5 % of G13). G23 improves the median $\chi^2/$dof by ~17 % and median
  fractional RMS by ~11 % relative to G13, while raising the mean $\chi^2/$dof slightly (38.82 vs 37.50)
  because a few galaxies are fit less well; sharp $p=4$ shows a small curvature penalty (median 14.289 vs
  13.548 baseline, max 941.8 vs 935.7), while dynamic $p(\rho)$ is smoother than both (13.159 / 923.1).

**Task 2 — sensitivity to $\rho_s$ on real SPARC.**

| $\rho_s$ [kg/m³] | median $\chi^2/$dof | mean $\chi^2/$dof | median fRMS | mean fRMS | median curvature | max curvature | $p$ range | $p_{\rm inner}$ med | $p_{\rm outer}$ med | beats $p=4$ | matches/beats G13 |
|---|---:|---:|---:|---:|---:|---:|---|---:|---:|---:|---:|
| $10^{-20}$ | 9.7441 | 38.5643 | 0.1712 | 0.2704 | 13.133 | 941.607 | 1.00000–3.9949 | 1.7264 | 1.0153 | 100/171 | 97/171 |
| $10^{-18}$ | 9.3787 | 38.8175 | 0.1645 | 0.2676 | 13.159 | 923.133 | 1.00000–3.5629 | 1.0096 | 1.0002 | 99/171 | 98/171 |
| $10^{-16}$ | 9.3736 | 38.8242 | 0.1643 | 0.2676 | 13.149 | 922.496 | 1.00000–1.1661 | 1.0001 | 1.0000 | 99/171 | 98/171 |

* **Sweet spot verdict:** $\rho_s=10^{-18}$ kg/m³ remains a viable sweet spot on real SPARC. It is statistically
  tied with $10^{-16}$ (median $\chi^2/$dof 9.3787 vs 9.3736, difference 0.005; both 99/171 beats $p=4$ and
  98/171 matches/beats G13), while avoiding the $p\to4$ saturation reached at $10^{-20}$ (max $p=3.9949$,
  median inner $p=1.726$, median $\chi^2/$dof worse by 0.365). Real dense cores do pull $p$ up (to 3.56 at the
  densest points for $10^{-18}$), but this does not degrade the SPARC fit; $10^{-16}$ is slightly smoother but
  essentially indistinguishable on the rotation-curve statistics.
* **Caveats:** the absolute level of $\chi^2/$dof is high (SPARC residuals with fixed $\Upsilon$, diagonal
  errors, and no inclination/beam-smearing model); the enclosed-mean-density proxy, `q_system` radius choice,
  and the G23 exponent-law parameters remain phenomenological inputs; the curvature diagnostic depends on the
  chosen transition window $0.2\le a_N/a_0\le5$.

### G25_SparcOutlierForensics

**Setup.** Reuses the exact G24 sample (171 SPARC galaxies with $\ge5$ valid points), G13 loader/baryonic
model and G24 point predictions for G13 baseline, G22 sharp $p=4,q=6$ and G23 dynamic
($\rho_s=10^{-18}$ kg/m³). Per-galaxy diagnostics: $\Delta\chi^2=\chi^2_{\rm G23}-\chi^2_{\rm G13}$;
worst normalized pull $|V_{\rm obs}-V_{\rm pred}|/e_{V_{\rm obs}}$ for G23 and its radius $r_{\rm worst}$;
$p_{\rm inner}$ at the innermost point; $\phi_{\rm inner}$ G23 condensate at the innermost point;
$q_{\rm system}$ from the outermost radius; median/min $e_{V_{\rm obs}}$; bulge flag = any $V_{\rm bul}\ne0$.

**Task 1 — top 15 worst regressions** (ranked by $\Delta\chi^2$; all $\Delta>0$):

| # | galaxy | N | Vflat | bulge | $\chi^2_{13}$ | $\chi^2_4$ | $\chi^2_{23}$ | $\Delta\chi^2$ | fRMS13→23 | p_in | p_out | q | r_worst/R_out | worst pull | cause hint |
|---:|---|---:|---:|:---:|---:|---:|---:|---:|---|---:|---:|---:|---|---:|---|
| 1 | UGC02953 | 115 | 264.9 | Y | 169.62 | 415.70 | 538.22 | 368.60 | 0.112→0.151 | 3.044 | 1.000 | 4.22 | 20.4/62.4 | 103.2 | inner_core_screening |
| 2 | UGC06787 | 71 | 248.1 | Y | 185.20 | 309.96 | 399.36 | 214.15 | 0.124→0.163 | 3.563 | 1.000 | 3.71 | 9.3/37.2 | 84.6 | tiny_error_bars |
| 3 | UGC02487 | 17 | 332.0 | Y | 252.33 | 271.16 | 410.99 | 158.66 | 0.168→0.222 | 1.007 | 1.000 | 4.47 | 35.2/80.4 | 43.2 | mixed_mid_disk |
| 4 | NGC2403 | 73 | 131.2 | N | 69.56 | 75.85 | 219.20 | 149.64 | 0.054→0.103 | 1.114 | 1.000 | 3.18 | 5.5/20.9 | 71.9 | tiny_error_bars |
| 5 | UGC06786 | 45 | 219.4 | Y | 161.29 | 227.33 | 282.21 | 120.91 | 0.141→0.199 | 2.786 | 1.000 | 3.62 | 21.3/34.0 | 45.8 | mixed_mid_disk |
| 6 | NGC5985 | 33 | 293.6 | Y | 154.36 | 170.58 | 247.68 | 93.33 | 0.247→0.307 | 1.014 | 1.000 | 3.64 | 8.0/34.7 | 29.5 | mixed_mid_disk |
| 7 | UGC11914 | 65 | 288.1 | Y | 53.43 | 185.46 | 142.65 | 89.22 | 0.106→0.164 | 2.821 | 1.004 | 2.66 | 7.4/9.8 | 46.1 | outer_disk |
| 8 | NGC2903 | 34 | 184.6 | N | 14.94 | 28.23 | 72.18 | 57.24 | 0.459→0.437 | 2.254 | 1.000 | 3.33 | 9.6/25.0 | 20.9 | inner_core_screening |
| 9 | NGC2841 | 50 | 284.8 | Y | 81.37 | 113.89 | 135.65 | 54.28 | 0.174→0.233 | 1.050 | 1.000 | 4.24 | 12.3/63.6 | 20.1 | inner_core_screening |
| 10 | NGC6015 | 44 | 154.1 | N | 30.33 | 48.83 | 82.98 | 52.65 | 0.087→0.134 | 1.083 | 1.000 | 3.48 | 3.9/29.2 | 26.6 | mixed_mid_disk |
| 11 | NGC7814 | 18 | 218.9 | Y | 24.57 | 39.70 | 74.99 | 50.42 | 0.090→0.146 | 2.331 | 1.000 | 3.12 | 11.7/19.5 | 13.5 | mixed_mid_disk |
| 12 | ESO563-G021 | 30 | 314.6 | N | 50.30 | 75.97 | 91.95 | 41.66 | 0.434→0.396 | 1.114 | 1.000 | 3.84 | 8.5/42.4 | 28.8 | inner_core_screening |
| 13 | UGC05253 | 73 | 213.7 | Y | 8.21 | 33.65 | 49.66 | 41.44 | 0.068→0.086 | 3.334 | 1.000 | 4.06 | 11.6/53.3 | 26.8 | inner_core_screening |
| 14 | NGC6674 | 15 | 241.3 | Y | 22.56 | 28.76 | 62.90 | 40.34 | 0.092→0.137 | 1.050 | 1.000 | 4.37 | 27.5/72.4 | 13.6 | tiny_error_bars |
| 15 | NGC5033 | 22 | 194.2 | Y | 12.76 | 15.55 | 49.99 | 37.24 | 0.073→0.091 | 1.826 | 1.000 | 3.89 | 14.9/44.6 | 13.8 | inner_core_screening |

* **Magnitude concentration:** total $\Delta\chi^2$ sum $=+225.708$ (positive $+1881.597$ in 73 galaxies,
  negative $-1655.889$ in 98; means $37.4976\to38.8175$, increase $+1.3199$). The top 15 regressions alone sum
  to $+1569.780$, i.e. **0.8343 of all positive $\Delta\chi^2$**; the top 2 galaxies account for $+582.75$
  ($\Delta\chi^2$ 368.60 + 214.15). Top 15 flags: inner-core screening 7, inner residual ($r<0.5R_{\rm out}$)
  12, outer residual ($r\ge0.7R_{\rm out}$) 1, tiny error bars 3.
* **Trimmed means** (remove top $k=\mathrm{round}(fN)$ worst; $N=171$):

| trim kind | frac | k | mean G13 | mean G22p4 | mean G23 | mean Δ |
|---|---:|---:|---:|---:|---:|---:|
| by $\chi^2$ G13 | 1% | 2 | 31.127 | 33.778 | 35.608 | +4.481 |
| by $\chi^2$ G13 | 10% | 17 | 18.815 | 19.198 | 20.098 | +1.283 |
| by $\chi^2$ G22p4 | 10% | 17 | 19.331 | 18.342 | 19.383 | +0.052 |
| by $\chi^2$ G23 | 1% | 2 | 35.445 | 33.387 | 33.660 | −1.784 |
| by $\chi^2$ G23 | 3% | 5 | 32.683 | 29.438 | 28.669 | −4.013 |
| by $\chi^2$ G23 | 10% | 17 | 20.176 | 19.034 | 18.455 | −1.721 |
| by $\Delta\chi^2$ | 1% | 2 | 35.842 | 33.157 | 33.729 | −2.113 |
| by $\Delta\chi^2$ | 3% | 5 | 33.579 | 30.296 | 28.842 | −4.737 |
| by $\Delta\chi^2$ | 10% | 17 | 31.770 | 26.226 | 22.652 | −9.118 |

* **Mean increase is a handful-of-galaxies effect:** removing just the worst 2 galaxies by G23 $\chi^2$
  reverses the ordering (G23 mean $33.660$ < G13 $35.445$); removing the worst 10% by $\Delta\chi^2$ gives
  G23 $22.652$ vs G13 $31.770$.

**Task 2 — bucket patterns** (median/mean $\chi^2/$dof; Δ = G23 − G13):

| bucket type | bucket | N | G13 med/mean | G22p4 med/mean | G23 med/mean | Δ med/mean |
|---|---|---:|---:|---:|---:|---:|
| bulge | bulge | 32 | 32.13 / 57.25 | 30.12 / 71.80 | 37.29 / 88.56 | +4.92 / +31.31 |
| bulge | bulge-less | 139 | 9.36 / 32.95 | 9.36 / 29.01 | 8.08 / 27.37 | −0.54 / −5.58 |
| p_inner | ≥1.5 | 18 | 28.42 / 56.05 | 32.56 / 84.76 | 46.06 / 103.39 | +26.68 / +47.34 |
| p_inner | 1.05–1.5 | 32 | 21.81 / 62.66 | 16.45 / 43.11 | 14.53 / 39.66 | −4.06 / −23.00 |
| p_inner | <1.05 | 121 | 7.41 / 28.08 | 7.35 / 28.30 | 7.22 / 28.99 | −0.46 / +0.91 |
| q_system | ≥3.5 | 36 | 24.61 / 79.24 | 26.00 / 77.38 | 30.54 / 84.50 | +1.13 / +5.26 |
| q_system | <3.5 | 135 | 9.36 / 26.37 | 9.16 / 26.25 | 7.73 / 26.63 | −0.46 / +0.27 |
| Vmax | <100 km/s | 83 | 9.66 / 30.13 | 9.66 / 30.07 | 7.73 / 27.65 | −0.70 / −2.48 |
| Vmax | 100–180 | 41 | 7.41 / 19.70 | 6.86 / 17.81 | 6.86 / 21.75 | +0.22 / +2.05 |
| Vmax | ≥180 | 47 | 22.56 / 66.04 | 21.90 / 66.03 | 28.77 / 73.43 | +4.64 / +7.39 |

* **Cause assessment:** the mean regression is concentrated in **massive bulge galaxies** (32 galaxies,
  mean $57.25\to88.56$), especially the **inner-core over-screening** bucket $p_{\rm inner}\ge1.5$ (18 galaxies,
  mean $56.05\to103.39$, median $28.42\to46.06$), whereas bulge-less galaxies improve
  ($32.95\to27.37$) and the $p_{\rm inner}<1.05$ majority is nearly unchanged in mean ($28.08\to28.99$,
  median improves $7.41\to7.22$). In the top 15, 12/15 have the worst residual at $r<0.5R_{\rm out}$ and
  $\phi_{\rm inner}<0.5$ in 13/15: $p(\rho)$ shuts off the IR boost too early in dense cores (e.g. UGC02953
  $p_{\rm inner}=3.04$, $\phi_{\rm inner}=0$; UGC06787 $p_{\rm inner}=3.56$, $\phi_{\rm inner}=0$). Tiny
  observational error bars amplify a few points: 3/15 top regressions are classified as tiny-error-bar dominated
  (median $e_V<3$ km/s or $>25\%$ of $\chi^2$ from one point with min error $<1$ km/s), and 5/15 have a single
  point contributing $>20\%$ of $\chi^2$ (e.g. NGC2403 share 0.32 with median error 1.8 km/s; UGC02487 share
  0.27). Outer-disk mismatch is not the driver (only 1/15 has $r_{\rm worst}\ge0.7R_{\rm out}$).
* **Verdict:** the G24 mean increase is real but localized: ~15 galaxies (top 15 = 83 % of positive $\Delta$),
  dominated by massive bulge systems whose dense inner cores push $p(\rho)$ toward 3–4 and suppress the boost
  early, with tiny per-point error bars amplifying the $\chi^2$. Removing the worst 2–17 galaxies restores
  G23 below G13 in mean $\chi^2/$dof; the median improvement is broad-based.

### G26_ScreeningProxyComparison

**Setup.** Fixed $q(R)=2+4(R/50\,\mathrm{kpc})/(1+R/50\,\mathrm{kpc})$ and
$\phi(a,T)=[1+(a/a_0)^p]^{-1}[1+(T/T_c)^q]^{-1}$; compare smooth proxies for $p=1+3x/(1+x)$:
A enclosed mean density $\rho_s=10^{-18}$ (G23 baseline); B $\rho_s=10^{-15},10^{-14}$ kg/m³;
C compactness $|\Phi|/c^2$ with $\Phi=GM(<r)/r$ and thresholds $10^{-10},10^{-9},10^{-8}$;
D acceleration ratio $a/a_0$ with $a_s/a_0=10^2,10^3,10^4$. Solar System at 30 AU:
$a/a_0=5.491\times10^4$, $\rho=5.252\times10^{-9}$ kg/m³, $|\Phi|/c^2=3.290\times10^{-10}$.
SPARC uses the same 171 galaxies and baryonic model as G24/G25 (`Bulge N=32`, bulge-less `N=139`,
fixed G25 baseline $p_{\rm inner}\ge1.5$ bucket `N=18`); Bullet uses the G21–G23 1D model at
$T_{\rm shock}/T_c=5$. Pass criteria: S: $\phi(30\,\rm AU)<10^{-6}$; G_overall: SPARC overall median and mean
$\chi^2/$dof $\le$ G13 baseline `11.3499/37.4976`; G_bulge: bulge median and mean $\le$ G13 bulge
`32.13/57.25`; B: max galaxy offset $\le2$ kpc and $\phi_{\rm gas}(T_5)<0.05$; strict S/G/B requires all four.

| proxy | p30 | φ30 | SPARC med/mean | med fRMS | med curv | bulge med/mean | bulge-less med/mean | p_in15 med/mean | UGC02953/67/2487 χ² (p_in) | Bullet off [kpc] | φ_gas(T5) | Bullet M/Mbar L/R | S / G_o / G_b / B | strict |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|---|---|---|
| A_rho_1e-18 | 4.0000 | 1.100e-19 | 9.379 / 38.817 | 0.1645 | 13.159 | 37.29 / 88.56 | 8.08 / 27.37 | 46.06 / 103.39 | 538.2 (3.04) / 399.4 (3.56) / 411.0 (1.01) | 0.70 | 2.903e-4 | 4.35 / 3.92 | T/F/F/T | F |
| B_rho_1e-15 | 4.0000 | 1.100e-19 | 9.374 / 38.824 | 0.1642 | 13.149 | 37.40 / 88.57 | 8.11 / 27.37 | 46.03 / 103.35 | 537.8 (1.01) / 399.4 (1.02) / 411.0 (1.00) | 0.70 | 2.902e-4 | 4.35 / 3.92 | T/F/F/T | F |
| B_rho_1e-14 | 4.0000 | 1.100e-19 | 9.374 / 38.824 | 0.1642 | 13.149 | 37.40 / 88.57 | 8.11 / 27.37 | 46.03 / 103.35 | 537.8 (1.00) / 399.4 (1.00) / 411.0 (1.00) | 0.70 | 2.902e-4 | 4.35 / 3.92 | T/F/F/T | F |
| C_phi_1e-10 | 3.3007 | 2.268e-16 | 11.354 / 37.013 | 0.1810 | 14.288 | 30.12 / 71.80 | 9.36 / 29.00 | 32.56 / 84.76 | 415.7 (3.99) / 310.0 (4.00) / 271.2 (4.00) | 0.39 | 4.121e-4 | 5.31 / 4.72 | T/F/F/T | F |
| C_phi_1e-9 | 1.7427 | 5.497e-9 | 11.348 / 37.010 | 0.1810 | 14.287 | 30.11 / 71.80 | 9.36 / 29.00 | 32.56 / 84.77 | 415.8 (3.94) / 310.1 (3.99) / 271.2 (4.00) | 0.39 | 4.121e-4 | 5.31 / 4.72 | T/T/F/T | F |
| C_phi_1e-8 | 1.0956 | 6.418e-6 | 11.114 / 36.948 | 0.1809 | 14.320 | 30.10 / 71.82 | 9.37 / 28.92 | 32.57 / 84.80 | 416.4 (3.51) / 311.2 (3.88) / 271.4 (3.96) | 0.39 | 4.120e-4 | 5.31 / 4.72 | F/T/F/T | F |
| D_a_1e2 | 3.9945 | 1.167e-19 | 9.378 / 38.780 | 0.1646 | 13.158 | 37.14 / 88.43 | 8.01 / 27.35 | 46.09 / 103.28 | 538.4 (1.36) / 398.8 (2.01) / 409.8 (1.05) | 0.68 | 2.912e-4 | 4.36 / 3.93 | T/F/F/T | F |
| D_a_1e3 | 3.9463 | 1.976e-19 | 9.374 / 38.820 | 0.1643 | 13.150 | 37.37 / 88.56 | 8.10 / 27.37 | 46.04 / 103.35 | 537.9 (1.04) / 399.3 (1.14) / 410.9 (1.01) | 0.70 | 2.903e-4 | 4.35 / 3.92 | T/F/F/T | F |
| D_a_1e4 | 3.5378 | 1.706e-17 | 9.374 / 38.824 | 0.1643 | 13.149 | 37.40 / 88.57 | 8.10 / 27.37 | 46.03 / 103.35 | 537.8 (1.00) / 399.4 (1.02) / 411.0 (1.00) | 0.70 | 2.902e-4 | 4.35 / 3.92 | T/F/F/T | F |

* **Solar System:** 8/9 proxies pass $\phi(30\,\rm AU)<10^{-6}$; only C with $\Phi_s/c^2=10^{-8}$
  fails ($\phi=6.418\times10^{-6}$). B/D reach $p_{30}\approx3.5$–4 and screen to $\sim10^{-17}$–$10^{-19}$.
* **SPARC:** overall pass 2/9 (C_phi_1e-9 and C_phi_1e-8, both essentially G22-sharp-like p≈4 everywhere);
  **bulge regression cleared 0/9**. A/B/D bulge mean remains `88.4–88.6` vs G13 `57.25`; C bulge mean `71.8`
  vs `57.25`. Shifting $\rho_s$ upward (B) lowers the outlier $p_{\rm inner}$ from `3.04/3.56` to `~1.0`
  (B_rho_1e-14; delta $p_{30}-p_{\rm UGC02953}=2.999$) but does **not** remove the bulge regression: the
  outlier $\chi^2$ stays `537.8/399.4/411.0`, because even the $p\approx1$ limit retains the
  $\phi=1/(1+a/a_0)$ suppression of the IR boost at high acceleration. Acceleration proxy D with
  $a_s/a_0=10^4$ also separates $p_{30}=3.538$ from $p_{\rm bulge}\approx1.00$
  (delta `2.534`) and likewise leaves the bulge regression (`88.57`), confirming the driver is the high-$a/a_0$
  suppression factor, not the density proxy itself.
* **Potential/compactness proxy C confuses the scales:** at $\Phi_s/c^2=10^{-10}$/$10^{-9}$/$10^{-8}$ the
  Solar System gives $p_{30}=3.30$/$1.74$/$1.10$, while dense bulges give $p_{\rm inner}\approx3.9$–4.0 —
  the bulge has *larger* $p$ than the Solar System (delta $p_{30}-p_{\rm bulge}=-0.69/-2.20/-2.41$), because
  $|\Phi|/c^2$ in a bulge ($\sim10^{-6}$) exceeds the 30 AU value ($3.29\times10^{-10}$) by $\sim10^3$–$10^4$.
* **Best separation in $p$:** B with $\rho_s=10^{-14}$–$10^{-15}$ kg/m³ and D with $a_s/a_0\ge10^3$ cleanly
  separate $p_{30}\approx3.5$–4 from $p_{\rm bulge}\approx1.0$; C inverts the ordering. However no smooth proxy
  in this family passes all three scales including the bulge criterion: the residual regression is caused by
  the shared $\phi(a)$ factor at $a\gg a_0$ (even $p=1$ gives $\phi\le0.5$), not by the density proxy.
  Bullet passes 9/9 (offsets 0.39–0.70 kpc, $\phi_{\rm gas}\approx(2.9$–$4.1)\times10^{-4}$).

### G26b_PhiInnerAsymptoteCheck

**Task 1 — direct G13 vs $\phi(a)$ boost comparison.** G13 baseline:
$g_{\rm obs}/g_{\rm bar}=\mu^{-1}(x)=1/2+\sqrt{1/4+1/x}$ ($x=a_N/a_0$); the model uses
$1+\phi(x)(\mu^{-1}-1)$ with $\phi=[1+x^p]^{-1}$. For $D_{a=10^4}$:
$p_D(x)=1+3(x/10^4)/(1+x/10^4)$. For $B_{\rho=10^{-15}}$ the curve uses the representative 1 kpc bulge
density $\rho(x)=3a_0x/(4\pi G\cdot1\,\mathrm{kpc})$; actual Solar System/SPARC evaluations use the exact
proxy densities.

| x=a/a0 | regime | G13 μ⁻¹ | excess μ⁻¹−1 | D: p | φ_D | boost_D | missing excess | B: p_B | φ_B | boost_B |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 0.1 | low-a | 3.70156 | 2.70156 | 1.0000 | 0.90910 | 3.45598 | 0.24558 | 1.0000 | 0.90909 | 3.45597 |
| 0.5 | low-a | 2.00000 | 1.00000 | 1.0001 | 0.66669 | 1.66669 | 0.33331 | 1.0000 | 0.66667 | 1.66667 |
| 1 | bulge 2–50 | 1.61803 | 0.61803 | 1.0003 | 0.50000 | 1.30902 | 0.30902 | 1.0000 | 0.50000 | 1.30902 |
| 2 | bulge 2–50 | 1.36603 | 0.36603 | 1.0006 | 0.33324 | 1.12197 | 0.24405 | 1.0001 | 0.33332 | 1.12200 |
| 5 | bulge 2–50 | 1.17082 | 0.17082 | 1.0015 | 0.16633 | 1.02841 | 0.14241 | 1.0002 | 0.16662 | 1.02846 |
| 10 | bulge 2–50 | 1.09161 | 0.09161 | 1.0030 | 0.09034 | 1.00828 | 0.08333 | 1.0004 | 0.09083 | 1.00832 |
| 30 | bulge 2–50 | 1.03229 | 0.03229 | 1.0090 | 0.03132 | 1.00101 | 0.03128 | 1.0013 | 0.03213 | 1.00104 |
| 100 | outer disk | 1.00990 | 0.00990 | 1.0297 | 0.00865 | 1.00009 | 0.00982 | 1.0042 | 0.00971 | 1.00010 |
| 1e3 | outer disk | 1.00100 | 0.00100 | 1.2727 | 0.00015 | 1.00000 | 0.00100 | 1.0412 | 0.00075 | 1.00000 |
| 5.49e4 | 30 AU | 1.00002 | 0.00002 | 3.5378 | ~0 | 1.00000 | 0.00002 | 2.2990 | ~0 | 1.00000 |

* **Divergence:** in the bulge-core range $x=2$–$30$, $\phi$ removes 67 % of the G13 excess at $x=2$
  (boost `1.12197` vs `1.36603`), 83 % at $x=5$, 91 % at $x=10$, and 97 % at $x=30$ (boost `1.00101` vs
  `1.03229`). This missing inner boost is the source of the bulge regression.

**Task 2 — smooth inner-asymptote variants** (fixed $D_{a=10^4}$ proxy, $q(R)$, $\phi(a,T)$; G13 baseline
median/mean `11.34991/37.49756`, bulge(32) `32.134/57.247`, bulge-less(139) `9.357/32.951`,
UGC02953/67/2487 `169.6/185.2/252.3`):

| variant | φ30 | SPARC med/mean | med fRMS | bulge med/mean | bulge-less med/mean | UGC02953/67/2487 χ² | Bullet off [kpc] | φ_gas(T5) | M/Mbar L/R | S / G_o / G_b / B | strict |
|---|---:|---:|---:|---:|---:|---|---:|---:|---|---|---|
| baseline_G26_D_a1e4 | 1.706e-17 | 9.3736 / 38.8238 | 0.1643 | 37.40 / 88.57 | 8.10 / 27.37 | 537.8 / 399.4 / 411.0 | 0.70 | 2.902e-4 | 4.35 / 3.92 | T/F/F/T | F |
| RAR_literal | 0.000e+0 | 141.7692 / 1054.3256 | 0.6226 | 103.40 / 460.00 | 158.15 / 1191.15 | 494.9 / 259.5 / 665.0 | 2.55 | 4.104e-4 | 5.42 / 4.72 | T/F/F/F | F |
| **G13_cutoff_X10_s3** | 6.040e-12 | 11.3499 / **37.3611** | 0.1840 | 31.75 / **56.74** | 9.36 / 32.90 | 171.2 / 184.7 / 252.4 | 1.29 | 4.485e-4 | 5.56 / 4.98 | **T/T/T/T** | **T** |
| G13_exact_X100_s4 | 1.100e-11 | 11.3499 / 37.4975 | 0.1840 | 32.13 / 57.25 | 9.36 / 32.95 | 169.6 / 185.2 / 252.3 | 1.29 | 4.485e-4 | 5.56 / 4.98 | T/T/T/T | T |
| power_alpha_0.50 | 4.130e-9 | 9.9738 / 35.9273 | 0.1728 | 25.89 / 68.57 | 8.36 / 28.41 | 352.6 / 290.8 / 330.5 | 0.92 | 3.608e-4 | 4.89 / 4.39 | T/T/F/T | F |
| power_alpha_0.75 | 2.654e-13 | 9.6570 / 37.0223 | 0.1688 | 34.59 / 78.00 | 8.19 / 27.59 | 446.4 / 345.7 / 370.6 | 0.79 | 3.236e-4 | 4.61 / 4.14 | T/T/F/T | F |

* **Winner:** `G13_cutoff_X10_s3`, $\phi=[1+(x/10)^3]^{-1}$, is the only shape that **clears the bulge target**
  (bulge mean `56.74 < 57.25`, median `31.75 < 32.13`), improves the overall mean (`37.3611 < 37.4976`) and
  median (`11.3499` vs `11.34991`), keeps Solar System at $\phi(30\,\rm AU)=6.04\times10^{-12}<10^{-6}$,
  restores the outlier galaxies close to G13 (`171.2/184.7/252.4`), and passes Bullet (offset `1.29 kpc`,
  $\phi_{\rm gas}=4.49\times10^{-4}$, $M_{\rm lens}/M_{\rm bar}=5.56/4.98$). It passes strict S/G/B.
* **Literal RAR** fails catastrophically (median `141.77`, mean `1054.33`): $\phi_{\rm RAR}>1$ at $x<1$
  overboosts low-acceleration disks and exceeds the physical condensate range.
* **Exact G13 matching** (`X=100,s=4`) reproduces the G13 baseline (bulge mean `57.25`, no median
  improvement) while passing Solar/Bullet: matching G13 exactly solves the regression by removing the
  screening but does not improve the median.
* **Power-law softened shapes** ($\alpha=0.50,0.75$) pass Solar/overall/Bullet and improve the overall median
  (`9.974/9.657`) and mean (`35.927/37.022`), but bulge means `68.57/78.00` remain above G13 `57.25`; they
  do not clear the bulge target.

### G27_GraphConductanceOpticalIndex

**Task 1 — discrete graph conductance and effective optical index.** Cubic lattice graph (spacing $h$) with
node clock rate $\alpha_i=\sqrt{1-2U_i}$, $U_i=|\Phi_i|/c^2=(GM/c^2)/r_i$; edge conductance
$G_{ij}=G_0(\alpha_i\alpha_j)^q$ ($q=2$ for two time-budget capacities per edge), node capacity $C=1$,
vacuum $G_0=1/h^2$ so $c_0=h\sqrt{G_0/C}=1$. The discrete graph wave operator
$C u_{tt}=\sum_j G_{ij}(u_j-u_i)$ is applied to a plane wave via the six-neighbor Laplacian stencil; phase
speed $v=\omega/k$, effective index $n_{\rm eff}=c_0/v=k/\omega$ (no $1+2|\Phi|/c^2$ inserted). Weak-field
linear fit $n_{\rm eff}=\text{intercept}+k_{\rm fit}U$ over $r/(GM/c^2)=1000,2000,5000,10000$
($U=10^{-4}$–$10^{-3}$), fixed physical $k_0=0.5$:

| h | k_fit axis | k_fit diagonal | intercept | fit RMS | max\|res\| | k_fit−2 | anisotropy (U=1e-3) |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 0.20 | 2.005326 | 2.004769 | 1.0004161 | 3.273e-7 | 5.260e-7 | 5.326e-3 | 2.778e-4 |
| 0.10 | 2.004700 | 2.004560 | 1.0001035 | 3.272e-7 | 5.259e-7 | 4.700e-3 | 6.945e-5 |
| 0.05 | 2.004543 | 2.004508 | 1.0000253 | 3.272e-7 | 5.258e-7 | 4.543e-3 | 1.736e-5 |

* **Emergent:** the discrete graph Laplacian yields $n_{\rm eff}\approx1+2U$ at leading weak-field order:
$k_{\rm fit}=2.0053\to2.0047\to2.00454$ under $h\to h/2\to h/4$, intercept $\to1$, residual RMS
$3.27\times10^{-7}$; the anisotropy (diagonal vs axis-aligned speed) scales $\propto h^2$:
$2.78\times10^{-4}\to6.95\times10^{-5}\to1.74\times10^{-5}$ (ratio $\approx4$ per refinement).
* **Free input:** the conductance exponent is not derived. At the finest $h=0.05$, $q=1,2,4$ gives
$k_{\rm fit}=1.00171,2.00454,4.01359$: $k_{\rm fit}\approx q$. Schwarzschild's coefficient 2 requires the
input $q=2$; the graph derivation produces the dispersion coefficient once $q$ is chosen, not $q$ itself.

**Task 2 — conductance saturation vs G26b cutoff.** Rule
$S_{\rm sat}(x)=[1+(x/g_c)^s]^{-1}$ with $x=a/a_0$, $s\in\{1,2,3\}$, $g_c/a_0\in\{1,3,10,30\}$;
target is G26b $\phi(x)=[1+(x/10)^3]^{-1}$ on 241 log-spaced points $x\in[0.1,10^5]$.

| response | best (X_eff, s_eff) | RMS vs G26b | verdict |
|---|---|---|---|
| conductance ratio $S_{\rm sat}$ | (10.0000, 3.0000) | 2.92e-10 | exact only at the input $(g_c/a_0,s)=(10,3)$; free parameters by construction |
| raw speed ratio $\sqrt{S_{\rm sat}}$ at $s=3,g_c/a_0=10$ | (10,3) | 7.392e-2 | graph propagation response does not match |
| free fit of speed response $[1+(x/X)^s]^{-1/2}$ | (7.4149, 4.1014) | 8.495e-3 | different power law: needs $s_{\rm eff}>3$ and shifted $X$ |

* **Verdict:** the graph Laplacian genuinely generates the weak-field optical coefficient $k=2$ **given**
the edge rule $G_{ij}\propto(\alpha_i\alpha_j)^2$; the exponent $q=2$ remains a free model input (and the
exact $n_{\rm iso}$ functional form / strong-field behavior is not recovered). Nonlinear conductance
saturation can represent the G26b cutoff only if its input parameters are chosen as
$(g_c/a_0,s)=(10,3)$ (tautologically); the actual graph propagation speed responds as $\sqrt{S_{\rm sat}}$
(half the power-law exponent), giving a best fit at $X_{\rm eff}=7.415$, $s_{\rm eff}=4.101$ with residual
RMS $8.50\times10^{-3}$. The saturation rule therefore does not derive the G26b cutoff; it can approximate
it only with a different effective exponent and free scale.

### G28_TimeDependentDiscretePoisson

**Setup.** Dimensionless $U=|\Phi|/c^2$ ($c_0=1$, $GM/c^2=1$) evolved with
$U_{tt}+\gamma U_t-\nabla_h^2U=(4\pi G/c^2)\rho$; explicit leapfrog/Verlet, CFL-safe.

**Task 1a — static radial finite-volume relaxation** ($R=20$, $\gamma=0.1$, $T=200$, source mass in cell 0,
outer asymptotic gauge $U+RU'=0$):

| h | N | rel L2 vs 1/r | max\|time-direct\| | normalized residual | U(r~1) |
|---:|---:|---:|---:|---:|---:|
| 0.4 | 50 | 7.837e-3 | 1.008e-5 | 7.780e-6 | 0.98889 |
| 0.2 | 100 | 2.326e-3 | 1.593e-5 | 9.585e-6 | 1.10740 |
| 0.1 | 200 | 1.116e-3 | 2.805e-5 | 9.611e-6 | 0.95207 |

* The damped solver relaxes to the direct static discrete Poisson solution (max difference $\le2.8\times10^{-5}$)
  and converges toward $U_{\rm stat}=GM/(c^2r)$ under refinement (rel L2 decreases as $h\to h/2\to h/4$).

**Task 1b — causal wave front** (3D cubic $51^3$, $h=0.2$, $dt=0.1$, CFL $0.5\le1/\sqrt3$, point source
switched on at $t=0$, arrival = first crossing of $0.5\max|U|$):

| direction | radius | arrival | front speed | peak amp |
|---|---:|---:|---:|---:|
| axis | 2.0 | 2.1 | 0.9524 | 0.6165 |
| axis | 3.0 | 3.1 | 0.9677 | 0.4140 |
| axis | 4.0 | 4.2 | 0.9524 | 0.3099 |
| diag | 2.078 | 2.2 | 0.9448 | 0.9655 |
| diag | 3.118 | 3.3 | 0.9448 | 0.6682 |
| diag | 4.157 | 4.3 | 0.9667 | 0.4763 |

* Mean front speeds: axis `0.95750`, diagonal `0.95208`, anisotropy $\Delta c/c=5.679\times10^{-3}$;
  the signal speed matches $c_0=1$ within lattice/dispersion resolution (no instantaneous action).

**Task 2 — moving-source retardation** (periodic 1D chain, $N=512$, $L=40$, Gaussian $\sigma=0.8$ zero-mean
source, steady comoving discrete DFT profile
$[(1-v^2)(4/h^2)\sin^2(kh/2)-i\gamma v\sin(kh)/h]U_k=S_k$):

| v/c | v [km/s] | γ | lag [length] | lag/σ | peak U |
|---:|---:|---:|---:|---:|---:|
| 1e-3 | 299.8 | 0 | 0 | 0 | 6.0609 |
| 1e-3 | 299.8 | 0.5 | −0.00319 | −0.0040 | 6.0608 |
| 1e-3 | 299.8 | 1.0 | −0.00638 | −0.0080 | 6.0607 |
| 1e-2 | 2997.9 | 0 | 0 | 0 | 6.0615 |
| 1e-2 | 2997.9 | 0.5 | −0.03188 | −0.0399 | 6.0571 |
| 1e-2 | 2997.9 | 1.0 | −0.06376 | −0.0797 | 6.0457 |
| 1e-1 | 29979.2 | 0 | 0 | 0 | 6.1221 |
| 1e-1 | 29979.2 | 0.5 | −0.31104 | −0.3888 | 5.7524 |
| 1e-1 | 29979.2 | 1.0 | −0.56673 | −0.7084 | 4.9416 |

* $\gamma=0$ gives a symmetric steady retarded profile (zero peak lag); damping produces a lag behind the
  source scaling approximately linearly in $\gamma v$. At Bullet velocity $v/c=10^{-2}$ the lag is only
  $0.032$–$0.064$ length units versus $\sigma=0.8$ (4–8 % of source width) — far too small to explain the
  $\sim200$ kpc G21 offset. The discrete PDE is linear and translation-invariant: finite propagation speed
  and damping produce standard retardation/viscous lag only, with **no emergent MOND/G26b radial cutoff**.
* **Emergent vs input:** causal finite-speed propagation, static $1/r$ relaxation, lattice anisotropy
  $\Delta c/c\propto h^2$ and the linear $\gamma v$ retarded lag are genuine properties of the discrete
  time-dependent PDE; the damping $\gamma$, source profile, periodic 1D geometry and the overall linearity
  (no nonlinear backreaction or $\phi(a)$ phase switch) are model inputs. No $O((v/c)^5)$ radiation reaction
  arises from the linear wave solver (still open, G32).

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

1. **The kinetic-energy closure $\tfrac12 v^2=\Phi$ is conditional (G03).** It follows from the local
   Euler/energy law $dW/dr=2\,d\Phi/dr$ — i.e. the identification "flow acceleration equals the
   gradient of $\Phi$ with unit coupling" — **and** the boundary condition $v(\infty)=0$ (asymptotic
   flatness). G03 integrates that ODE from the solved $\Phi$ and reproduces $W/(2\Phi)=1$ to
   $3.9\times10^{-7}$, but the boundary study shows that $v_\infty^2=c_0\neq0$ changes the horizon,
   $r_{\rm ph}$, $b_c$ and the deflection.
2. **The Poisson source charge $Q=4\pi GM$ is put in by hand** as a point charge on one cell. The
   mass→flux coupling is not derived, and the linear equation itself is postulated, not obtained from
   a discrete action. → G09.
3. **Self-gravity of the field energy needs a new length scale $r_0$ and a coupling $\lambda$
   (G02, G04).** For a point source no continuum limit exists (amplification $\propto\lambda/h$,
   no fixed point for $\lambda/h\gtrsim3$). With a regularized uniform sphere of radius $r_0$ the
   fixed point exists, **converges under grid refinement** for $r_0\ge2h$ and matches
   $1/(1-\lambda M/(2r_0))$ to $0.6\%$ — but $r_0$ (source size) and $\lambda$ (field-energy coupling)
   are free inputs, and the runaway threshold is not the analytic one ($\lambda_c\approx6.2$–$6.4$ at
   $r_0=2\,r_s$ vs $2r_0/M=8$; the effective coefficient rises from 0.51 to 0.64).
4. **The graph discretization is a numerical scaffold.** The exponential shell grading, the Fibonacci
   point count $N=\mathrm{round}(4\pi r^2/h^2)$, the conductance $c=Nh$ and the axisymmetric mesh are
   discretization choices (as in the AT audit G_103, the ring is classified as a discretization, not
   physics). The continuum limit is $\Phi(r)=Q/(4\pi r)$.
5. **The river metric is emergent in form, assumed in its ingredients (G04).** The Unruh (acoustic)
   construction applied to the solved flow derives $g_{00}=-(c^2-v^2)$, $g_{0r}=+v$, $g_{rr}=1$ — the
   $c\pm v$ null cone, the redshift $\sqrt{1-v^2}$, the horizon and the Shapiro delay — so the GP form
   is no longer simply postulated. But the acoustic construction still assumes a constant local signal
   speed $c$, an irrotational radial flow $\mathbf v=-v(r)\hat r$, and that the same flowing medium is
   the one in which the waves propagate. An optical metric built directly from the graph conductances
   (no medium interpretation) → G10.
6. **Multi-body non-linearity is still model-level.** G02 shows the discrete Poisson equation is
   exactly linear (superposition residual $2.7\times10^{-14}$); the only nonlinear term tested (the
   field energy) leaves the $1/r$ law intact while rescaling the mass, and requires the
   regularisation $r_0$ of item 3.
7. **Rotation is phenomenological (G06).** The tangential flow is put in by hand (irrotational vortex
   v_phi = L/r or the Kerr-matched v_phi = r omega_Kerr); it is not derived from the graph conductances.
   A discrete twist current from the graph primitives is open. → G30.
8. **No discrete action / actualization rule** connecting the graph to AT's Difference–Actualization–
   Spectrum primitives; the "update step" of the discrete dynamics is not derived either.
9. **One-way light-speed asymmetry is coordinate-level.** In the GP river — and in the acoustic
   metric derived from the solved flow (G04: $c\pm v$ coordinate speeds, round trip exactly $c$ at
   every sampled radius, horizon at $0.999973\,r_s$) — the local one-way speeds differ, but the round
   trip is exactly $c$; no synchronization-independent one-way asymmetry exists in this construction
   (consistent with the AT G_123 audit: one-way is COORDINATE, round trip symmetric).
10. **Echoes are not a prediction of the G04 core (G05).** For $r_0<1.5\,r_s$ the G04 core keeps a
    horizon inside the core (G04), so the time-domain wave is absorbed as in GR — no echo train
    ($\max|D|=6.0\times10^{-9}$ for $r_0=1.001$). Echoes appear only if an extra reflecting surface is
    assumed at $r_0$; then the echo delay tracks the tortoise round trip
    $2\int_{r_0}^{r_{\rm ph}}dr/(1-v^2)$ with a constant Wigner offset $\sim1$–$2$ (differences across
    $r_0$ match to 3 %, log-divergence slope $-2.17$ vs $-2$), amplitude ratio $\sim0.60$ ($\ell=2$).
    The horizonless $r_0=2\,r_s$ core reflects the wave promptly (1.58×/3.77× the GR ringdown, no echoes).
11. **The rotating acoustic vortex is not Kerr (G06).** An irrotational vortex $v_\varphi\propto1/r$ gives
    frame dragging $\Omega=L/r^2$ vs Kerr's $\omega\sim2Ma/r^3$ (ratio $=r/r_s$: 10.0 at $10\,r_s$) and
    overestimates the Sagnac delay by the same factor; matching Kerr's frame dragging requires vorticity
    ($\omega_z\propto-2Ma/r^3\ne0$). The Kerr-matched profile reproduces $\omega_{\rm Kerr}$ exactly and
    the Sagnac delay to $<0.3\%$ at $10M$ ($\chi=0.5$), but the acoustic horizon stays at $r_s$ (Kerr's
    $r_+$ shrinks), the equatorial ergosphere lies outside $r_s$ and grows with spin (Kerr: at $r_s$), and
    the prograde photon sphere is displaced outward (up to $+54\%$ in $r_{\rm ph+}$ at $\chi=0.9$). The
    rotation sector is therefore phenomenological, not derived from the graph primitives.
12. **The two-body sector is Newtonian and a naive retarded flux is unstable (G07).** The flow-metric
    test-particle precession equals exact Schwarzschild to $<5.3\times10^{-5}$ and the $1/[a(1-e^2)]$
    scaling holds asymptotically, but the two-body force is the *instantaneous linear superposition*
    (Newtonian): Kepler III, COM and $E$, $L$ conservation hold, yet there is no 1PN/self-gravity
    dynamics (G02/G04 showed the field-energy term needs a new scale $r_0$). Replacing the instantaneous
    position by the retarded one ($c_{\rm flux}=c$, no aberration cancellation) produces an outspiral
    ($a:20\to92\,r_s$ in 10 orbits), energy/angular-momentum growth and — for unequal masses — a COM
    drift (6.27), i.e. it violates momentum conservation and solar-system stability. A viable
    emergent gravity needs the velocity-dependent momentum coupling that cancels the $O(v/c)$ tangential
    force; none of the surviving AT/Gflux primitives supplies it.
13. **The minimal aberration cancellation is a velocity (and acceleration) dependent packet (G08).**
    Extrapolating the retarded partner position linearly ($\mathbf r_{\rm ret}+\mathbf v_{\rm ret}\Delta t$)
    cancels the $O(v/c)$ aberration — $F_t/F_r: 8.2\times10^{-2}\to6.4\times10^{-4}$, one-orbit drift
    $+91\%\to+0.76\%$ — and leaves an $O((v/c)^3)$ tangential residual (slope 2.98/2.93; the $O(v/c^2)$
    residual is radial on a circular orbit). The quadratic extrapolation ($+\tfrac12\mathbf a_{\rm ret}\Delta t^2$)
    only halves that residual and flips its sign (slow inspiral, $-0.41\%$/orbit), though it restores
    momentum conservation (COM drift $6.26\to0.029$). None of these reaches GR's $O((v/c)^5)$ quadrupole
    level: a consistent Gflux flux packet must carry at least position + velocity + acceleration and, for
    solar-system-grade stability, the full retarded field structure — an assumption not contained in the
    primitive 1/0 flux picture.
14. **The one-way $c\pm v$ delay is a kinematic rescaling, not an aberration cure (G08b).** Replacing the
    flat delay $\Delta t=r/c$ by the river-flow delay $\int ds/(c+\mathbf v_{\rm flow}\cdot\hat{\mathbf s})$
    (G04 core $r_0=2\,r_s$; equal masses $+11.9\%$, unequal $-15.1\%$ light$\to$heavy and $+54.2\%$
    heavy$\to$light, direction-dependent and $\pm\sqrt d$ for unequal masses) multiplies each body's
    residual by $(\Delta t_{\rm asym}/\Delta t_{\rm flat})^p$, $p=1$ (naive) or $3$ (linear, accel),
    verified to $<1\%$ in all six mode/case combinations: it neither cancels nor creates aberration.
    Equal masses: every residual grows ($\times1.11$ naive, $\times1.35$ linear/accel); unequal masses:
    the heavy body's residual shrinks ($\times0.85$) while the light body's grows ($\times1.54$–$3.65$) and
    the relative drift grows $+16\%$–$+110\%$ (COM drift improves, $6.26\to4.39$). The power-law orders
    ($\epsilon^1$, $\epsilon^3$, $\epsilon^3$) are unchanged — the slopes sharpen by exactly
    $p\cdot d\ln(\Delta t/d)/d\ln\epsilon$ ($1.020/2.977/2.991\to1.087/3.169/3.187$) because the
    fractional delay decays with $d$ — so the one-way asymmetry adds only a Shapiro-like timing shift and
    does not repair the missing velocity/acceleration (and field) dependence of G08.
15. **The 1PN two-body sector is a tensor (velocity-dependent) structure, not a scalar retarded potential
    (G09).** The EIH 1PN equations of motion (verified to be the Euler–Lagrange acceleration of the harmonic
    1PN Lagrangian to $10^{-12}$) reproduce the 1PN precession $3\pi r_s/[a(1-e^2)]$ to 1.1 % at $20\,r_s$
    and 0.1 % at $50$–$100\,r_s$, conserve the 1PN Noether charges to the $O((v/c)^2)$ truncation residual,
    and remove every $O(\epsilon)$ / $O(\epsilon^3)$ aberration residual of G08 (circular-orbit drift
    $2.7\times10^{-12}$ vs $0.91$ / $7.6\times10^{-3}$ / $-4.1\times10^{-3}$). The term ablation shows the
    gravitomagnetic ($g_{0i}$) velocity-difference term $(v_i-v_j)(4\,n\!\cdot\!v_i-3\,n\!\cdot\!v_j)$ is
    *essential* — without it the apsidal advance changes sign ($-0.113$ vs $+0.486$) and $|\dot P|$ rises 3.9×
    — and the $4\,\mathbf v_i\!\cdot\!\mathbf v_j$ part carries 40 % of the precession. **But the 1PN sector is
    assumed, not derived from the Gflux flux primitives**: the EIH/Lagrangian is imported from GR's PN
    expansion (harmonic gauge, including the $g_{00}$, $g_{0i}$, $g_{ij}$ 1PN terms), the velocity-dependent
    coupling has no derivation from the graph Laplacian / flux rules, and it still cannot reach the observed
    $O(\epsilon^5)$ radiation-reaction order — which needs a dynamical field equation (G11). A viable
    emergent gravity must therefore derive (or at least motivate) the gravitomagnetic $g_{0i}$ sector from its
    primitives — G30 (vorticity/twist current) and G31 (discrete action) are the open items; the dynamical field
    equation is G28 (G28 now implements the linear time-dependent discrete wave/Poisson solver; the nonlinear
    metric and $O((v/c)^5)$ radiation reaction remain open, G32).
16. **Quantum mechanics on the Gflux flow graph works and has no UV divergence to cure (G10).** A
    Crank–Nicolson Schrödinger evolution with $V_{\rm eff}=m\Phi=-\tfrac12mv^2$ from the G03 flow is exactly
    unitary ($\big|\|\psi\|^2-1\big|=6\times10^{-15}$, energy drift $10^{-15}$), obeys Ehrenfest
    ($|\langle r\rangle-r_{\rm cl}|=3.5\times10^{-5}=1.4\times10^{-4}$ of the displacement,
    $\dot{\langle p\rangle}=-\langle V'\rangle$ to 0.2 %) and reproduces the COW phase
    $-mg\Delta hT/\hbar$ to 0.18 % ($r=20\,r_s$) / 0.008 % ($r=60\,r_s$), linear in $\Delta h$ and $T$ —
    but this is **quantum mechanics in a fixed Gflux potential**, not a derivation of the potential or of
    $\hbar$ from the flux primitives (the potential is the G03/G04 flow, inserted by hand; the quantum
    commutator structure is assumed). The ground-state study refutes the expected UV divergence: the
    Coulomb ground state is the finite hydrogen value $-m(GMm)^2/(2\hbar^2)$ on the 3D finite-volume shell
    graph and on the 1D chain as $r_0\to0$; the G04 core shifts $E_0$ by $O(r_c/a_B)$ only. A divergence
    $\propto-1/r_0$ appears only for the *naive* unweighted Laplacian on the geometrically graded graph
    (not $-\nabla^2$), and a fixed core radius $r_c$ bounds it at $-3GMm/(2r_c)$. What remains open: a
    derivation of the quantum dynamics from the flux primitives (the Hilbert-space structure and $\hbar$ are
    imported), and the optical metric from the graph conductances (G27 derives the weak-field slope only with
    a free conductance exponent; the scalar-field optical medium itself, with exact isotropic $n(r)$ matching GR
    deflection/Shapiro/photon sphere, is G17).
17. **The area law is a property of the lattice spacing, and the backreaction is semiclassical (G11).**
    On the G01 graded shell graph ($h_k\propto r_k$) the horizon cut has a *constant* number of edges
    ($N_{\rm cut}=4\pi/ds^2$, slope 0.0000) and a conductance $\propto r_h$ (slope 1.0012) — no area law;
    only a uniform (Planck-like) spacing gives $N_{\rm cut}$ and $\sum G$ with slope 2.0000 (and interior
    nodes slope 3.0003). The Gaussian vacuum entanglement entropy across the cut, computed from the
    correlation matrix, is $0.319$ per radial channel (constant, translation-invariant) for the uniform
    lattice → capacity entropy slope 2.010, while on the graded lattice it decreases with $r_h$
    ($0.612\to0.274$) and the capacity entropy slope is $-0.384$. The Schrödinger–Newton soliton is regular
    at $r=0$ without a cutoff, reproduces $\mu=-0.1647$ (literature $\approx-0.163$), $R_{90}/L=6.77$ and
    $E/(G^2m^5)=-0.0547$ with the analytical scaling $R\propto\hbar^2/(Gm^3)$ (slope 1.0016); the breathing
    evolution conserves the norm to $1.5\times10^{-13}$ and the energy to $2.8\times10^{-5}$ (∝ $\Delta t$).
    Not derived: $\hbar$, the Born rule, the quantum state, the entropy formula, and any quantisation of the
    metric — the backreaction is the semiclassical (Schrödinger–Newton) coupling, not quantum gravity.
18. **The time-deficit field $\alpha(r)$ alone is not yet a metric (G12).** Taking a fraction
    $1-\alpha(r)=1-\sqrt{1-r_s/r}\approx GM/(rc^2)$ from the local time budget reproduces the Newtonian radial
    free fall ($a/a_N=1/\alpha^2\to1$, error $10^{-4}$ at $10^4\,r_s$), the weak-field COW phase and Ehrenfest
    theorem (via $m(\alpha-1)$, residual $0.2\%$), $1\times$ the Soldner light deflection ($r_s/b$, ratio to full
    GR $0.500049$ at $b=1000\,r_s$) and $0.670161$ of the Schwarzschild perihelion precession at $a=50\,r_s$
    (analytic PPN limit $2/3$ for $\beta=\gamma=0$). **It is missing the spatial stretching factor**
    $g_{rr}=1/\alpha^2$: that supplies the second factor of 2 in light bending and the remaining $\approx1/3$
    of the perihelion precession. The time budget is thus a compact account of the *clock* sector
    (Newtonian gravity and quantum phase), not of curved space; the spatial factor is a separate input, and
    neither it nor $\alpha(r)$ is derived from the Gflux flux primitives.
19. **The IR extensions are empirical and not solar-system-safe in relative terms (G13).** On the real SPARC
    sample the zero-parameter Newtonian/G12 model has median $\chi^2/\text{dof}=85.65$ (mean 379.47) and an outer
    $V_{\rm obs}/V_{\rm bar}$ median 2.022; the MOND-like floor $a_0=1.2\times10^{-10}$ m/s² improves this to
    median 11.35 (mean 37.50), and a simple Verlinde-style profile to median 15.57 (mean 58.94). The SPARC BTFR
    slope is 3.558 (scatter 0.229 dex, $n=87$) versus the theoretical 4 (synthetic sweep: 4.000000). **However:**
    (i) the MOND floor does **not** satisfy a relative $10^{-8}$ solar-system safety test: its additive
    correction is $a_0=1.2\times10^{-10}$ m/s² (absolute $<10^{-8}$) but relative $2.02\times10^{-8}$ at 1 AU and
    $1.82\times10^{-5}$ at 30 AU; the Verlinde-style profile is much worse ($1.38\times10^{-4}$ / $4.15\times10^{-3}$);
    (ii) on Coma a single $a_0$ leaves a factor 1.41 missing at the $R=1$ Mpc benchmark and **2.86** at the
    member $R_{90}=2.02$ Mpc — the classic factor ~2–3 cluster residual; (iii) the IR floor, Verlinde profile and
    fixed $M/L=0.5/0.7$ are phenomenological inputs, not derived from the Gflux flux primitives, and Coma is not
    present in the ACCEPT Chandra sample (the check uses member kinematics + the hydrostatic benchmark).
20. **A static IR optical field fits the Pantheon+ Hubble diagram as well as $\Lambda$CDM, but cannot pass the
    Tolman test without spatial geometry (G14).** On 1701 Pantheon+SH0ES SNe Ia (diagonal uncertainties only;
    1543 unique CIDs; 210 at $z>0.5$), flat $\Lambda$CDM gives $\chi^2/$dof $=745.40/1699=0.4387$,
    $H_0=72.97$, $\Omega_m=0.351$; a static-space Gflux IR optical field
    $d_L=(c/H_0)\ln(1+z)(1+z)[1+\beta z/(1+z)]$ gives $\chi^2/$dof $=745.91/1699=0.4390$ with $H_0=72.72$,
    $\beta=0.193$ ($\Delta\chi^2=0.51$ for the same $k=2$, $\Delta$AIC $=0.51$), far better than static global
    clock drift ($\chi^2/$dof $=839.29/1700=0.4937$, $\Delta\chi^2=+93.9$) and simple tired light
    ($2580.33/1700=1.5178$, $\Delta\chi^2=+1834.9$). **However** the IR-field ansatz is phenomenological
    ($\beta$ is a free saturation parameter), uses diagonal errors only, and in static space leaves
    $d_A=d_c$ so its Tolman surface-brightness scaling is $(1+z)^{-2}/F^2$, not the observed $(1+z)^{-4}$;
    simple tired light additionally predicts no $(1+z)$ light-curve time dilation. The Hubble diagram alone
    therefore cannot distinguish the static optical-field parameterization from expansion; the Tolman and
    time-dilation tests remain the discriminators, and the field is not derived from the Gflux primitives.
21. **The hybrid EdS + Gflux time-deficit fit mimics $\Lambda$CDM on $\mu(z)$ but has an age problem and a
    Tolman deviation (G15).** On Pantheon+ (1701 SNe, diagonal errors), matter-only EdS fails
    ($\chi^2/$dof $=1413.52/1700=0.8315$, $H_0=67.47$); adding $\gamma z/(1+z)$ gives
    $\gamma=+0.547$, $H_0=73.16$, $\chi^2/$dof $=746.61/1699=0.4394$ — only $\Delta\chi^2=+1.205$ above flat
    $\Lambda$CDM ($745.40/1699=0.4387$) at the same $k=2$. But (i) the EdS geometry age is $9.662$ Gyr
    ($8.910$ Gyr for the hybrid at $H_0=73.16$) versus $12.358$ Gyr for $\Lambda$CDM — the classic EdS age
    problem unless the clock-rate drift also changes integrated cosmic time; (ii) the nonzero $\gamma$
    multiplies the Tolman law by $F(z)^{-2}$ ($0.617$ at $z=1$, $0.537$ at $z=2$ for hybrid EdS;
    $1.114$ / $1.156$ for $\Lambda$CDM$+\gamma$); (iii) adding $\gamma$ on top of $\Lambda$CDM gives
    $\gamma=-0.105$ with $\Delta\chi^2=-0.338$, penalized by AIC ($+1.662$) and BIC ($+7.101$) as redundant
    with $\Omega_\Lambda$. The Gflux time-deficit parameterization is therefore not required by the Hubble
    diagram, and the hybrid EdS version is already strained by the age and Tolman tests.
22. **A single scalar optical index reproduces the entire GR light sector, but its microscopic origin is still
    an assumption (G17).** In isotropic Schwarzschild coordinates the index
    $n_{\rm iso}(r)=(1+r_s/4r)^3/(1-r_s/4r)\approx1+r_s/r$ gives, through Fermat geodesics of $n^2\delta_{ij}$,
    the exact GR deflection ($0.002002951$ vs GR $0.002002951$ at $b=1000\,r_s$; iso/Soldner $2.00295$,
    time/iso $0.500049$), the exact logarithmic Shapiro delay (round-trip/GR $1.000124$ at $b=1000$, $1.000905$
    at $b=100$; time-deficit $0.5001/0.5008$), the isotropic photon sphere $0.9330127\,r_s$ and
    $b_{\rm crit}=2.5980762\,r_s$. A smooth finite-capacity core
    $n_{\rm sat}=(1+x)^3/[\sqrt{(1-x)^2+(r_0x)^2}(1+(r_0x)^2)]$ ($x=r_s/4r$) keeps the weak-field coefficient
    and shifts $b_{\rm crit}$ by $-1.4\times10^{-5}$ ($r_0=0.01$), $-0.139\%$ ($r_0=0.1$) and $-3.74\%$
    ($r_0=0.5$), with finite $n(0)$. The optical-medium construction is therefore a complete *phenomenology* of
    the light sector from one scalar field, but it assumes the functional form of $n(r)$ (the GR isotropic
    index); G27 derives the weak-field coefficient $k=2$ from a discrete conductance graph only after choosing
    the free edge-conductance exponent $q=2$, so the exact functional form is still a model input.
23. **The Bullet Cluster lensing peaks cannot be moved to the galaxies by a local IR boost of the baryons
    (G18).** In the 2D projected Plummer toy model, the baryonic convergence peaks at $-201.16/+149.71$ kpc
    (on the gas, $198.8$–$200.3$ kpc from the galaxy peaks); the MOND-like boost
    $\mu^{-1}=1/2+\sqrt{1/4+a_0/a_N}$ multiplies the peak convergence by 1.77–1.95 and the aperture lensing
    mass ratio to $1.77/1.97$, but shifts the peaks only to $-198.00/+148.00$ kpc — still $\sim202$ kpc from the
    galaxies and trapped on the gas. Only the CDM reference (collisionless halos at the galaxy peaks,
    $M_{\rm DM}=5M_{\rm bar}$) aligns the peaks to $+0.65/-0.19$ kpc of the galaxies with
    $M_{\rm lens}/M_{\rm bar}=5.77/4.59$. Caveats: the model uses smooth Plummer profiles, a fiducial
    $\Sigma_{\rm crit}$, and a scalar-sum acceleration estimate for the IR boost (avoiding the artificial
    vector-cancellation zero between the subclusters); it is a toy geometry, not a hydrodynamical simulation.
24. **The BAO cosmic ruler rejects the EdS/hybrid time-deficit shape and preserves the $\Lambda$CDM preference
    (G19).** On the 15-measurement representative BAO table ($z=0.15$–$2.33$, $r_d=147.09$ Mpc), flat
    $\Lambda$CDM gives $\chi^2=272.25/15=18.15$ with fixed $r_d$ and $\chi^2=18.12/14=1.294$ with free
    $r_d=134.50$ Mpc; EdS gives $1837.69/15=122.51$ and $325.85/14=23.275$ (free $r_d=116.25$ Mpc); the hybrid
    EdS + Gflux model with the EdS spatial ruler has the identical free-$r_d$ shape to EdS ($325.85$) and
    $\chi^2=2854.32$ fixed; rescaling $D_H\to D_H[1+\gamma z/(1+z)]$ improves free $\chi^2$ to $101.75/14=7.27$
    but distorts $F_{\rm AP}=D_M/D_H$ by $-2.8/-10.1/-14.2\%$ at $z=0.5/1.5/2.3$ (vs $+14.9/+19.4/+18.5\%$ for
    plain EdS), and BAO-fitted $\gamma$ ($+0.489$ or $-0.410$) still gives $\chi^2=98.95$ or $89.31$; the static
    Gflux IR field gives $745.50/15=49.70$ fixed and $31.22/14=2.23$ free ($r_d=125.98$ Mpc), better than EdS
    but worse than $\Lambda$CDM with AP error $+3.6/-5.9/-13.4\%$. The representative table is approximate
    (not the released covariance) and the G15 $H_0=73$ makes fixed $r_d=147.09$ Mpc a calibration mismatch
    absorbed by the free ruler; the shape failure is independent of that rescaling.
25. **The Weak Equivalence Principle emerges from the local clock rate, with only an $O(h^2)$ lattice-dispersion
    Eötvös artifact (G20).** On the discrete time-budget lattice
    $\ddot\psi_i=\alpha_i^2[\Delta_h\psi_i/h^2-\mu^2\psi_i]$ with no force law, positive-frequency packets of
    $\mu=1,2,4$ all fall at $a\approx-5.015\times10^{-7}$ m/s², matching $-\alpha\alpha'$, $-\nabla\ln\alpha$ and
    $-\nabla\Phi$ to within 0.4 % (the common finite-width curvature average is $+0.34\%$). The Eötvös
    parameter $\eta_{14}$ shrinks from $3.87\times10^{-2}$ ($h=1$) to $9.80\times10^{-3}$ ($h=0.5$),
    $2.72\times10^{-3}$ ($h=0.25$) and $9.60\times10^{-4}$ ($h=0.125$) — scaling near $h^2$ (exponent 1.85) and
    vanishing as $\mu h\to0$; finest $\eta_{12}=4.17\times10^{-4}$, $\eta_{24}=5.43\times10^{-4}$. Symplectic
    velocity-Verlet conserves canonical energy to $8.3\times10^{-4}$ at $h=1$ down to $1.9\times10^{-7}$ at
    $h=0.125$ and charge to $10^{-14}$; a massless traveling pulse propagates at $\sim1$ instead of falling.
    Caveats: the lattice is a 1D weak-field toy ($r_0=1000\,r_s$, $\sigma=50$, $T=100$), the packet is
    approximate positive-frequency, and the continuum-limit packet width effect is common but not zero; the
    WEP result is a demonstration of the clock-rate mechanism, not a derivation of the Standard Model matter
    couplings.
26. **A dynamical information field with inertia can align the Bullet Cluster peaks with the galaxies, and
    causal information delays/linearizes the two-branch probe (G21).** In the 1D G18 geometry, causal
    relaxation $\tau=L/c=0.652$ Myr tracks the gas (offset $<0.75$ kpc; $\sim200$ kpc from galaxies); slow
    relaxation $\tau=10/100/300$ Myr lags by $4.9/-6.8$ / $54.7/-57.5$ / $94.8/-98.4$ kpc from the gas;
    a collisionless comoving information component with $I_{\rm init}=5\rho_{\rm bar}$ peaks at
    $-398.71/+349.73$ kpc (within 1.3 kpc of the galaxies, $\sim200$ kpc from the gas) with
    $M_{\rm lens}/M_{\rm bar}=5.440/4.875$. In the two-branch lattice toy ($L=4,c=1$), $t_{\rm share}=2L/c=8$,
    $L/c=4$: the causal probe phase starts at $4.15\times10^{-4}$ ($t=2$), rises to $2.470$ ($t=7$) and
    $16.283$ ($t=12$), while the instantaneous mean-field is already $4.000$ at $t=2$; the causal field is
    linear in its source (residual $3.6\times10^{-14}$), whereas the instantaneous $|\psi_A+\psi_B|^2/2$ carries
    a 50 % interference cross term at the probe. Caveats: the information field, its initial $5\rho_{\rm bar}$
    normalization, and the relaxation/advection laws are postulates; the 1D Bullet model is kinematic, and the
    microscopic toy uses static branch densities and a scalar causal wave equation rather than a full
    quantum-gravity backreaction.
27. **A two-phase information field with a condensate switch can pin the Bullet Cluster peaks to the galaxies
    automatically, but the Solar-System safety depends on the transition sharpness (G22).** With
    $\phi(a,T)=1/(1+(a/a_0)^p)\cdot1/(1+(T/T_c)^q)$ and $I=(1-\phi)I_{\rm norm}+\phi I_{\rm coh}$ on the G18
    geometry, the hot central shock melts the gas ($\phi_{\rm gas}$ falls from 0.542 to 0.032 for the smooth
    $p=1,q=2$ model and from 0.912 to $10^{-4}$ for the sharp $p=4,q=6$ model over
    $T_{\rm shock}/T_c=0.5\to5$) while the cool outer galaxies remain coherent ($\phi_{\rm gal}\approx0.63$–$0.65$
    smooth, $0.91$–$0.92$ sharp); without manual decoupling the lensing peaks lock onto the galaxies within
    $+0.70/-0.11$ to $+0.64/+1.32$ kpc (smooth) and $-0.26/+0.39$ kpc (sharp), $\sim200$ kpc from the gas, with
    $M_{\rm lens}/M_{\rm bar}=4.28/3.87$–$4.37/3.98$ (smooth) and $5.19/4.60$–$5.41/4.95$ (sharp). At 1 AU
    around 1 $M_\odot$, $\phi=2.02\times10^{-8}$ (smooth) / $1.68\times10^{-31}$ (sharp); at 30 AU,
    $\phi=1.82\times10^{-5}$ (smooth) — **not** $<10^{-6}$, the same relative-safety tension as G13 — while
    sharp $p=4$ gives $1.10\times10^{-19}$. On the radial galaxy toy ($r_{50}=5.10$ kpc), smooth $p=1$ spreads
    the transition over 21.05 kpc (max curvature 1.25 km/s/kpc²), whereas sharp $p=4$ turns on over 4.15 kpc
    with a $6\times$ larger curvature kink (7.56 km/s/kpc²); both flatten to $\sim160$–$178$ km/s. Caveats: the
    smoothed acceleration field $a(x)=GM_{\rm tot}|x|/(|x|^2+R_c^2)^{3/2}$ ($R_c=400$ kpc) and $R_c$, $T_c$,
    the shock profile and the $5\rho_{\rm bar}$ coherent normalization are model inputs; the Bullet model is
    1D/kinematic and the phase switch is phenomenological, not derived from the Gflux primitives.
28. **A single smooth monotonic dynamic law $(p(\rho),q(R))$ resolves the G22 sharpness trade-off, provided the
    Solar-System density proxy is the enclosed mean density (G23).** With
    $p(\rho)=1+3x/(1+x)$, $x=(\rho/\rho_s)^\gamma$ ($\gamma=1$) and $q(R)=2+4y/(1+y)$, $y=R/50$ kpc, all three
    choices $\rho_s=10^{-20}/10^{-18}/10^{-16}$ kg/m³ satisfy all three benchmarks simultaneously:
    Solar System $p(1\text{ AU})=p(30\text{ AU})=4.0000$ and $\phi(30\text{ AU})=1.10\times10^{-19}<10^{-6}$;
    galaxy radial toy (sweet spot $10^{-18}$) gives $p\in[1.000,1.208]$, transition width $21.05$ kpc,
    $\max|d^2v/dr^2|=1.239$ km/s/kpc² (comparable to G22 $p=1$'s $1.248$ and far below $p=4$'s $7.564$) and
    flat $160.56$–$172.02$ km/s; Bullet Cluster peaks lock to galaxies within $0.70$ kpc ($\sim200$ kpc from
    gas), $p_{\rm gas}\approx1.00$–$1.17$, $p_{\rm gal}\approx1.00$–$1.07$, $q_{\rm gas}=5.20/5.00$,
    $q_{\rm gal}=5.56/5.50$, $\phi_{\rm gas}(T_5)\approx3\times10^{-4}$ (clean melting),
    $\phi_{\rm gal}\approx0.64$–$0.66$, and $M_{\rm lens}/M_{\rm bar}=4.354/3.923$. Both $p(\rho)$ and $q(R)$
    are strictly monotonic (`True/True`). The clean separation works because the enclosed mean density
    ($\bar\rho\sim10^{-9}$–$10^{-4}$ kg/m³ at 30–1 AU) is many orders above $\rho_s$, while galaxy/cluster
    densities ($\lesssim10^{-19}$–$10^{-22}$ kg/m³) are near or below it; **caveat:** using the solar-wind
    particle density ($\sim10^{-20}$ kg/m³) instead would return the G22 smooth residual, and the exponents,
    $\rho_s$, $R_0$ and the density proxies remain phenomenological inputs.
29. **The G23 dynamic law improves the real SPARC median fit and stays smooth, with $\rho_s=10^{-18}$ kg/m³
    statistically tied with $10^{-16}$ (G24).** On the G13 SPARC sample (171 galaxies with $\ge5$ valid points;
    no retuning), G13 baseline gives median/mean $\chi^2/$dof $11.3499/37.4976$, G22 sharp $p=4$ gives
    $11.3542/37.0128$, and G23 dynamic ($\rho_s=10^{-18}$) gives $9.3787/38.8175$; median fractional RMS is
    $0.1840/0.1810/0.1645$. G23 beats G22 sharp in $99/171$ ($0.5789$) and matches/beats G13 in $98/171$
    ($0.5731$), with transition-window curvature medians $13.548/14.289/13.159$ (sharp $p=4$ has the largest
    kink). Inside galaxies $p(\rho)\in[1.000000,3.5629]$ (inner median $1.0096$ vs outer $1.0002$;
    $q_{\rm system}\in[2.085,4.737]$). Sweeping $\rho_s=10^{-20}/10^{-18}/10^{-16}$ gives median
    $\chi^2/$dof $9.7441/9.3787/9.3736$ and $p_{\max}=3.9949/3.5629/1.1661$: $10^{-20}$ lets dense cores
    saturate $p\to4$ and is worse, while $10^{-18}$ matches $10^{-16}$ to 0.005 in median $\chi^2/$dof
    without that saturation — so $\rho_s=10^{-18}$ remains the preferred sweet spot. Caveats: the mean
    $\chi^2/$dof is slightly higher than baseline (38.82 vs 37.50), the absolute $\chi^2$ level is high
    (fixed $\Upsilon$, diagonal errors), and the density proxy, transition-window definition and exponent-law
    parameters remain model inputs.
30. **The G24 SPARC mean increase is driven by a handful of massive bulge galaxies with dense inner cores, not
    by a broad failure (G25).** On the same 171 galaxies, G23 regresses in 73 galaxies ($+1881.6$ summed
    $\Delta\chi^2$) and improves in 98 ($-1655.9$), net $+225.7$ (mean $+1.32$). The top 15 regressions sum
    $+1569.8$ (83.4 % of all positive $\Delta$), led by UGC02953 ($\Delta=368.60$, $\chi^2_{23}=538.22$,
    $p_{\rm inner}=3.044$, $\phi_{\rm inner}=0$), UGC06787 ($\Delta=214.15$, $p_{\rm inner}=3.563$), and
    UGC02487 ($\Delta=158.66$). Twelve of the top 15 have their worst residual at $r<0.5R_{\rm out}$, and 13/15
    have $\phi_{\rm inner}<0.5$: the density-running $p(\rho)$ shuts off the IR boost too early in dense cores.
    The bulge bucket (32 galaxies) worsens in mean $57.25\to88.56$ while bulge-less (139) improves
    $32.95\to27.37$; $p_{\rm inner}\ge1.5$ (18) worsens $56.05\to103.39$; massive $V_{\max}\ge180$ (47) worsens
    $66.04\to73.43$ while dwarfs $V_{\max}<100$ (83) improve $30.13\to27.65$. Tiny error bars amplify a few
    points (3/15 top regressions tiny-error-bar dominated; 5/15 single-point $\chi^2$ share $>20\%$), while
    outer-disk mismatch contributes only 1/15. Trimming just the worst 2 galaxies by G23 $\chi^2$ reverses the
    mean ordering (G23 33.660 vs G13 35.445); trimming the worst 10% by $\Delta\chi^2$ gives G23 22.652 vs G13
    31.770. The mean increase is therefore localized, not a failure of the median improvement; the bucket and
    cause thresholds are diagnostic conventions, not derived physics.
31. **No smooth screening proxy in the A–D family resolves the Solar-System/dense-bulge tension while clearing
    the SPARC bulge regression (G26).** Comparing 9 proxies with fixed $q(R)$ and $\phi(a,T)$: A/B/D
    (density thresholds and acceleration ratio) screen the Solar System ($\phi(30\,\rm AU)\lesssim10^{-17}$,
    $p_{30}\gtrsim3.5$) and maintain the G23 median improvement (SPARC median $\approx9.374$–$9.379$) and
    Bullet lock (offset $0.68$–$0.70$ kpc, $\phi_{\rm gas}\approx2.9\times10^{-4}$), but the bulge mean stays
    $88.4$–$88.6$ vs G13 $57.25$ and the dense-core outliers stay at $\chi^2\approx538/399/411$
    (UGC02953/67/2487). Raising $\rho_s$ to $10^{-14}$ collapses $p_{\rm inner}$ to $\sim1.0$ but does not
    help, because the $p=1$ limit still gives $\phi=1/(1+a/a_0)$ and suppresses the IR boost at high
    acceleration. The compactness proxy C drives $p\to4$ in both bulges and (for $10^{-10}$/$10^{-9}$)
    screens the Solar System, but it *confuses* the scales: $p_{\rm bulge}\approx3.9$–4.0 exceeds
    $p_{30}=3.30/1.74/1.10$, and its bulge mean remains $71.8$ vs $57.25$; $\Phi_s/c^2=10^{-8}$ also fails the
    Solar System ($\phi(30\,\rm AU)=6.42\times10^{-6}$). Best $p$ separation is achieved by B at
    $\rho_s=10^{-14}$/$10^{-15}$ (delta $p=2.999/2.994$) and D at $a_s/a_0\ge10^3$ (delta $2.534$–$2.905$),
    while C inverts $p$ (delta $-0.69$ to $-2.41$). Solar pass 8/9, SPARC overall pass 2/9 (C_phi_1e-9,
    C_phi_1e-8), bulge cleared 0/9, Bullet 9/9, strict S/G/B 0/9. The remaining bulge regression is therefore
    intrinsic to the shared $\phi(a)$ suppression at $a\gg a_0$, not to the choice of screening proxy; the
    proxy definitions and the 0.05/2 kpc pass thresholds remain model conventions.
32. **A G13-matched inner cutoff in $\phi(a)$ resolves the bulge tension while keeping Solar and Bullet
    screening (G26b).** The direct comparison shows the G23/G26 factor $\phi=[1+x^p]^{-1}$ removes 67 % of
    the G13 boost excess at $a/a_0=2$ (`1.12197` vs `1.36603`), 91 % at $10$ and 97 % at $30$ (`1.00101` vs
    `1.03229`). Replacing the inner asymptote by the smooth cutoff
    $\phi=[1+(x/10)^3]^{-1}$ (with the same $q(R)$ and Bullet temperature factor) gives
    $\phi(30\,\rm AU)=6.04\times10^{-12}$, SPARC median/mean `11.3499/37.3611` (vs G13
    `11.34991/37.49756`), bulge `31.75/56.74` (clears G13 `32.134/57.247`), bulge-less `9.36/32.90`,
    UGC02953/67/2487 `171.2/184.7/252.4`, Bullet offset `1.29 kpc`, $\phi_{\rm gas}(T_5)=4.49\times10^{-4}$,
    $M_{\rm lens}/M_{\rm bar}=5.56/4.98$; it passes strict S/G_overall/G_bulge/B. The literal RAR expression
    $\phi_{\rm RAR}=[1-e^{-\sqrt{x}}]^{-1}-1$ fails catastrophically (median `141.77`, mean `1054.33`, because
    $\phi>1$ at $x<1$); exact G13 matching (`X=100,s=4`) reproduces G13 (`57.25`) with no median gain;
    power-law softened shapes ($\alpha=0.50/0.75$) pass Solar/overall/Bullet but leave bulge means
    `68.57/78.00` above `57.25`. Caveat: the cutoff parameters $X=10,s=3$ are a global model choice (not
    per-galaxy tuning), and the shape is phenomenological rather than derived from the flux primitives.
33. **A discrete conductance graph yields the weak-field optical coefficient $k=2$ only after fixing a free
    conductance exponent, and saturation does not derive the G26b cutoff (G27).** On a cubic graph with
    $G_{ij}=G_0(\alpha_i\alpha_j)^q$ and $\alpha_i=\sqrt{1-2U_i}$, discrete Laplacian plane-wave dispersion gives
    $k_{\rm fit}=2.005326/2.004700/2.004543$ for $h=0.2/0.1/0.05$ and $q=2$ (intercept
    $1.0004161/1.0001035/1.0000253$, fit RMS $3.27\times10^{-7}$, anisotropy
    $2.78\times10^{-4}/6.95\times10^{-5}/1.74\times10^{-5}\propto h^2$). However $q=1,2,4$ gives
    $k_{\rm fit}=1.00171/2.00454/4.01359$, so $k_{\rm fit}\approx q$ and $q=2$ is a free input, not derived
    from graph topology; the exact $n_{\rm iso}$ strong-field form is also not recovered. Saturating conductance
    $S=[1+(x/g_c)^s]^{-1}$ matches G26b's $[1+(x/10)^3]^{-1}$ exactly only when $(g_c/a_0,s)=(10,3)$ are put
    in by hand; the graph propagation-speed ratio $\sqrt S$ at that point has RMS $7.392\times10^{-2}$ against
    G26b, and a free speed-shape fit gives $X_{\rm eff}=7.4149$, $s_{\rm eff}=4.1014$, RMS
    $8.495\times10^{-3}$ — a different effective exponent (half the conductance power law). Thus the G26b
    cutoff parameters remain phenomenological; the graph result is a conditional derivation of the
    weak-field coefficient only. Caveats: local plane-wave dispersion is evaluated on a homogeneous patch
    (not a full nonlinear graph simulation), the potential is a weak-field proxy, and $G_0,C,k_0$ are
    lattice conventions.
34. **The time-dependent discrete wave/Poisson solver is causal and stable, but produces no G26b-like cutoff
    or Bullet-scale retardation offset (G28).** On the radial finite-volume chain the damped leapfrog
    ($\gamma=0.1$, $T=200$) relaxes to the direct static discrete Poisson solution (max difference
    $2.8\times10^{-5}$) and matches $U=1/r$ with relative L2 $7.84\times10^{-3}\to2.33\times10^{-3}\to
    1.12\times10^{-3}$ for $h=0.4\to0.2\to0.1$. In a 3D cubic lattice ($51^3$, CFL $0.5$) the switched-on
    source front propagates with mean speed `0.95750` (axis) and `0.95208` (diagonal), anisotropy
    $5.68\times10^{-3}$. For a moving source, the steady comoving profile has zero peak lag at $\gamma=0$
    and a damped lag scaling as $\gamma v$: at $v/c=10^{-2}$ the lag is `-0.0319` ($\gamma=0.5$) /
    `-0.0638` ($\gamma=1.0$) for $\sigma=0.8$ (4–8 % of source width), increasing to `-0.311`/`-0.567` at
    $v/c=0.1$. Graininess/no-cutoff: the linear translation-invariant PDE has no acceleration scale, so it
    cannot produce the G26b $\phi(a)$ cutoff or the $\sim200$ kpc Bullet offset; finite propagation gives
    only standard retardation and damping gives viscous lag. Caveats: radial reduction uses spherical
    finite-volume weights, moving-source measurement is the steady DFT profile on a periodic 1D chain
    (not a nonlinear 3D moving-source simulation), and the damping $\gamma$ and source width are inputs;
    the linear solver also does not produce $O((v/c)^5)$ radiation reaction (G32).
