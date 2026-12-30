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
   A discrete twist current from the graph primitives is open. → G13.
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
    primitives — G13 (vorticity/twist current) and G14 (discrete action) are the open items.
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
    imported), and the optical metric from the graph conductances (G12).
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
