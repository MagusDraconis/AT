# Gflux — Final Synthesis (G01–G28)

**Gflux** (Gravitational Flux) starts from verified General Relativity — the Gullstrand–Painlevé river metric,
the Schwarzschild/Kerr optical metrics and conservation laws — and asks how far a discrete, emergent flux model
can be driven from non-negative energy flow and directional propagation asymmetry. G01–G15 and G17–G28 are complete;
this is the summary of what works, what was refuted, and what minimal structure any viable emergent gravity
theory must possess. All numbers are traced to `Gflux.Sim` CSVs and to the xUnit suite
(`Gflux.Tests/BenchmarkTests.cs`, 35 tests, Release).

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
   (G31).
2. **The flow metric.** The acoustic (Unruh) construction from the solved flow gives the Gullstrand–Painlevé
   form $g_{00}=-(c^2-v^2)$, $g_{0r}=v$, $g_{rr}=1$ — emergent in *form*, assumed in its ingredients (constant
   $c$, irrotational flow, the same medium for waves). G17 shows that a single scalar isotropic optical index
   $n_{\rm iso}=(1+r_s/4r)^3/(1-r_s/4r)$ reproduces the full GR light sector (deflection, Shapiro delay,
   photon sphere) without curved empty space — G27 extracts the weak-field coefficient $k=2$ from a discrete
   conductance graph, but only after fixing the free edge-conductance exponent $q=2$. The G12 time-deficit
   study shows that the clock factor $\alpha(r)$ alone reproduces the Newtonian
   limit, the COW phase and only **half** of the light deflection / **two thirds** of the perihelion precession;
   the spatial factor $g_{rr}=1/\alpha^2$ is the remaining ingredient, supplied phenomenologically by G17's
   spatial step factor $B(r)=(1+r_s/4r)^2$.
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
   primitives is open (G30).
5. **Beyond 1PN:** radiation reaction at $O((v/c)^5)$ is not reachable by any position extrapolation (G08) or
   by the 1PN EIH system (G09) — it needs a dynamical field equation for the metric perturbation beyond the
   linear discrete wave solver (G28), plus multi-body non-linearity with the regularized core (G29).
6. **What is *not* needed at the level reached so far:** no hard-coded $v(r)$ (G04 derives the PG form from the
   solved flow), no hard-coded force law (G01 ray tracing uses the induced metric), no ad hoc aberration
   cancellation (G08/G09 show the 1PN tensor terms do it), no cutoff for the linear problem (only the nonlinear
   self-gravity needs $r_0$, G04).

## 3b. Quantum sector (G10–G12)

Beyond the classical arc, G10–G12 probe the quantum side on the same discrete structures.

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

## 3c. Time-deficit geometry (G12)

G12 tests the conceptual re-framing "concentrated energy takes a fraction away from the local time budget":
every node has unit proper-time rate $\alpha_0=1$ and a mass creates a local deficit
$\delta\alpha(r)=1-\alpha(r)$ with $\alpha(r)=\sqrt{1-r_s/r}$. The pure time-deficit metric
$ds^2=-\alpha^2dt^2+dr^2+r^2d\Omega^2$ is compared with full Schwarzschild
$ds^2=-\alpha^2dt^2+dr^2/\alpha^2+r^2d\Omega^2$.

| phenomenon | pure time deficit $\alpha(r)$ | full Schwarzschild | exact gap |
|---|---|---|---|
| radial free fall / Newtonian limit | $a/a_N=1/\alpha^2\to1$: $1.0526$ at $20\,r_s$, $1.001001$ at $1000\,r_s$, $1.000100$ at $10^4\,r_s$; variational proper-time maximum matches EL to $1.3\times10^{-5}$ | same leading limit | none at leading order |
| light deflection (Fermat, $b=1000\,r_s$) | $0.00100157=\mathbf{1\times}$ Soldner $r_s/b=2GM/(bc^2)$ (ratio to Soldner $1.001574$) | $0.00200295=\mathbf{2\times}$ Soldner (ratio $2.002951$) | time/GR $=\mathbf{0.500049}$: **factor 2 missing** — spatial curvature supplies the second $r_s/b$ |
| perihelion precession ($e=0.2$, $a=50\,r_s$) | $0.13810989$ ($67.0\%$ of GR; $67.5\%$ at $20\,r_s$, $66.8\%$ at $100\,r_s$) | $0.20608458$ ($4.96\%$ above the 1PN $3\pi r_s/[a(1-e^2)]=0.19634954$) | fraction $\mathbf{0.670161}\approx\mathbf{2/3}$ (PPN $(2+2\gamma-\beta)/3$ with $\beta=\gamma=0$); **$\approx1/3$ missing** — spatial stretching |
| COW phase + Ehrenfest (quantum) | $H=-(\hbar^2/2m)\partial^2+m(\alpha-1)$: weak linear max error $1.86\times10^{-3}$ (far $1.04\times10^{-4}$); exact $\alpha$ ratio $=1/\alpha_{\rm mid}$ to $0.2\%$ ($1.0278$ at $20\,r_s$, $1.0085$ at $60\,r_s$) | same weak limit | none in the weak field; exact clock term is $O(GM/(rc^2))$ |

**Verdict.** Everything usually called *Newtonian gravity* — radial free fall $-\nabla\Phi$, the COW phase
$-mg\Delta hT/\hbar$, Ehrenfest's theorem — is the local time deficit. Time deficit plus **flat space** also
reproduces exactly $1\times$ the Newtonian light deflection ($r_s/b$, not $2r_s/b$) and $2/3$ of the 1PN
perihelion precession (the $\beta=\gamma=0$ PPN value). The missing **spatial stretching factor**
$dr^2/\alpha^2$ is required for the second factor of 2 in light bending and for the remaining $\approx1/3$ of
the perihelion precession; those are the two quantitative signatures of curved space in this account.

## 3d. IR / cosmic scale — SPARC and Coma Cluster (G13)

G13 moves to the cosmic/IR scale with direct parsers for the external `../Data/` folder: **175 SPARC galaxies**
(`SPARC_Lelli2016c.mrt`), **3391 rotation-curve points** (`MassModels_Lelli2016c.mrt`), **689 Coma member
galaxies** (`coma_v3344_ready.csv`), and the ACCEPT Chandra cluster sample (**241 clusters, 242 profile clusters,
11164 rows**; **Coma itself is absent** from the Chandra tables, so the Coma check uses the member catalog plus
the clean hydrostatic benchmark $M_{\rm bar}=1.5\times10^{14}M_\odot$, $R=1$ Mpc). A deterministic synthetic
spiral + LSB dwarf fallback keeps `dotnet test` self-contained. Baryonic mass uses $\Upsilon_d=0.5$,
$\Upsilon_b=0.7$ at $3.6\,\mu$m and $v_{\rm bar}^2=|V_{\rm gas}|V_{\rm gas}+\Upsilon_d|V_{\rm disk}|V_{\rm disk}+\Upsilon_b|V_{\rm bul}|V_{\rm bul}$.

| result | key numbers |
|---|---|
| SPARC batch $\chi^2/\text{dof}$ (zero free parameters, 171 galaxies) | pure baryonic Newtonian/G12 **median 85.65, mean 379.47**; MOND-like IR floor $a_0=1.2\times10^{-10}$ **median 11.35, mean 37.50**; Verlinde-style **median 15.57, mean 58.94** |
| outer velocity deficit | $V_{\rm obs}/V_{\rm bar}$ median **2.0217**, mean 2.0723 ($n=171$) |
| representative galaxies | NGC3198: 759.1 → 14.18 (MOND), Verlinde 52.50, outer ratio 2.284; NGC2403: 4374.2 → 69.56, 19.37, 2.608; DDO154 (LSB): 5866.3 → 90.34, 155.64, 2.800; UGC01281: 24.4 → 0.37, 0.53, 2.377 |
| BTFR | SPARC $Q\le1$: slope **3.5578**, intercept $-6.4143$, scatter 0.2287 dex, $n=87$; synthetic $M_{\rm bar}=V_{\rm flat}^4/(Ga_0)$ slope **4.000000** |
| solar-system safety | MOND absolute $\Delta a\approx1.2\times10^{-10}$ m/s² ($<10^{-8}$) at 1 AU and 30 AU, but **relative** $2.024\times10^{-8}$ (1 AU) and $1.821\times10^{-5}$ (30 AU); Verlinde-style $1.383\times10^{-4}$ / $4.148\times10^{-3}$; G12 $1.974\times10^{-8}$ / $6.581\times10^{-10}$ — the literal $<10^{-8}$ relative criterion is **not met** |
| Coma member kinematics | 689 members, mean $z=0.02325$, $\sigma_{\rm los}=946.70$ km/s, $R_{90}=2.023$ Mpc |
| Coma hydrostatic benchmark | $a_N=2.0908\times10^{-11}$ m/s², $a_{\rm MOND}/a_N=2.9473$; $R=1$ Mpc: $M_{\rm pred}/M_{\rm obs}=0.2400$ Newtonian (missing $\times4.168$), $0.7072$ MOND (missing $\times1.414$); $R=R_{90}=2.023$ Mpc: $0.1186$ (missing $\times8.433$), $0.3495$ (missing $\times2.861$) |

**Verdict.** The MOND-like IR floor dramatically improves real SPARC rotation curves (median $\chi^2/\text{dof}$
from 85.7 to 11.3) and the BTFR is close to the $V^4$ law (observed slope 3.56 vs theoretical 4), but:
(i) the literal solar-system safety target of relative $<10^{-8}$ is **not** satisfied by the MOND formula at
1 AU ($2.0\times10^{-8}$) or 30 AU ($1.8\times10^{-5}$), and the Verlinde-style profile is much less safe
($1.4\times10^{-4}$ / $4.1\times10^{-3}$); only MOND's additive $a_0$ correction is $<10^{-8}$ m/s²;
(ii) a single universal $a_0$ **does not close the Coma Cluster gap** — at the benchmark $R=1$ Mpc it leaves a
factor 1.41 and at the recovered member extent $R_{90}\approx2.0$ Mpc a factor **2.86**, the well-known
factor ~2–3 missing-mass residual. Both IR extensions remain phenomenological inputs, not derived from the
Gflux primitives.

## 3e. Cosmology without expansion — Pantheon+SH0ES (G14)

G14 parses `../Data/Pantheon+SH0ES.dat` directly (in place): **1701 SNe Ia** (1543 unique CIDs),
$z_{\rm HD}\in[0.00122,2.26137]$, **210 at $z>0.5$**, median $\sigma_\mu=0.2190$ mag, with a 50-SN deterministic
flat-$\Lambda$CDM synthetic fallback. Four models are fitted with diagonal uncertainties (H0 fitted analytically
for each distance shape; constant calibration absorbed):

| model | $k$ | $H_0$ | $\Omega_m$ | $\beta$ | $\chi^2$ | dof | $\chi^2/$dof | RMS | RMS $z>0.5$ | mean res $z>0.5$ | AIC | BIC |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| flat $\Lambda$CDM | 2 | 72.974 | 0.3508 | — | 745.400 | 1699 | 0.4387 | 0.1723 | 0.1563 | −0.0088 | 749.40 | 760.28 |
| simple tired light | 1 | 64.405 | — | — | 2580.331 | 1700 | 1.5178 | 0.2985 | 0.5099 | +0.4556 | 2582.33 | 2587.77 |
| static + clock drift | 1 | 70.587 | — | — | 839.294 | 1700 | 0.4937 | 0.1799 | 0.1744 | +0.0760 | 841.29 | 846.73 |
| Gflux IR optical field | 2 | 72.720 | — | **0.1930** | 745.909 | 1699 | 0.4390 | 0.1726 | 0.1577 | −0.0238 | 749.91 | 760.79 |

Models: (1) $d_L=(1+z)(c/H_0)\int_0^z dz'/\sqrt{\Omega_m(1+z')^3+1-\Omega_m}$; (2) tired light
$d_L=(c/H_0)\ln(1+z)\sqrt{1+z}$ (no time dilation); (3) static + global clock drift
$d_L=(c/H_0)\ln(1+z)(1+z)$; (4) Gflux overlapping energy-profile optical field
$d_L=(c/H_0)\ln(1+z)(1+z)[1+\beta z/(1+z)]$.

| verdict test | $\Lambda$CDM | tired light | clock drift | IR field |
|---|---|---|---|---|
| $\mu(z)$ (this fit) | fits ($\chi^2/$dof 0.439) | fails (1.518) | poor ($\Delta\chi^2=+93.9$) | fits as well as $\Lambda$CDM ($\Delta\chi^2=+0.51$) |
| SN time dilation $(1+z)$ | ✓ | ✗ (predicts none) | ✓ | ✓ (inherits clock drift) |
| Tolman $I\propto(1+z)^{-4}$ | ✓ | ✗ $(1+z)^{-1}$ | ✗ $(1+z)^{-2}$ ($d_A=d_c$) | ✗ $(1+z)^{-2}/F^2$ ($d_A=d_c$) |

**Verdict.** The Gflux IR optical field ($\beta=0.193$, $H_0=72.72$) reproduces the Pantheon+ Hubble diagram
as closely as flat $\Lambda$CDM ($\Delta\chi^2=0.51$, $\Delta$AIC $=0.51$) and decisively beats pure tired light
($\Delta\chi^2=+1835$) and pure global clock drift ($\Delta\chi^2=+94$). **But** the Hubble diagram alone does
not establish the cosmic mechanism: all static-space models keep $d_A=d_c$ and therefore predict
$(1+z)^{-2}$ (or $(1+z)^{-2}/F^2$) Tolman dimming rather than $(1+z)^{-4}$, and simple tired light additionally
fails $(1+z)$ SN light-curve time dilation. Only expanding flat $\Lambda$CDM passes all three tests; the IR
field is a viable Hubble-diagram parameterization, not a derivation of expansion or a Tolman-consistent static
cosmology.

## 3f. Expanding geometry + Gflux time-deficit (G15)

G15 keeps spatial expansion $a(t)=1/(1+z)$ (so $d_A=d_c/(1+z)$ and Tolman $(1+z)^{-4}$), removes $\Lambda$,
and tests whether a Gflux time-deficit factor $F(z)=1+\gamma z/(1+z)$ supplies the apparent late-time
acceleration (Pantheon+ 1701 SNe, diagonal errors):

| model | $k$ | $H_0$ | $\Omega_m$ | $\gamma$ | $\chi^2/$dof | RMS $z>0.5$ | AIC | BIC | $t_0$ [Gyr] | Tolman factor $z=1$ |
|---|---|---|---|---|---|---|---|---|---|---|
| flat $\Lambda$CDM | 2 | 72.974 | 0.3508 | — | 745.40/1699 = 0.4387 | 0.1563 | 749.40 | 760.28 | 12.358 | 1.000 |
| matter-only EdS | 1 | 67.466 | 1 | — | 1413.52/1700 = 0.8315 | 0.3161 | 1415.52 | 1420.96 | 9.662 | 1.000 |
| hybrid EdS + Gflux | 2 | 73.158 | 1 | +0.5468 | 746.61/1699 = 0.4394 | 0.1567 | 750.61 | 761.48 | 8.910 | 0.617 |
| hybrid $\Lambda$CDM + $\gamma$ | 3 | 72.832 | 0.2531 | −0.1051 | 745.06/1698 = 0.4388 | 0.1561 | 751.06 | 767.38 | 13.565 | 1.114 |

* Removing $\Lambda$ costs $\Delta\chi^2 = +668.12$ (EdS vs $\Lambda$CDM); the Gflux term removes it
  ($\gamma=+0.547$) and leaves hybrid EdS only $\Delta\chi^2=+1.205$ above $\Lambda$CDM for the same $k=2$.
* Adding $\gamma$ on top of $\Lambda$CDM gives $\gamma=-0.105$ with $\Delta\chi^2=-0.338$ — not significant,
  penalized by AIC ($+1.662$) and BIC ($+7.101$) as redundant with $\Omega_\Lambda$.
* **Universe age:** EdS gives 9.662 Gyr (hybrid EdS 8.910 Gyr) versus $\Lambda$CDM 12.358 Gyr — the classic
  EdS age problem unless the clock-rate drift also alters integrated cosmic time.
* **Tolman:** expanding geometry is exact $(1+z)^{-4}$ for $\gamma=0$; the nonzero hybrid $\gamma$ multiplies
  it by $F^{-2}$: 0.617 at $z=1$ (0.537 at $z=2$) for hybrid EdS and 1.114 / 1.156 for $\Lambda$CDM$+\gamma$.

**Verdict.** A hybrid matter-only EdS + Gflux time-deficit fit reproduces the Pantheon+ Hubble diagram almost
as well as flat $\Lambda$CDM, but it inherits the EdS age problem and requires a 38–46 % deviation from the
Tolman $(1+z)^{-4}$ law; on $\Lambda$CDM the extra time-deficit parameter is statistically redundant. The
expansion + time-deficit hybrid is therefore a viable *phenomenological* Hubble-diagram alternative, not a
preferred cosmology.

## 3g. Optical medium metric from one scalar field (G17)

G17 tests the framing that a single decaying energy/information density field acts as an effective optical
medium $n(r)$ in isotropic coordinates ($r_s=1$). $n_{\rm iso}(r)=(1+r_s/4r)^3/(1-r_s/4r)\approx1+r_s/r$;
Fermat geodesics of $h_{ij}=n^2\delta_{ij}$ give the orbit equation $u''+u=-n r^2 n'(r)/b^2$.

| observable | time-deficit G12 | isotropic $n_{\rm iso}$ | saturated $r_0=0.01/0.1/0.5$ | exact GR |
|---|---|---|---|---|
| deflection $b=1000\,r_s$ | 0.001001574 (1× Soldner) | **0.002002951** (2.00295× Soldner) | 0.002002951 / 0.002002948 / 0.002002877 | 0.002002951 |
| deflection $b=10\,r_s$ | 0.119374328 | **0.236136005** | 0.236135539 / 0.236089431 / 0.234972969 | 0.236135995 |
| Shapiro round/GR $b=1000$ | 0.500108 | **1.000124** | 1.000124 / 1.000124 / 1.000117 | 1 |
| Shapiro round/GR $b=100$ | 0.500779 | **1.000905** | 1.000905 / 1.000903 / 1.000856 | 1 |
| photon sphere $r_{\rm ph}$ | 1.5000000 (its coordinate) | **0.9330127** | 0.9329822 / 0.9299533 / 0.8472247 | 0.9330127 isotropic |
| critical $b_{\rm crit}$ | 2.5980762 | **2.5980762** | 2.5980402 / 2.5944609 / 2.5008512 | 2.5980762 |

* $n_{\rm iso}$ matches the exact GR deflection to $<10^{-6}$ at all three impact parameters, **closing G12's
  factor-2 gap** (time/iso $=0.500049$ at $b=1000$); Shapiro residual $1.24\times10^{-4}$ ($b=1000$) and
  $9.05\times10^{-4}$ ($b=100$); isotropic photon sphere $0.9330127\,r_s$ and $b_{\rm crit}=3\sqrt3/2\,r_s$.
* The finite-capacity regulator $n_{\rm sat}=(1+x)^3/[\sqrt{(1-x)^2+(r_0x)^2}(1+(r_0x)^2)]$ keeps the
  weak-field coefficient $1+r_s/r$ and finite $n(0)=10^4/99.5/3.58$; it shifts $b_{\rm crit}$ by
  $-1.39\times10^{-5}$ ($r_0=0.01$), $-1.39\times10^{-3}$ ($r_0=0.1$) and $-3.74\times10^{-2}$ ($r_0=0.5$),
  i.e. the core is invisible in the shadow until $r_0$ approaches the photon-sphere scale.
* **Verdict:** one scalar optical index reproduces the entire GR light sector without curved empty space —
  but the functional form of $n(r)$ is still assumed; G27 recovers only the weak-field slope $k=2$ and
  requires the free conductance exponent $q=2$.

## 3h. Bullet Cluster lensing offset (G18)

G18 builds a 2D projected Plummer lens toy model of 1E 0657-558 (no external data): main gas $1.2\times10^{14}M_\odot$
at $x=-200$ kpc ($a=150$) vs galaxies $2\times10^{13}M_\odot$ at $x=-400$ ($a=120$); bullet gas $6\times10^{13}M_\odot$
at $x=+150$ ($a=100$) vs galaxies $1\times10^{13}M_\odot$ at $x=+350$ ($a=90$); $\Sigma_{\rm crit}=2.5\times10^9
M_\odot/\mathrm{kpc}^2$; aperture $R=500$ kpc around the galaxy peaks.

| model | peak L/R [kpc] | offset from gas L/R | offset from galaxies L/R | $\kappa$ peak L/R | $M_{\rm lens}/M_{\rm bar}$ L/R |
|---|---|---|---|---|---|
| baryonic Newtonian/GR | $-201.16 / 149.71$ | $-1.16 / -0.29$ | $198.84 / -200.29$ | 0.696 / 0.785 | **1.000 / 1.000** |
| Gflux IR/MOND boost | $-198.00 / 148.00$ | $+2.00 / -2.00$ | $202.00 / -202.00$ | 1.235 / 1.534 | **1.770 / 1.972** |
| CDM reference | $-399.35 / 349.81$ | $-199.35 / +199.81$ | $+0.65 / -0.19$ | 6.457 / 5.697 | **5.773 / 4.594** |

**Verdict.** The local IR boost ($\mu^{-1}=1/2+\sqrt{1/4+a_0/a_N}$) raises the peak convergence by 1.77–1.95×
and the lensing-to-baryonic mass ratio to 1.77–1.97, but the lensing peaks remain **trapped on the X-ray gas**
($-198/+148$ kpc, $\sim202$ kpc from the galaxies); it cannot shift the potential to the collisionless galaxies.
The CDM reference aligns the peaks to $<1$ kpc of the galaxies and reproduces the $\sim200$ kpc gas–lens offset
with $M_{\rm lens}/M_{\rm bar}\approx4.6$–$5.8$. The Bullet Cluster therefore requires a collisionless mass
component offset from the gas — a direct challenge to baryons-only IR modifications.

## 3i. BAO sound horizon (G19)

G19 evaluates a self-contained representative 15-measurement BAO table ($z=0.15$–$2.33$; $D_V,D_M,D_H$ with
standard $r_d=147.09$ Mpc) for four models, with fixed and free-fitted $r_d$.

| model | $\chi^2$ fixed $r_d$ (dof 15) | free $r_d$ [Mpc] | $\chi^2$ free (dof 14) | $\chi^2/$dof | AP rel. error (0.5/1.5/2.3) |
|---|---|---|---|---|---|
| flat $\Lambda$CDM | 272.25 | 134.50 | **18.12** | **1.294** | 0 / 0 / 0 |
| matter-only EdS | 1837.69 | 116.25 | 325.85 | 23.275 | $+14.9/+19.4/+18.5\%$ |
| hybrid EdS + Gflux (G15 $\gamma=+0.5468$) | 2854.32 | 107.20 | 325.85 | 23.275 | $+14.9/+19.4/+18.5\%$ |
| hybrid EdS + Gflux, $D_H\to D_H F(z)$ | 1957.44 | 113.03 | 101.75 | 7.268 | $-2.8/-10.1/-14.2\%$ |
| static Gflux IR field (G14) | 745.50 | 125.98 | 31.22 | 2.230 | $+3.6/-5.9/-13.4\%$ |

* **Fixed vs free $r_d$:** the G15 best-fit $H_0=72.97$ makes fixed $r_d=147.09$ Mpc a calibration mismatch
  ($\Lambda$CDM $\chi^2=272.25$); free $r_d=134.50$ Mpc removes it and fits the shape ($\chi^2/{\rm dof}=1.29$).
  EdS fails by **shape** even with free $r_d$ ($\chi^2/{\rm dof}=23.3$).
* **Does G15's $\gamma$ help?** With the EdS spatial ruler the hybrid has the same BAO shape as EdS
  ($\chi^2_{\rm free}=325.85$); applying a radial rescaling $D_H[1+\gamma z/(1+z)]$ improves to 101.75
  ($\chi^2/$dof $=7.27$) but still fails vs $\Lambda$CDM and flips the Alcock–Paczyński error to
  $-2.8/-10.1/-14.2\%$. BAO-fitted $\gamma$ ($+0.489$ for $D_H F$, $-0.410$ for $D_H/F$) gives $\chi^2=98.95$
  / $89.31$ — no rescue.
* **Static Gflux IR field:** free-$r_d$ $\chi^2/$dof $=2.23$ (better than EdS, worse than $\Lambda$CDM), with
  AP error $+3.6\%$ at $z=0.5$ but $-5.9\%$ at $z=1.5$ and $-13.4\%$ at $z=2.3$.
* **Verdict:** BAO confirms a true redshift-shape failure for the EdS/hybrid time-deficit cosmology that no
  ruler rescaling or simple clock-rate factor repairs; flat $\Lambda$CDM remains the preferred ruler.

## 3j. Weak Equivalence Principle on a time-budget lattice (G20) and the G17–G20 test summary

G20 evolves positive-frequency wave packets ($\mu=1,2,4$, $\sigma=50$, $r_0=1000\,r_s$, $T=100$) on a 1D
time-budget lattice $\ddot\psi_i=\alpha_i^2[\Delta_h\psi_i/h^2-\mu^2\psi_i]$ with $\alpha(x)=1-r_s/[2(r_0+x)]$,
no force law, symplectic velocity-Verlet, conserved-charge centroid.

| $h$ | $a(\mu=1)$ | $a(\mu=2)$ | $a(\mu=4)$ | $a/a_{\rm pred}$ (1/2/4) | $\eta_{14}$ | $\eta_{12}$ | $\eta_{24}$ | $\max|\Delta E/E|$ |
|---|---|---|---|---|---|---|---|---|
| 1.0 | $-5.0264\times10^{-7}$ | $-5.0660\times10^{-7}$ | $-5.2246\times10^{-7}$ | 1.00579 / 1.01371 / 1.04545 | $3.87\times10^{-2}$ | $7.84\times10^{-3}$ | $3.08\times10^{-2}$ | $8.32\times10^{-4}$ |
| 0.5 | $-5.0174\times10^{-7}$ | $-5.0283\times10^{-7}$ | $-5.0668\times10^{-7}$ | 1.00398 / 1.00616 / 1.01386 | $9.80\times10^{-3}$ | $2.18\times10^{-3}$ | $7.62\times10^{-3}$ | $5.04\times10^{-5}$ |
| 0.25 | $-5.0151\times10^{-7}$ | $-5.0190\times10^{-7}$ | $-5.0288\times10^{-7}$ | 1.00352 / 1.00430 / 1.00626 | $2.72\times10^{-3}$ | $7.68\times10^{-4}$ | $1.95\times10^{-3}$ | $3.11\times10^{-6}$ |
| 0.125 | $-5.0146\times10^{-7}$ | $-5.0166\times10^{-7}$ | $-5.0194\times10^{-7}$ | 1.00341 / 1.00383 / 1.00438 | $9.60\times10^{-4}$ | $4.17\times10^{-4}$ | $5.43\times10^{-4}$ | $1.91\times10^{-7}$ |

All masses fall with $a\approx-5.015\times10^{-7}$ m/s², matching $-\alpha\alpha'=-4.9975\times10^{-7}$,
$-\nabla\ln\alpha=-5.0025\times10^{-7}$ and $-\nabla\Phi=-5.0\times10^{-7}$ m/s² to within 0.4 % (common
finite-width curvature average $+0.34\%$). The Eötvös violation is purely a lattice-dispersion artifact:
$\eta_{14}$ scales near $h^2$ (exponent 1.85) and reaches $9.6\times10^{-4}$ at $h=0.125$, tending to 0 as
$\mu h\to0$; charge is conserved to $10^{-14}$ and energy drift falls from $8\times10^{-4}$ to $2\times10^{-7}$.
A massless traveling pulse propagates at $\sim1$ instead of falling.

**Complete four-test (G17–G20) summary:**

| test | milestone | result |
|---|---|---|
| 1. Light sector from one scalar optical medium | G17 | $n_{\rm iso}$ reproduces GR deflection to $<10^{-6}$ (iso/Soldner 2.00295, time/iso 0.500049), Shapiro to $1.2\times10^{-4}$ ($b=1000$) / $9.1\times10^{-4}$ ($b=100$), photon sphere $0.9330127\,r_s$, $b_{\rm crit}=2.5980762\,r_s$; finite-capacity $r_0=0.5$ shifts $b_{\rm crit}$ by $-3.74\%$ |
| 2. Bullet Cluster weak-lensing offset | G18 | local IR boost raises $M_{\rm lens}/M_{\rm bar}$ to 1.77/1.97 but peaks stay on X-ray gas at $-198.0/+148.0$ kpc ($\sim202$ kpc from galaxies); CDM reference aligns to galaxies ($+0.65/-0.19$ kpc) with $M_{\rm lens}/M_{\rm bar}=5.77/4.59$ |
| 3. BAO cosmic ruler | G19 | free-$r_d$ flat $\Lambda$CDM $\chi^2/$dof $=18.12/14=1.294$; EdS $=325.85/14=23.28$; hybrid EdS+Gflux plain ruler same $23.28$, $D_H$ rescaling $101.75/14=7.27$ and AP sign flip; static IR field $31.22/14=2.23$; fixed-$r_d$ calibration offset 272.25 vs 1837.69 |
| 4. Emergent equivalence principle | G20 | all masses fall at common $a\approx-5.015\times10^{-7}$ m/s² (0.4 % of $-\alpha\alpha'$); $\eta_{14}$: $3.87\times10^{-2}\to9.60\times10^{-4}$ as $h:1\to0.125$ (near $h^2$), $\to0$ in continuum; energy drift $2\times10^{-7}$ at $h=0.125$; charge to $10^{-14}$ |

**Overall verdict of Tests 1–4.** The scalar time-deficit/optical-field program passes the *light-sector* and
*equivalence-principle* tests (G17, G20) and provides a viable Hubble-diagram parameterization, but fails the
*two structural tests on the largest scales*: a baryons-only local IR boost cannot move the Bullet Cluster lensing
peaks to the galaxies (G18) and the EdS/time-deficit expansion history fails the BAO shape and AP ratio (G19).
The minimal surviving picture needs the G17 scalar optical index (whose weak-field slope G27 conditionalizes on a free exponent $q=2$),
the G20 emergence of WEP from a shared local clock rate, a collisionless mass component offset from the gas (G18),
and a dark-energy-like geometry or field for the BAO/SN ruler (G15/G19).

## 3k. Dynamical information field (G21)

G21 promotes information $I(x,t)$ to an independent dynamical field. In the 1D G18 Bullet geometry (collision
$t_{\rm coll}=150$ Myr; initial alignment at $-100/+50$ kpc; final gas $-200/+150$ kpc and galaxies
$-400/+350$ kpc):

| regime | $\tau$ [Myr] | peak L/R [kpc] | offset from gas L/R | offset from galaxies L/R | $M_{\rm lens}/M_{\rm bar}$ L/R |
|---|---|---|---|---|---|
| causal / fast relaxation | 0.652 | $-200.74 / 149.28$ | $-0.74 / -0.72$ | $199.26 / -200.72$ | 1.001 / 1.001 |
| slow relaxation | 10 | $-195.09 / 143.23$ | $+4.91 / -6.77$ | $204.91 / -206.77$ | 1.016 / 1.021 |
| slow relaxation | 100 | $-145.25 / 92.52$ | $+54.75 / -57.48$ | $254.75 / -257.48$ | 1.172 / 1.213 |
| slow relaxation | 300 | $-105.25 / 51.56$ | $+94.75 / -98.44$ | $294.75 / -298.44$ | 1.276 / 1.344 |
| collisionless comoving | — | $-398.71 / 349.73$ | $-198.71 / +199.73$ | $+1.29 / -0.27$ | **5.440 / 4.875** |

* Causal $\tau=L/c=0.652$ Myr tracks the gas to $<0.75$ kpc; slow relaxation lags toward the collision centre
  ($\tau=300$ Myr gives $\sim95$ kpc offset); only the collisionless comoving information component
  ($I_{\rm init}=5\rho_{\rm bar}$) aligns with the galaxies ($\sim1$ kpc) and yields
  $M_{\rm lens}/M_{\rm bar}\approx4.9$–$5.4$.
* **Microscopic two-branch test** ($L=4$, $c=1$, $t_{\rm share}=2L/c=8$, first arrival $L/c=4$): probe phases
  causal $4.15\times10^{-4}$ ($t=2$) $\to2.470$ ($t=7$) $\to16.283$ ($t=12$) vs instantaneous mean-field
  $4.000\to14.000\to24.000$; causal linearity residual $3.6\times10^{-14}$ versus a 50 % interference cross
  term at the probe in the instantaneous $|\psi_A+\psi_B|^2/2$ coupling.
* **Verdict:** a dynamical information field with its own inertial/advection law can solve the G18 offset
  (acting like collisionless dark matter), while causal propagation delays and linearizes branch information;
  the field's coupling, initial $5\rho_{\rm bar}$ ratio and relaxation law remain postulates.

## 3l. Phase-transition information field (G22)

G22 gives the G21 information field a physical condensate switch,
$\phi(a,T)=1/(1+(a/a_0)^p)\cdot1/(1+(T/T_c)^q)$ ($a_0=1.2\times10^{-10}$ m/s²),
$I=(1-\phi)I_{\rm norm}+\phi I_{\rm coh}$ (lensing source $\rho_{\rm bar}+I$), on the G18/G21 Bullet geometry
with the central $|x|\lesssim250$ kpc shock zone hot ($T=T_{\rm shock}S(x)$) and the outer galaxies cool; the
cluster-scale smoothed acceleration $a(x)=GM_{\rm tot}|x|/(|x|^2+R_c^2)^{3/2}$ ($R_c=400$ kpc) is
$\sim0.5a_0$ across the cluster.

| transition | $T_{\rm shock}/T_c$ | peak L/R [kpc] | $\phi_{\rm gas}$ L/R | $\phi_{\rm gal}$ L/R | offset from galaxies L/R [kpc] | $M_{\rm lens}/M_{\rm bar}$ L/R |
|---|---|---|---|---|---|---|
| smooth $p=1,q=2$ | 0.5 | $-399.30 / 350.11$ | 0.5420 / 0.5484 | 0.6498 / 0.6375 | $+0.70 / +0.11$ | 4.282 / 3.866 |
| smooth $p=1,q=2$ | 5.0 | $-399.36 / 351.32$ | 0.0317 / 0.0271 | 0.6497 / 0.6324 | $+0.64 / +1.32$ | 4.328 / 3.880 |
| sharp $p=4,q=6$ | 0.5 | $-400.26 / 350.39$ | 0.9120 / 0.9406 | 0.9222 / 0.9054 | $-0.26 / +0.39$ | 5.189 / 4.603 |
| sharp $p=4,q=6$ | 5.0 | $-400.26 / 350.39$ | 0.0001 / 0.0001 | 0.9222 / 0.9054 | $-0.26 / +0.39$ | 5.313 / 4.724 |

* **Automatic galaxy locking:** without manual decoupling, the cool galaxies stay coherent
  ($\phi_{\rm gal}\approx0.63$–$0.65$ smooth, $0.91$–$0.92$ sharp) and anchor the lensing peaks to within
  $\lesssim1.4$ kpc of the galaxies ($\sim200$ kpc from the gas) for all $T_{\rm shock}/T_c=0.5$–$5$; the
  central shocked gas melts as $T_{\rm shock}$ rises ($\phi_{\rm gas}: 0.54\to0.03$ smooth, $0.91\to10^{-4}$
  sharp). $M_{\rm lens}/M_{\rm bar}=4.28/3.87$–$4.37/3.98$ (smooth) and $5.19/4.60$–$5.41/4.95$ (sharp).
* **Solar System:** 1 AU around 1 $M_\odot$ gives $\phi=2.02\times10^{-8}$ (smooth $p=1$),
  $1.68\times10^{-31}$ (sharp $p=4$); 30 AU gives $1.82\times10^{-5}$ (smooth — **not** $<10^{-6}$, the same
  tension as G13) and $1.10\times10^{-19}$ (sharp). The sharp transition automatically protects the Solar
  System; the smooth one needs extra screening.
* **Radial galaxy toy** (stellar core $2\times10^{10}\,M_\odot$, $r_c=1.5$ kpc + diffuse
  $3\times10^{10}\,M_\odot$, $r_c=8$ kpc; $r_{50}=5.10$ kpc): smooth $p=1$ spreads the transition over 21.05 kpc
  (max curvature 1.25 km/s/kpc²) while sharp $p=4$ turns on in 4.15 kpc with a $6\times$ larger kink
  (7.56 km/s/kpc²); both give flat outer rotation curves ($160.6$–$172.0$ vs $171.6$–$178.1$ km/s).
* **Verdict:** a physical condensate switch can produce the Bullet Cluster galaxy-locked peaks *without*
  manual decoupling, but the transition sharpness trades off Solar-System suppression ($p=4$) against a
  kink-free galaxy rotation curve ($p=1$); the phase-switch parameters and the smoothed acceleration field
  remain phenomenological inputs.

## 3m. Dynamic exponent screening (G23)

G23 replaces the constant G22 exponents with one smooth monotonic law
$p(\rho)=1+3x/(1+x)$, $x=(\rho/\rho_s)^\gamma$ ($\gamma=1$, $\rho_s\in\{10^{-20},10^{-18},10^{-16}\}$ kg/m³),
and $q(R)=2+4y/(1+y)$, $y=R/50$ kpc (both strictly increasing), applied unchanged to all three benchmarks.
Density proxies: Solar System enclosed mean density $M_\odot/(\tfrac43\pi r^3)$; galaxy local 3D Plummer
density; Bullet local 3D Plummer baryon density with $R=|x|$.

| $\rho_s$ [kg/m³] | solar $p$(1/30 AU) | $\phi$(30 AU) | galaxy $p$ range | galaxy width [kpc] | $\max|d^2v/dr^2|$ | Bullet $p_{\rm gas}/q_{\rm gas}$ | $\phi_{\rm gas}(T_5)$ | max gal offset [kpc] | $M_{\rm lens}/M_{\rm bar}$ L/R |
|---|---:|---:|---|---:|---:|---|---:|---:|---|
| $10^{-20}$ | 4.0000 / 4.0000 | $1.100\times10^{-19}$ | 1.000–3.645 | 19.30 | 0.685 | 1.165 / 5.20 | $3.0\times10^{-4}$ | 0.75 | 4.378 / 3.941 |
| $10^{-18}$ | 4.0000 / 4.0000 | $1.100\times10^{-19}$ | 1.000–1.208 | 21.05 | 1.239 | 1.002 / 5.20 | $2.9\times10^{-4}$ | 0.70 | 4.354 / 3.923 |
| $10^{-16}$ | 4.0000 / 4.0000 | $1.100\times10^{-19}$ | 1.000–1.002 | 21.05 | 1.248 | 1.000 / 5.20 | $2.9\times10^{-4}$ | 0.70 | 4.354 / 3.923 |

* **All three targets pass simultaneously for all three $\rho_s$**, with $\rho_s=10^{-18}$ kg/m³ the cleanest
  sweet spot: Solar System $p\to4$ ($\phi(30\text{ AU})=1.1\times10^{-19}<10^{-6}$); galaxy rotation curve smooth
  with $\max|d^2v/dr^2|=1.239$ km/s/kpc² ($\le2$, comparable to G22 $p=1$'s $1.248$ vs G22 $p=4$'s $7.564$) and
  flat $160.56$–$172.02$ km/s; Bullet peaks locked to galaxies within $0.70$ kpc ($\sim200$ kpc from the gas),
  both $p_{\rm gas}\approx1.002$, $q_{\rm gas}=5.20/5.00$, $q_{\rm gal}=5.56/5.50$, gas melted at
  $T_{\rm shock}/T_c=5$ ($\phi_{\rm gas}=3\times10^{-4}$) while galaxies stay coherent ($\phi_{\rm gal}\approx0.65$),
  $M_{\rm lens}/M_{\rm bar}=4.354/3.923$.
* **Verdict:** the G22 trade-off is resolved by the monotonic $(p(\rho),q(R))$ law without piecewise switches,
  *conditional* on using the enclosed mean-density proxy for the Solar System (the solar-wind density
  $\sim10^{-20}$ kg/m³ would return the smooth residual). The law's parameters and proxies remain
  phenomenological.

## 3n. SPARC confrontation (G24)

G24 applies the G23 $p(\rho),q(R)$ law unchanged to the real G13 SPARC sample (175 galaxies, 3391 points,
171 with $\ge5$ valid points; enclosed mean density $\rho=3M_{\rm bar}(<r)/(4\pi r^3)$; system radius =
outermost measured radius):

| model | median $\chi^2/$dof | mean $\chi^2/$dof | median fRMS | mean fRMS | median max\|d²v/dr²\| | max max\|d²v/dr²\| |
|---|---:|---:|---:|---:|---:|---:|
| G13 baseline | 11.3499 | 37.4976 | 0.1840 | 0.2811 | 13.548 | 935.694 |
| G22 sharp $p=4$ | 11.3542 | 37.0128 | 0.1810 | 0.2763 | 14.289 | 941.810 |
| G23 dynamic ($\rho_s=10^{-18}$) | **9.3787** | 38.8175 | **0.1645** | **0.2676** | **13.159** | **923.133** |

* G23 beats G22 sharp $p=4$ in **99/171 (0.5789)** and matches/beats G13 in **98/171 (0.5731)**; dynamic
  $p(\rho)\in[1.000000,3.5629]$ (inner median $p=1.0096$, outer $1.0002$; $q_{\rm system}\in[2.085,4.737]$).
  The sharp $p=4$ shows the largest curvature kink; dynamic is smoother than both baseline and sharp.
* $\rho_s$ sweep: median $\chi^2/$dof $9.7441$ ($10^{-20}$), $9.3787$ ($10^{-18}$), $9.3736$ ($10^{-16}$);
  $p_{\max}=3.9949,3.5629,1.1661$. Dense cores pull $p$ toward 4 at $10^{-20}$ (saturated, worse fit);
  $10^{-18}$ is statistically tied with $10^{-16}$ and remains the preferred sweet spot.
* **Verdict:** the G23 law survives real SPARC rotation curves without retuning, improving median fit and
  smoothness; mean $\chi^2/$dof is slightly above baseline (38.82 vs 37.50) and absolute $\chi^2$ levels are
  high (fixed $\Upsilon$, diagonal errors). Density proxy, transition window and law parameters remain
  phenomenological inputs.

## 3o. SPARC outlier forensics (G25)

G25 explains the G24 mean increase on the same 171 SPARC galaxies:

* **Means:** G13 `37.4976`, G22 sharp `37.0128`, G23 dynamic `38.8175` (G23−G13 mean increase `+1.3199`);
  medians `11.3499 / 11.3542 / 9.3787`.
* **Concentration:** net Δχ² sum `+225.708` = `+1881.597` in 73 galaxies vs `-1655.889` in 98; the **top 15
  regressions sum `+1569.780` (0.8343 of all positive Δ)**. Leaders: **UGC02953** (Δ=368.60, χ²₂₃=538.22,
  p_in=3.044, φ_in=0), **UGC06787** (Δ=214.15, p_in=3.563), **UGC02487** (Δ=158.66).
* **Cause flags (top 15):** inner-core screening 7, inner residual (r<0.5 R_out) 12, outer residual 1,
  tiny error bars 3; 13/15 have φ_inner<0.5. The regression is dominated by **massive bulge galaxies with
  dense inner cores** where p(ρ) shuts off the IR boost early, amplified in a few cases by tiny σ_v.
* **Buckets (mean χ²/dof G13→G23):** bulge 32 galaxies `57.25→88.56` vs bulge-less 139 `32.95→27.37`;
  p_inner≥1.5 18 `56.05→103.39`; p_inner<1.05 121 `28.08→28.99`; q_system≥3.5 36 `79.24→84.50` vs <3.5
  135 `26.37→26.63`; Vmax<100 83 `30.13→27.65` vs Vmax≥180 47 `66.04→73.43`.
* **Trimmed means:** removing the worst 2 galaxies by G23 χ² flips the ordering (G23 `33.660` vs G13
  `35.445`); trimming the worst 10% by Δχ² gives G23 `22.652` vs G13 `31.770`. The median improvement is
  broad-based; the mean increase is a small-sample tail effect.

## 3p. Screening proxy comparison (G26)

Nine smooth proxies for $p=1+3x/(1+x)$ with fixed $q(R)$ and $\phi(a,T)$ — A density $\rho_s=10^{-18}$,
B density $\rho_s=10^{-15},10^{-14}$, C compactness $|\Phi|/c^2$ thresholds $10^{-10},10^{-9},10^{-8}$,
D acceleration ratio $a_s/a_0=10^2,10^3,10^4$ — tested simultaneously on Solar System 30 AU, 171 SPARC
galaxies and Bullet $T_{\rm shock}/T_c=5$:

* **Solar System:** 8/9 pass $\phi(30\,\rm AU)<10^{-6}$; only C with $\Phi_s/c^2=10^{-8}$ fails
  ($\phi=6.418\times10^{-6}$). A/B/D give $p_{30}\ge3.538$ and $\phi\le1.7\times10^{-17}$.
* **SPARC:** A/B/D median `9.374–9.379`, mean `38.78–38.82`, bulge mean `88.4–88.6`; C median
  `11.114–11.354`, mean `36.948–37.013`, bulge mean `71.80–71.82`. Bulge regression is cleared by **0/9**
  proxies (G13 bulge mean `57.25`). B_rho_1e-14 and D_a_1e4 collapse $p_{\rm inner}$ in the dense-core
  outliers to `~1.0` (delta $p_{30}-p_{\rm UGC02953}=2.999/2.534$) but leave UGC02953/67/2487 at
  $\chi^2\approx538/399/411$: even $p=1$ retains $\phi=1/(1+a/a_0)$ suppression at high acceleration.
* **Potential proxy C confuses scales:** $p_{30}=3.30/1.74/1.10$ while $p_{\rm bulge}\approx3.9$–4.0 —
  bulge $p$ exceeds Solar-System $p$ (delta $-0.69/-2.20/-2.41$), despite screening the Solar System at
  $\Phi_s/c^2=10^{-10}$/$10^{-9}$.
* **Bullet:** 9/9 pass, offsets `0.39–0.70 kpc`, $\phi_{\rm gas}(T_5)\approx(2.9$–$4.1)\times10^{-4}$,
  $M_{\rm lens}/M_{\rm bar}=4.35/3.92$ (A/B/D) or $5.31/4.72$ (C).
* **Pass counts:** Solar $8/9$, SPARC overall $2/9$ (C_phi_1e-9, C_phi_1e-8), bulge cleared $0/9$,
  Bullet $9/9$, strict S/G/B $0/9$. Best $p$ separation: B ($\rho_s=10^{-14}$–$10^{-15}$) and D
  ($a_s/a_0\ge10^3$); **verdict:** the bulge regression is intrinsic to the shared $\phi(a)$ factor at
  $a\gg a_0$, not to the density proxy.

## 3q. Phi inner-asymptote check (G26b)

* **Formula divergence:** G13 boost $\mu^{-1}(x)=1/2+\sqrt{1/4+1/x}$ vs model
  $1+\phi(x)(\mu^{-1}-1)$ with $\phi=[1+x^{p_D}]^{-1}$ ($D_{a=10^4}$): at $x=2$ model `1.12197` vs G13
  `1.36603` (67 % of the excess missing); at $x=5$ 83 %; $x=10$ 91 %; $x=30$ 97 % (`1.00101` vs
  `1.03229`). This missing inner boost causes the bulge regression.
* **Variants** (fixed $D_{a=10^4}$ proxy, $q(R)$, $\phi(a,T)$; G13 median/mean `11.34991/37.49756`,
  bulge `32.134/57.247`):

| variant | φ30 | SPARC med/mean | bulge med/mean | UGC02953/67/2487 | Bullet off / φ_gas | S/G_o/G_b/B |
|---|---:|---:|---:|---|---|---|
| G26 baseline D_a1e4 | 1.71e-17 | 9.3736 / 38.8238 | 37.40 / 88.57 | 537.8 / 399.4 / 411.0 | 0.70 kpc / 2.90e-4 | T/F/F/T |
| RAR literal | 0 | 141.7692 / 1054.3256 | 103.40 / 460.00 | 494.9 / 259.5 / 665.0 | 2.55 kpc / 4.10e-4 | T/F/F/F |
| **G13-cutoff X=10,s=3** | 6.04e-12 | 11.3499 / **37.3611** | 31.75 / **56.74** | 171.2 / 184.7 / 252.4 | 1.29 kpc / 4.49e-4 | **T/T/T/T** |
| G13-exact X=100,s=4 | 1.10e-11 | 11.3499 / 37.4975 | 32.13 / 57.25 | 169.6 / 185.2 / 252.3 | 1.29 kpc / 4.49e-4 | T/T/T/T |
| power α=0.50 | 4.13e-9 | 9.9738 / 35.9273 | 25.89 / 68.57 | 352.6 / 290.8 / 330.5 | 0.92 kpc / 3.61e-4 | T/T/F/T |
| power α=0.75 | 2.65e-13 | 9.6570 / 37.0223 | 34.59 / 78.00 | 446.4 / 345.7 / 370.6 | 0.79 kpc / 3.24e-4 | T/T/F/T |

* **Verdict:** the smooth G13-matched cutoff $\phi=[1+(x/10)^3]^{-1}$ resolves the bulge tension: it clears
  G13's bulge mean (`56.74 < 57.25`), lowers the overall mean (`37.3611 < 37.4976`) and median (`11.3499`),
  keeps the Solar System screened ($\phi(30\,\rm AU)=6.04\times10^{-12}$) and Bullet locked (offset `1.29` kpc,
  $M_{\rm lens}/M_{\rm bar}=5.56/4.98$), with strict S/G/B pass. Literal RAR fails catastrophically; exact
  G13 matching only reproduces G13; softened power laws pass Solar/overall/Bullet but not the bulge target.
  The cutoff parameters $X=10,s=3$ are a global phenomenological choice.

## 3r. Graph conductance optical index (G27)

* **Graph Laplacian weak-field index:** cubic lattice with $G_{ij}=G_0(\alpha_i\alpha_j)^q$,
  $\alpha_i=\sqrt{1-2U_i}$, vacuum $c_0=1$; plane-wave dispersion from the six-neighbor stencil gives
  $k_{\rm fit}=2.005326$ ($h=0.2$) → $2.004700$ ($0.1$) → $2.004543$ ($0.05$) for $q=2$, intercept
  $1.0004161\to1.0001035\to1.0000253$, fit RMS $3.27\times10^{-7}$, anisotropy
  $2.778\times10^{-4}\to6.945\times10^{-5}\to1.736\times10^{-5}$ ($\propto h^2$). Thus $n_{\rm eff}\approx1+2U$
  emerges from the graph dispersion, but the rule check $q=1,2,4$ gives
  $k_{\rm fit}=1.00171,2.00454,4.01359$ — the coefficient equals the free input $q$, so $q=2$ is not derived.
* **Conductance saturation:** $S=[1+(x/g_c)^s]^{-1}$ matches G26b's cutoff exactly only if its input parameters
  are chosen as $(g_c/a_0,s)=(10,3)$ (conductance-fit RMS $2.92\times10^{-10}$, tautological). The graph
  propagation-speed response $\sqrt S$ at $s=3,g_c/a_0=10$ has RMS $7.392\times10^{-2}$; a free fit of
  $[1+(x/X)^s]^{-1/2}$ gives $X_{\rm eff}=7.4149$, $s_{\rm eff}=4.1014$, RMS $8.495\times10^{-3}$ — a different
  power law (halved exponent).
* **Verdict:** G27 gives a genuine conditional derivation of the weak-field coefficient $2$ from a
  conductance graph, but the edge exponent $q=2$, the strong-field index form, and the G26b cutoff
  parameters $(X=10,s=3)$ remain free phenomenological inputs.

## 3s. Time-dependent discrete Poisson/wave solver (G28)

* **Static limit:** radial finite-volume damped leapfrog ($\gamma=0.1$, $T=200$) relaxes to the direct
  discrete static solution (max difference $\le2.8\times10^{-5}$) and matches $U_{\rm stat}=GM/(c^2r)$ with
  rel L2 `7.837e-3 → 2.326e-3 → 1.116e-3` for $h=0.4/0.2/0.1$ (normalized relaxation residual $\sim10^{-5}$).
* **Causal front:** 3D cubic $51^3$ ($h=0.2, dt=0.1$, CFL $0.5$) switched-on source gives half-max front
  speeds axis `0.9524/0.9677/0.9524` and diagonal `0.9448/0.9448/0.9667` (means `0.95750/0.95208`,
  anisotropy `Δc/c = 5.679e-3`) — causal finite-speed propagation with lattice anisotropy $O(h^2)$.
* **Moving-source retardation:** periodic 1D DFT steady profile: $\gamma=0$ lag exactly `0` (symmetric);
  damped lag scales as $\gamma v$: at $v/c=10^{-3}/10^{-2}/10^{-1}$ lag `-0.00319/-0.03188/-0.31104`
  ($\gamma=0.5$) and `-0.00638/-0.06376/-0.56673` ($\gamma=1$). At Bullet $v/c=10^{-2}$ lag is 4–8 % of the
  source width $\sigma=0.8$, far too small to explain the $\sim200$ kpc G21 offset.
* **Verdict:** the linear time-dependent discrete PDE is causal, stable and reproduces lattice-scale
  retardation, but it has no acceleration scale, no $\phi(a)$-like radial cutoff comparable to G26b, and no
  nonlinear $O((v/c)^5)$ radiation reaction. Only standard retardation/viscous lag emerges; $\gamma$, source
  profile and linearity are model inputs.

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
| G12 time-deficit geometry | **works for the clock sector**: Newtonian free fall, COW phase (0.2 %) and Ehrenfest (0.998); pure time deficit gives $1\times$ Soldner deflection (ratio to GR 0.500049) and $0.670161\approx2/3$ of perihelion precession; **spatial stretching needed** for the second factor of 2 in light bending and the remaining $\approx1/3$ of precession |
| G13 galaxy rotation and clusters | **MOND-like IR floor works on SPARC** (median $\chi^2/\text{dof}$ 85.65 → 11.35, Verlinde 15.57; outer $V_{\rm obs}/V_{\rm bar}$ 2.022; BTFR slope 3.558 vs 4); **fails literal solar-system relative safety** (<10^-8 not met: 2.02e-8 at 1 AU, 1.82e-5 at 30 AU); **Coma gap not closed** (MOND missing $\times1.41$ at 1 Mpc, $\times2.86$ at $R_{90}=2.02$ Mpc) |
| G14 cosmology without expansion | **Gflux IR optical field fits Pantheon+ as well as $\Lambda$CDM** ($\chi^2/$dof 745.91/1699 vs 745.40/1699, $\Delta\chi^2=0.51$, $\beta=0.193$), far better than tired light (1.518) and clock drift (0.494); **but all static models fail the Tolman $(1+z)^{-4}$ test** (static $d_A=d_c$ → $(1+z)^{-2}$) and tired light fails $(1+z)$ time dilation; only expanding $\Lambda$CDM passes all three |
| G15 expanding time-deficit | **hybrid EdS + Gflux fits $\mu(z)$ almost as well as $\Lambda$CDM** ($\chi^2/$dof 746.61/1699 vs 745.40/1699, $\gamma=+0.547$, $\Delta\chi^2=+1.205$); **but EdS age 9.66 Gyr (hybrid 8.91) vs $\Lambda$CDM 12.36 and 38–46 % Tolman deviation at $z=1$–2**; on $\Lambda$CDM the residual $\gamma=-0.105$ is insignificant ($\Delta\chi^2=-0.338$) and AIC/BIC-penalized |
| G17 optical medium metric | **one scalar $n(r)$ reproduces the full GR light sector**: deflection to $<10^{-6}$ (iso/Soldner 2.00295, time/iso 0.500049; closes G12 factor-2 gap), Shapiro to $1.2\times10^{-4}$ ($b=1000$) / $9.1\times10^{-4}$ ($b=100$), isotropic photon sphere $0.9330127\,r_s$ and $b_{\rm crit}=2.5980762\,r_s$; finite-capacity $r_0=0.5$ shifts $b_{\rm crit}$ by $-3.74\%$; $n(r)$ functional form still assumed (G27 derives only weak-field $k=2$ given a free exponent $q=2$) |
| G18 Bullet Cluster lensing | **local IR boost fails the offset test**: baryonic peaks on gas $-201.2/+149.7$ kpc; MOND boost peaks still on gas $-198.0/+148.0$ kpc ($\sim202$ kpc from galaxies; $M_{\rm lens}/M_{\rm bar}=1.77/1.97$); CDM reference aligns to galaxies ($+0.65/-0.19$ kpc) with $M_{\rm lens}/M_{\rm bar}=5.77/4.59$ |
| G19 BAO sound horizon | **BAO rejects EdS/hybrid shape**: $\Lambda$CDM free-$r_d$ $\chi^2/$dof $=18.12/14=1.294$; EdS $=325.85/14=23.28$; hybrid EdS+Gflux plain ruler same $23.28$, radial $D_H$ rescaling $101.75/14=7.27$ and flips AP error to $-2.8/-10.1/-14.2\%$; static IR field $31.22/14=2.23$; fixed $r_d$ calibration offset $272.25$ ($\Lambda$CDM) vs $1837.69$ (EdS) |
| G20 emergent equivalence | **WEP emerges from the shared local clock rate**: $\mu=1,2,4$ all fall at $a\approx-5.015\times10^{-7}$ m/s² (0.4 % of $-\alpha\alpha'$ / $-\nabla\ln\alpha$ / $-\nabla\Phi$); lattice-dispersion Eötvös $\eta_{14}$ falls $3.87\times10^{-2}\to9.80\times10^{-3}\to2.72\times10^{-3}\to9.60\times10^{-4}$ for $h=1,0.5,0.25,0.125$ (near $h^2$, exponent 1.85), $\to0$ in continuum; energy drift $1.9\times10^{-7}$, charge $10^{-14}$; massless pulse travels at $\sim1$ |
| G21 information field dynamics | **collisionless dynamical $I(x,t)$ fixes the Bullet offset**: causal $\tau=0.652$ Myr tracks gas ($-0.74/-0.72$ kpc); slow $\tau=10/100/300$ Myr lags $4.9/54.7/94.8$ kpc; comoving $I_{\rm init}=5\rho_{\rm bar}$ peaks at galaxies ($+1.29/-0.27$ kpc, $M_{\rm lens}/M_{\rm bar}=5.44/4.87$); two-branch $t_{\rm share}=8$, causal probe phase $4.15\times10^{-4}\to16.28$ vs instantaneous $4\to24$, causal linearity $3.6\times10^{-14}$ vs 50 % interference cross term |
| G22 phase-transition information field | **condensate switch locks Bullet peaks to galaxies without manual decoupling**: heat melts central gas ($\phi_{\rm gas}$ falls $0.542\to0.032$ smooth, $0.912\to10^{-4}$ sharp over $T_{\rm shock}/T_c=0.5\to5$), cool galaxies remain coherent ($\phi_{\rm gal}\approx0.65/0.92$), peaks align to galaxies ($+0.70/-0.11$ to $+0.64/+1.32$ kpc smooth; $-0.26/+0.39$ kpc sharp), $M_{\rm lens}/M_{\rm bar}=4.28/3.87$–$4.37/3.98$ smooth and $5.19/4.60$–$5.41/4.95$ sharp; **Solar System:** sharp $p=4$ gives $\phi=1.68\times10^{-31}$ (1 AU) / $1.10\times10^{-19}$ (30 AU), smooth $p=1$ gives $2.02\times10^{-8}$ / $1.82\times10^{-5}$ (30 AU not $<10^{-6}$); **galaxy toy:** smooth transition width 21.05 kpc with curvature 1.25 vs sharp 4.15 kpc / 7.56 km/s/kpc², both flat 160–178 km/s |
| G23 dynamic exponent screening | **one smooth monotonic law $p(\rho)$, $q(R)$ resolves the G22 trade-off**: all $\rho_s=10^{-20}/10^{-18}/10^{-16}$ kg/m³ pass all three targets; Solar System $p(1/30\text{ AU})=4.0000$, $\phi(30\text{ AU})=1.10\times10^{-19}<10^{-6}$; galaxy ($\rho_s=10^{-18}$ sweet spot) $p\in[1.000,1.208]$, width 21.05 kpc, $\max|d^2v/dr^2|=1.239$ km/s/kpc² ($\le2$), flat 160.56–172.02 km/s; Bullet peaks locked to galaxies within 0.70 kpc, $p_{\rm gas}=1.002$, $q_{\rm gas}=5.20$, $q_{\rm gal}=5.56$, $\phi_{\rm gas}(T_5)=2.9\times10^{-4}$, $M_{\rm lens}/M_{\rm bar}=4.354/3.923$; strictly monotonic in $\rho$ and $R$; caveat: depends on Solar-System enclosed mean-density proxy |
| G24 SPARC dynamic screening | **G23 law survives real SPARC without retuning**: G13 baseline median/mean $\chi^2/$dof 11.3499/37.4976, G22 sharp $p=4$ 11.3542/37.0128, G23 dynamic **9.3787**/38.8175; median fractional RMS 0.1840/0.1810/0.1645; transition curvature medians 13.548/14.289/13.159 (sharp has largest kink, dynamic smoothest); $p\in[1.000000,3.5629]$, $p_{\rm inner}$ median 1.0096 vs outer 1.0002, $q_{\rm system}\in[2.085,4.737]$; beats p=4 in 99/171 (0.5789), matches/beats G13 in 98/171 (0.5731); $\rho_s$ sweep median $\chi^2/$dof 9.7441/9.3787/9.3736 and $p_{\max}$ 3.9949/3.5629/1.1661 — $10^{-18}$ tied with $10^{-16}$ and avoids p→4 saturation of $10^{-20}$ |
| G25 SPARC outlier forensics | **G24 mean increase is a localized massive-bulge / inner-core tail**: net Δχ² $+225.708$ = $+1881.597$ in 73 galaxies vs $-1655.889$ in 98; top 15 regressions sum $+1569.780$ (0.8343 of positive Δ), led by UGC02953 (Δ=368.60, p_in=3.044, φ_in=0), UGC06787 (Δ=214.15, p_in=3.563), UGC02487 (Δ=158.66); top15 flags inner-core screening 7, inner residual 12, outer 1, tiny error bars 3; bulge 32 mean 57.25→88.56 vs bulge-less 139 32.95→27.37, p_in≥1.5 18 56.05→103.39, Vmax≥180 47 66.04→73.43 vs dwarfs 30.13→27.65; trimming worst 2 by G23 χ² flips ordering (G23 33.660 < G13 35.445), worst 10% by Δ gives 22.652 vs 31.770 |
| G26 screening proxy comparison | **no smooth proxy clears all scales**: Solar 8/9 pass (only C_phi_1e-8 fails at φ=6.42e-6); A/B/D SPARC median 9.374–9.379, mean 38.78–38.82, bulge mean 88.4–88.6; C median 11.11–11.35, mean 36.95–37.01, bulge mean 71.8; bulge cleared 0/9 vs G13 57.25; Bullet 9/9 (offsets 0.39–0.70 kpc, φ_gas≈3–4e-4); C confuses scales (p_bulge≈4 > p30=3.30/1.74/1.10), while B_rho_1e-14 and D_a_1e4 separate p30≈4.0/3.54 from p_bulge≈1.0 and UGC02953/67/2487 stay at χ²≈538/399/411 because p=1 still retains φ=1/(1+a/a0) suppression; strict S/G/B 0/9 |
| G26b phi inner-asymptote check | **G13-matched cutoff resolves the bulge tension**: at a/a0=2 model boost 1.12197 vs G13 1.36603 (67 % excess missing), at a/a0=30 1.00101 vs 1.03229 (97 %); smooth φ=[1+(x/10)^3]^(-1) gives φ30=6.04e-12, SPARC median/mean 11.3499/37.3611 (< G13 11.34991/37.49756), bulge 31.75/56.74 (clears G13 32.134/57.247), UGC02953/67/2487 171.2/184.7/252.4, Bullet offset 1.29 kpc, φ_gas=4.49e-4, M/Mbar=5.56/4.98 — strict S/G/B pass; literal RAR catastrophic (median 141.77, mean 1054.33); exact G13 match X=100,s=4 equals baseline 57.25; power α=0.50/0.75 pass Solar/overall/Bullet but bulge means 68.57/78.00 remain above 57.25 |
| G27 graph conductance optical index | **weak-field k=2 emerges conditionally; saturation does not derive G26b**: cubic graph G_ij=G0(α_iα_j)^q discrete dispersion gives k_fit=2.005326→2.004700→2.004543 for h=0.2/0.1/0.05 at q=2, intercept 1.0004161→1.0000253, RMS 3.27e-7, anisotropy 2.778e-4→1.736e-5 (∝h²); rule check q=1,2,4 gives k=1.00171/2.00454/4.01359 so q=2 is a free input. Saturation S=[1+(x/gc)^s]^-1 matches G26b only at input (gc/a0,s)=(10,3) (cond RMS 2.92e-10, tautological); graph speed response √S at s=3,gc=10 RMS 7.392e-2; free fit gives X_eff=7.4149, s_eff=4.1014, RMS 8.495e-3 (different power law) |
| G28 time-dependent discrete Poisson | **causal linear wave/Poisson solver works but gives no G26b cutoff or Bullet offset**: radial damped relaxation matches U=1/r with rel L2 7.837e-3→2.326e-3→1.116e-3 for h=0.4/0.2/0.1 (max time-direct diff 2.8e-5, residual ~1e-5); 3D cubic causal front speed axis 0.95750 vs diagonal 0.95208 (anisotropy 5.679e-3); moving-source steady DFT lag: γ=0 gives 0, damped lag scales γv: at v/c=1e-2 lag -0.03188/-0.06376 (γ=0.5/1.0) vs σ=0.8 (4–8 %), v/c=0.1 lag -0.311/-0.567; no acceleration scale/cutoff and no O((v/c)^5) radiation reaction |

## 5. Summary in one sentence

A scalar, irrotational, one-way flux model reproduces the *static* gravitational field (G01–G04, G07a) to
$10^{-4}$–$10^{-5}$, but the *dynamic* two-body sector requires from the outset a derivative (velocity-dependent,
1PN tensor/gravitomagnetic) coupling — position-only retardation fails at $O(v/c)$, position extrapolation
fails at $O((v/c)^3)$, and the one-way $c\pm v$ asymmetry is only a kinematic rescaling (G07b–G08b) — while the
1PN Einstein–Infeld–Hoffmann structure restores momentum conservation, the $3\pi r_s/[a(1-e^2)]$ precession and
the gravitomagnetic (vorticity/frame-dragging) content that G06 showed a vortex flow lacks. The minimal viable
emergent gravity therefore needs: a discrete action for $\Phi$ (G31), a tensor $g_{0i}$ (vorticity)
sector (G30), a nonlinear dynamical metric equation for $O((v/c)^5)$ (G32; G28 supplies only the linear time-dependent discrete wave/Poisson solver), a regularized core for multi-body
non-linearity (G29), and — as G12/G14 isolate — a derivation of the spatial stretching $g_{rr}=1/\alpha^2$:
the local time deficit alone supplies Newtonian gravity, the COW phase, $1\times$ (not $2\times$) light
bending and $2/3$ (not all) of the perihelion precession.
