# AT Project Memory — Open Problems

Open problems, the four questions the next prompt can begin from, the reclassified (solved) problems and the two
structural counts (generation count, mass hierarchy). Split out of `Docs/NewChat_Start.md` on 2026-10-11 and kept
current.

Current state and status table: `Docs/NewChat_Start.md`. Active programs: `Docs/NewChat_ActivePrograms.md`.
Audit catalogue: `Docs/AuditIndex.md`.

---

## Next questions — where the next prompt can begin

  1. **Does any observable read the lattice dispersion inside the band?** QM_011's verdict is conditional on "no": if
     one does, the fold's position becomes observable.
  2. **Why does the clock composition multiply?** The clock law's form is fixed only up to the density-to-potential
     map; the weak field cannot answer it, so the route is multiplicativity or the compact-object measurement (G_072).
  3. **May a cell be empty?** Every G_078 bound is conditional on it, and no surviving datum probes that regime.
  3b. **What is the lattice spacing — and does it need to be supplied at all?** G_103 answered the ontology question
     (the surviving sector is a **FIELD**, and the ring is a **DISCRETISATION**), which converts G_097's "the link's
     length is supplied by nothing" into the standard discretisation input: the hop. **6 of 8** readouts are invariant
     under a four-fold change of sampling density and the **2** that are not scale as `h^p` with `p` measured at
     **0.999** and **2.000**. G_104 then **constructed the continuum limit and confirmed it is second order**
     (`∂ₜρ = D∂ₓ²ρ`, errors `6.323E-004 → 1.577E-004 → 3.940E-005 → 9.850E-006` at N = 24 → 192, orders
     **2.003 / 2.001 / 2.000**), so the limit is well defined and the discrete equation is a **discretisation**, not
     a physical graph. The question left open is whether anything in the theory fixes `h` or the coefficient
     **D = εh²/τ**: **neither is supplied**. A **new** open item is the **dimension mismatch** the field reading
     exposes — the geometric maps use **d = 3** while the sampled coordinate is **1-D**. Referee test: a surviving
     structure that **reads a distance** (support radius > 1 *with* a wiring residual) would make the sector a
     genuine **HYBRID**; a derivation of `h` or `D` from a surviving structure would close 3b.
  4. **What sets the component count? — ANSWERED BY G_082: NOTHING THE THEORY CONTAINS.** No allowed primitive detects
     a cut, the class **conserves** the component count and never produces it, and the union of a solution is a solution,
     so it is an **initial datum of the substrate**. And it is a **gauge for everything local**: **0** observables read
     it, changing it changes the local read shape by **0** and every ratio by **0**, and the only moving local quantity
     is a **uniform shift** (`c^(−1/d)`) that no observable reads — so `c = 1` is a **coordinate choice for 23 of 29
     claims (0.793)** and a physical statement for the **6** in the transport layer. By the stated rule — every local
     observable is `c`-invariant — **`c` is unphysical**, with one disclosed exception: a **global** reachability test
     can read it. **The question this handed on was "is the continuity law part of the theory or of the coordinate
     choice?", and G_083 answered it: COORDINATE CHOICE** — see below.
  5. **What is the surviving sector's content, after the structure is stripped?** G_084 stripped every non-observable
     layer — connectivity, the component count, the transport layer, the continuity law, the flux — and measured the
     smallest theory that reproduces every surviving observable: **one state variable and three equations**, with
     **8 of 8** readouts reproduced, **observable fidelity 1.000** and **0** loss (7 of 10 named quantities removable;
     **3 of 6** equations supply no readout; a minimum cover of 3; the cost **6 dissolved claims and 0 refutations**).
     G_085 weighed the **two maps** that core keeps and found them observable **only through the composition `W ∘ f`
     and the source `f′`** (one **gauge** — the compensated shift — two **coordinates**, one **undetermined** physical
     parameter, the free room; `MapRedundancyRatio = 3.000`). G_086 then asked whether those two objects are really
     two, and the answer is **ONE FUNCTION OF THE DENSITY**: every readout is recomputed from the **rate kernel
     `K(ρ) = W(f(ρ))`** with **no potential map and no clock map** — the potential **defined** as `ln K` (the sector's
     own statement `g00 = −K²`) and the source as its gradient — and **8 of 8** come back (six bit-identical, two at the
     1-ulp `ln∘exp` rounding). So `S = (ln K)′` holds for the sector's law to **9.021E-013** and fails by a **measured
     field** for the free room (**7.636E-002**) and a GR-shaped law (**1.308E+000**), with the failure confined to the
     source-carrying readouts; the λ family (the same rate, a different split) shows the collapse is a property of the
     sector's content, the acceleration excluding every member but `λ = 1`. **And the mismatch field is proportional to
     `ln ρ`, so it vanishes at the mean density — exactly where the pinned data live** (**1.671E-010** against
     **7.636E-002** elsewhere): the structural reason the anchors are blind to the free room. `ObservableKernelDimension
     = 1` for the sector's law and **2** in general, the deciding parameter being the free room. **And G_087 refuted the
     possibility of deciding it by measurement:** the free room's signature at **J0740+6620** is **1.166E-002** against
     the AT/GR separation **1.256E-001** — a factor **10.8 below** the effect the same programme is already chasing — the
     smallest detectable extension at 3σ is **|c| = 4.6** for the current NICER-class timing (**no constraint**) and
     **0.7** for a direct 1 % surface-redshift measurement, and **below |c| = 0.72 the recorded compactness error alone
     vetoes the decision at any redshift precision** (a unit extension mimics **16.65 %** of compactness against the
     recorded **3.661 %** error). The most sensitive probe is the **AT/GR comparison itself** (**3.109E-001** per unit
     `c`), since its own value is already second order. **And G_088 searched seven domains for an observable not
     degenerate with the redshift and refuted every one:** of **8** observables across higher derivatives, tidal
     effects, clock transport, compact-object profiles, multi-compactness comparisons, dynamics and mixed
     gravity/clock, **4 are mathematically independent — the measure being the POWER of the potential (the rate 2, a
     first gradient 1, and the kernel's second derivative 0 because `d²(ln K)/dA² = c` EXACTLY) — and 0 are
     independently measurable**, because the derivative route *is* the compactness whose error vetoes the redshift, the
     interior's **×4.7** larger signature is **hidden**, the transport **telescopes** into the value difference
     (residual **2.776E-017**), and the drift's rate is **unfixed**. **A second target is not sufficient, by a count**
     (`N` equations in `N + 1` unknowns; the gain only `√N`, **2.24** at five), and the mixed route separates the
     unknowns **by precision alone** (**|c| = 0.89**, which is G_087's veto from the compactness side). **So the
     classification applies: `KernelDimension` is EMPIRICALLY UNDECIDABLE within the surviving sector** — the
     mathematical separation is real and named, the measurement is absent. **The open question is therefore a
     measurement that does not exist:** a reading of the clock law's **curvature** (which would read `c` directly) or a
     **drift whose rate the theory fixes** would reverse the verdict; alternatively a surface redshift better than about
     **half a per cent** with a far better compactness, or a **second target with an independently measured
     compactness**. Referee test: a non-collinear observable that is measurable and not routed through the compactness,
     a signature larger than the separation, or an independent      compactness for a second target. **And G_089 answered the manipulation question for the CHANNEL rather than for
     the possibility** (the hypothesis was assumed true, and arguing from the previous refusals was forbidden): the
     inverse problem gives the lever arm — **1 %** of clock costs **3.030 %** of local count, so the clock is **damped**
     — the uniform gravity direction is **not in the class** while a transfer between neighbours **is**, of **8**
     channels **1** is actuatable (the class's own count transfer) and **3** control the kernel **without an actuator**
     (the link structure, which no primitive detects; the component count, conserved in **0** operations; the kernel's
     curvature, which **is** the extension and which nothing measures). **The general result is that the unobservable
     controls are exactly the CONSERVED INPUTS, so among the controls nothing is actuatable, while every actuatable
     quantity is one the observables read** — because the actuator is a transfer of count and a transfer **is** a change
     in the density. The sector prices a **source exactly** (residual **0.0300**) and a **redistribution at nothing**.
     **So the open question is a requirement rather than a primitive:** an operation that changes a **conserved input**
     (the link structure, the component count, the total) or one that changes a **parameter of the law** (the kernel's
     curvature, the only channel that would be both effective and unobservable in situ). Referee test: an operation that
     creates or removes count (which the ledger would detect and which would give a global clock shift), one that
     changes the link structure or the component count, or a measurement-free channel through the curvature. **And G_090
     derived the mechanism** for direct density control without ordinary mass movement: the inverse requirement (the
     transports span **all 95** conserving changes on a connected substrate, so a conserving density change **is** a
     redistribution), the candidate split (**8** functions of the distribution, **1** impossible by arity, **1** with no
     actuator), the oscillation family refuted by **averaging** (the summed modulation is **0.0**), the absence of any
     **energy functional** for the density, and the single amplifying regime being the **unmeasured curvature**. **The
     requirement for a channel that would survive is therefore precise: a NON-DIVERGENCE operation, an actuator for a
     CONSERVED INPUT, or one for a PARAMETER OF THE LAW.** **And G_091 closed that exception:** the curvature's coupling
     to every state-based process is **exactly zero because it has no state-dependence** — the same at every density,
     potential and site — while its effect on **both** clock and gravity is large (**3.109E-001** per unit curvature at
     the largest), and it is **observable in principle and not in practice**; so it is a **parameter**, and an actuator
     would have to change a **coefficient of the law**. **And G_092 closed the reduction's control side:** the three
     roles were separated and **measured on three different objects** (the readouts, the update relation with the class's
     reach `n − c`, and the operation set), with **observable-reduction arguments** and **"not observed, therefore
     irrelevant"** both forbidden. Of **17** structures removed or demoted across G_080–G_091, **7** are observable,
     **5** dynamical and **1** actuatable — and the columns come apart in **both** directions (the maps are read through
     **6** readouts and leave the update at exactly **0**; the count leaves every readout at **0** and moves the reach
     **95 → 94**) — but **no structure is actuatable and unobservable**. **Control needs three and can set one:** the
     state, the link set and the operation's **own rule** are preconditions, and the single settable structure is the
     **state**, the object the readouts already read — because an operation's **output** is the observable's **input**.
     **The full pre-reduction theory adds 0 actuatable channels** (the reduction changed no operation, only bookkeeping),
     and the three structures that move the evolution without moving a readout can only **take reach away**
     (`n − c`: **95/95**, **94/95**, **92/95** at `c = 1, 2, 4`). **The residual question is narrow:** an operation
     whose **argument list** contains a link, a count, a flux or a phase — which would make one of them actuatable — or a
     measurement that decides the **kernel's second component**, the one row where **read** and **decidable** come apart.
     Referee test: an operation that writes the link set or the rule, or a surface-redshift measurement below the
     compactness veto. **And G_093 weighed the reduction on the four axes together** — observables, evolution, control
     and **closure** — with the question's three rules in force (**no observable-reduction argument**, **no "not
     measured therefore irrelevant"**, and **no assumption that the minimal core is complete**). Theory **A** (the
     observable-minimal core) and theory **B** (the full pre-reduction theory) **differ on no measured axis**: the same
     readouts (worst difference **0.000E+000**), the same evolution (**exactly 0.000E+000**), the same **95** reachable
     operations and the same **7** inputs — because the flux, the conservation statement and the ledger are **implied by
     the operations themselves** (the layer's identity holds exactly). The matrix has **four** measured columns over
     **19** structures — observable **7**, dynamic **5**, actuator **1**, **closure 10** — with the first three **read
     from G_092's rows** so the two audits cannot drift, removal costing closure in exactly **2** **definitional**
     places, and **3** structures **absent**. **The search finds 3 structures** dynamically essential and observably
     redundant, so the success criterion is met while adding no channel; and of the four paths the question names,
     **3 are required for closure** (the memory channel, the theta chain and the unified action) and **1 is closed**
     (mode locking, because a locked mode **is** the occupancy). **The three cores are three different sets** —
     **7**, **5** and **10**, surpluses **1 · 1 · 3** — so the failure criterion is refuted; and **the closure
     surplus is absent**: exactly **3** structures are required for completion while being neither observable nor
     dynamical **nor actuatable** — **memory channels**, the **vector sector** (on the cubic substrate M_012) and the
     **unified action** — and the theory has **none** of them. **So the open concern is answered in the negative:** the
     reduction removed derived bookkeeping only, and what completion lacks is three structures the theory never had.
     Referee test: a derivation of connectivity, of the map, of the clock law's shape or of the phase grid from the
     surviving vocabulary; a measurement deciding the kernel's second component; or a demonstration that the vector
     sector follows from the ring, which E_004 refutes by the irrep dimension. **And G_094 priced the closure itself**
     — whether filling those gaps would change a physical prediction or only the description — with neither easy answer
     allowed (**closure is not assumed to change physics**, and **not assumed to be only elegance**). Each gap was
     closed **hypothetically** in the strongest form the surviving audits support: a structure **carrying the
     coefficient** for the memory channel, E_004's **T1(3) with the curl form** for the vector sector, the **derived
     grid** for the theta sector, and the object that would **derive the map and the kernel** for the unified action.
     **Four of the six readout sets move** — the redshift (**2.802E-001 → 2.718E-001**), the acceleration
     (**6.584E-002** relative), the neutron-star comparison (reaching **8.405E-003** against a **1.256E-001**
     separation) and the manipulation results (**one channel**) — while the **clock rate** does not move at all
     (at the mean density the kernel is **exactly 1** for *every* coefficient) and the **cosmology** set moves by
     **1.666E-010** against the redshift's **8.405E-003**, **eight orders of magnitude** smaller. **The classification:**
     **1** gap changes an observable (**7** of 8 readouts, largest **3.109E-001** relative per unit coefficient), **2**
     change the interpretation only, **1** changes nothing here; the kinds are **2 physics / 0 dynamical** (measured as
     empty) **/ 2 mathematical / 0 documentation**; and the gains are **7 readouts / 0 / 1 channel**. **The counterfactual,
     ordered by threshold:** a **capability** first (no instrument at all), then the redshift at **|c| ≥ 0.216**, then the
     **decisive** comparison at **|c| ≥ 3.386**, and a **cosmology consequence never**. **So the remaining question is
     conditional rather than open:** the theory carries coefficient **zero** today, so a closure returning that value
     would change **nothing** and only improve the derivation — while any other value **reopens the manipulation
     thread** through the one gap that carries every observable consequence the closure has. Referee test: a closed
     memory channel returning coefficient zero (which would make the answer *elegance only*), a demonstration that the
     vector sector couples to the time sector's readouts, or a cosmological observable sensitive to the kernel **away**
     from the mean density. **And G_095 asked what fixes the memory coefficient itself** — the one value the whole
     closure thread turns on — with two routes **excluded by the question**: the coefficient may **not be set to zero**
     and may **not be fitted**. Of **7** candidate **selecting principles**, **4** are in the surviving theory, **1**
     would select a unique value, and the **intersection is 0**. **The one that would select is multiplicativity** — the
     clock composition multiplying — and it selects **uniquely**: the sector's law composes to **4.441E-016** while the
     best competitor fails at **3.960E-002**; but the chain's own uniqueness audit classes the property
     **'COMPLETELY FREE' at 1 of 9 laws** and states it is **absent rather than imported**. **The coefficient is bounded
     on one side only:** monotonicity requires **λ < 2.002** (measured by bisection against **2.000** analytically, the
     **0.1 per cent** gap being the sampler's), while the **negative side has no bound at all**; the second-order
     coefficient is a **class** shared by **3 of 9** laws; conservation **cannot see** the coefficient at all (it is
     applied at **read** time); there is **no flow** for it, so **'fixed-point selected' is undefined rather than
     false**; and at **λ = −2** the second order **coincides with GR's**, so the theory fixes a **point to avoid**
     rather than a value to take. **The classification is empirical on all four counts**, the coefficient introduces
     **0** new observables and reopens **no** channel by itself (coupling exactly **0.0**), and it is **empirically
     consequential** all the same — the target prediction spreads from **1.280** to **27.044**, **207 times** the AT/GR
     separation. **So the open question is not a number but a derivation, and it is the sector's oldest: why does the
     clock composition multiply?** Referee test: a derivation of the composition law (which would force the coefficient
     to zero and turn the failure into a success), a measurement fine enough to see the second order at the target, or a
     flow that takes the coefficient as a variable. **And G_096 tested whether the surviving structure can DERIVE that
     principle** — every count computed on the **96-cell ring alone**, the cubic substrate unused, and no new primitive,
     field, source term, action or mechanism, with a negative result explicitly acceptable. **Task 1:** of the **5**
     objects of the minimal core, **0** implies the requirement. **Task 2:** the ring carries **49** distinct potentials
     (clustered at **1e-12**; **78** exact-keyed and reported as artifact-prone), so the admissible family's dimension is
     **47 — exactly, without a tolerance** — while the coefficient matrix's rank is **9 and drifts across its band**,
     making it a resolvability measurement that is **not quoted** as a dimension. **Task 3, the family-dimension
     evolution table: 47 → 47 → 47 → 47 → 47 → 47 → 0** — six surviving constraints remove **zero** dimensions, and the
     two rows that *would* collapse the family are the **same premise** as multiplicativity, since all three say
     `ln K = A`; what genuinely survives is the **zero set**, which **4 of 4** configurations satisfy across all **11**
     tested laws and which therefore constrains nothing, while the ratio is measured as **free**. **Task 4:** the defect
     on the ring's own pairs is **2.798629E-002** for the reference member against **5.551115E-017** for the sector's law
     — the `ln∘exp` **rounding**, not exact zero. **Task 5: 7 selectors, 4 surviving, 3 forcing, intersection 0.**
     **Task 6: 47 before, 0 after.** **Task 7: ASSUMED.** **So the requirement is independent information that the
     surviving structure does not have — and the remaining question is whether the primitives themselves (Difference,
     Actualization, the generation relation, count conservation) can produce a composition law, which no surviving
     derivation does.** Referee test: a derivation of the composition law from the primitives (which would turn the
     failure into a success), or a surviving constraint that removes family dimensions, which the cascade measures as
     empty. **And G_097 asked the motion question the chain had left untouched** — whether observed spatial motion can be
     derived as **pattern propagation on the 96-cell ring**, with the sharpest constraint coming from the question itself:
     **distance must be derived, not assumed**. It leans on **NP_092** rather than re-deriving it: propagation is not
     transport, everything appears to move, and the velocity is the group velocity in units of **one link per tick**. **The
     measurement the whole question turns on is what the law does to a pattern:** the excess is **conserved exactly**, the
     peak **falls**, the width grows **as √t** with coefficient equal to the step size, and **the centroid moves by exactly
     0.000E+000 at every tick**, while the mode symbols are **non-positive** — so the evolution is a **diffusion** and
     **motion cannot come from the law**. **Distance is ASSUMED**: of four candidates exactly one is derived — the
     potential difference — and it is a difference of **states, not positions**; the graph distance inherits the assumed
     link set and the hop's **physical length** is supplied by nothing. **The worldline is BOUNDARY**: the pattern is
     identifiable, a **position** is not (**4** of 8 readouts read the labelling and **4** are frame-invariant), and the
     **tick** is the sector's deepest structural boundary. **The velocity's bound is derived and its value and unit are
     not** (a 1-dimensional amount, two directions, in units of one link per tick). **And the information is not
     recoverable:** the ring's **48** mutually independent transfers commute, so **48! = 10^61.094** histories give
     bit-identical observables. **The reduction costs nothing (loss 0)** — because the sector has **no readout of a
     pattern's absolute position**, so **motion is the motion of a label**. **So the open question is two-level and the
     audit refuses to collapse it:** what would be needed is a structure that fixes the **physical length of a link**, a
     **derivation of the tick**, or a **positional readout**. Referee test: any of those three. **And G_098 asked the
   narrower question that leaves open** — whether the surviving structure contains a **derived carrier for DIRECTED
   propagation** — with every count on the ring, the cubic substrate forbidden, and a negative result explicitly
   acceptable. **The answer is stronger than a negative result about selection: the direction is not REPRESENTED.**
   Every link is written as an **ordered pair** with `a ≤ b`, so the orientation is discarded when the link set is
   written down, and the operator built from it is **symmetric, measured four independent ways**: `max |L[i][j] −
   L[j][i]| = 0`, `max |symbol(k) − symbol(N−k)| = 2.665E-015` (no mode rotates), every cell has **2** links with a
   single distinct degree, and the link set stores **no orientation**. **The transport/diffusion ratio says it in one
   number:** **T = 0.000E+000** for every mode the surviving structure supports (the numerator never leaves zero while
   the width grows **2.000**) and **0.368** once an orientation is supplied from outside. **The missing information is
   ONE BIT** (a global chirality; **96** bits link by link) and the sector supplies **none**. **Without labels the
   transport measure disappears** — a centroid is a function of the index — leaving **2** of **4** quantities and **0**
   transport quantities. **And it costs no observable:** the loss with diffusion alone is **0**, because the flux, the
   sector's one directed object, is read by **0** observables. **So the remaining question is a single bit of structure
   whose price in observables is zero.** Referee test: an orientation carried by the link set, a surviving rule that
   fixes which transfer happens, or an observable that reads the flux. **And G_099 asked whether orientation itself is
   derived or supplied** — with the ring's own **automorphism group** as the instrument: **192** automorphisms, **96
   rotations and 96 reflections**, a reflection being exactly the map that swaps A→B for B→A. **Its answer refutes the
   obvious reading.** The state preserves **2** of the 192 and breaks **190** — which looks like a handedness until the
   reflection it preserves turns out to be the one through **its own axis**: **max |ρ_i − ρ_(N−i)| = 6.661E-016**,
   below the **1e-12** equality rule, so the configuration is **PARITY-EVEN** and the 190 broken elements measure the
   field's **localisation**, not a handedness. The **law** commutes with **192 of 192** (worst **2.220E-016**). The
   chirality account is therefore **0 bit**, measured source by source, and one **added** orientation bit buys **0
   observables**, reduces **none** of the **48!** degeneracy and enables **1** transport quantity at ratio **0.3682**
   that nothing reads. **What survives is parity, not handedness:** **3** parity-odd readouts pass every reduction —
   and all three are **two-site differences**, which are odd **by construction**, so a signed field direction is
   derived while no handedness of the source is. **So the question is split into two levels and the audit refuses to
   collapse it:** orientation as a **FIELD** is **DERIVED**; the **chirality of the configuration** is **ASSUMED**
   (measured absent); orientation as a **TRANSPORT RULE** remains **ASSUMED**. Referee test: a chirality of the
   configuration **above** the equality rule, an orientation carried by the link set, or a readout of the flux. **And
   G_100 asked whether that derived, observable field ACTS** — the only question the chain had left — with the design
   stated first, because it is the difficulty: **the field is a function of the state**, so it cannot be varied while
   the state is held fixed, and a correlation between a field and an update is **guaranteed by construction and
   measures nothing**. What decides it is whether the field has **independent degrees of freedom** and whether the
   **transport measure** moves with it. **The partition the field defines has DIMENSION 1**, measured on two
   **different** states that share the field (**2.776E-017** against the **1e-12** rule): the field fixes the state up
   to a positive **scale** — the coordinate G_085 named — and inside the partition the evolution differs by **exactly**
   that scale (**0.000E+000**). **The sensitivity is zero at the rule:** **max |dT/dO| = 5.334E-013** over **7** swept
   members with **7 of 7** widths defined and the largest numerator **1.066E-014**, because the first moment of the
   update vanishes **identically by summation by parts** and what remains is that vanishing's rounding. **The coupling
   table has two halves and only one is dynamical:** the descriptive half is **strong** (Pearson **r = 0.909**, signed
   overlap **0.912**), the dynamical half reads **exactly zero** — the operator's **9 216** entries, its symbol
   spectrum and its conservation statement are **state-independent** — and the law leaks **no parity**. **The reversal
   is a symmetry of the law:** the ring reflection moves **every** state output by **0.000E+000**, read at each
   orientation's **own mirrored site** the two are **bit-identical in all 8 readouts**, and the one difference visible
   at the sector's fixed site **closes** by a factor of **4**. **So the field is CORRELATED with the update and
   CONNECTED to nothing**, and removing the orientation costs **2 observables, 0 law objects and 0 transport
   quantities**. Referee test: a **state-dependent law** (an update that takes the field as an argument), a **transport
   quantity with a non-zero numerator** on some member of the family, a **parity leak** in the update, or an
   **observable that reads the flux**. **And G_101 counted the state space itself** — the one question the whole chain
   had left — and the instrument is deliberately unglamorous: **the Jacobian of each surviving quantity against the
   state, with the tolerance written down**, because a rank is only a dimension when it does not move with the rule it
   was taken at (G_096). **The answer requires three counts that are easy to conflate, and the audit keeps them
   apart:** **96** COMPONENTS, **95** MOVING directions (the dynamics' rank) and **1** CONSERVED direction (the uniform
   mode, whose symbol is **exactly 0.0**) — with **ONE INDEPENDENT STATE COORDINATE**. **Of 11 state-like quantities,
   1 IS the state, 4 are INVERTIBLE REPARAMETRISATIONS** with full rank **96** and kernel **0** — the potential
   `A = (1/d) ln ρ`, the rate kernel `K`, `g00 = −ρ^(2/d)` and the clock rate `ρ^(1/d)`, every one a strictly monotone
   cell-by-cell map whose inverse is **closed form**, so **a change of variable cannot add a degree of freedom** — **and
   6 are functionals with a kernel**: **1** for every operator that differences (the constant, i.e. the count's
   **SCALE** — the very direction G_100's partition lost), **95** for the total count, and **92** for the readouts,
   which see only **4** directions of **96** (G_086's kernel collapse, as a rank). **The rank is flat across nine
   decades of tolerance** because the band's edges are the **spectrum's own magnitudes** (**4.282154E-003**), not the
   rule. **And the removal test agrees:** of **10** structures removed one at a time, **exactly one family — the link
   set — enters the evolution** (residuals **1.200E+000** for a cut and **2.569E-003** for complete removal), and the
   three maps supply **12 readout-losses over three parts** while moving **no** update. **Rebuilding the whole sector
   from the state alone costs 0 observables, 0.000E+000 of evolution and 0 control** (the reach unchanged at **95**,
   the one actuatable structure being the state). **So the answer is ONE DEGREE OF FREEDOM — the sector is a FIELD, not
   a collection of fields** — and the audit reports **beside it** the description's **6** independent inputs, of which
   **1** is a state coordinate and **5** are not (the tick, the step, the law's coefficient — the free room, **5**
   members — the link set and the labelling), so that "one degree of freedom" is not misread as "a self-contained
   theory". Referee test: a quantity that is **not** a function of the occupation, a **second field** the readouts
   depend on, or a **structure that enters the evolution and is not an input**. **And G_102 asked whether anything
   GENERATES a second direction** — a two-armed test, because two claims are in play: a quantity that **IS** a function
   of the state cannot add one (its Jacobian has **96** columns, so **stacking** it with the state leaves the rank
   unchanged), and a quantity that is **NOT** can be varied with the state held fixed, where the only thing that makes
   it dynamical is whether the **evolution** reads it. **16 candidates**: **6** functions of the state (the orientation
   field **95/1**, the acceleration **95/1**, the excess **95/1**, the total count **1/95**, the flux's divergence
   **95/1**, the readouts **4/92**), **7** supplied (the circulation and the component count moving the readouts by
   **0.000E+000**, the labelling **3.680E-001**, the free room **2.183E-002** — all moving the update by **0** — while
   the step moves it by **2.500E-001**, the tick by **5.000E-001** and the link set by **1.200E+000**) and **3**
   **ABSENT** (the memory channel, the vector sector, the unified action). **13 stacked rank measurements all leave the
   rank at 96** — an increase of **ZERO**, the **maximum state-space rank obtainable from all surviving structures
   together being 96** — **because a supplied structure's effect is a VECTOR INSIDE the state space**, so it can add a
   **parameter** dimension to the description but no state direction; and exactly **ONE** candidate is a structure the
   evolution takes as an **ARGUMENT** (the **link set**), while the step is its **COEFFICIENT** and the tick its
   **INDEX**. **The reconstruction agrees:** **4 of 11** quantities rebuild the state in **closed form** (worst
   **2.776E-016**), and of the rest **1** is obstructed by a **scale**, **1** by a **kernel dimension** (**92**), **4**
   by a measured **movement** (largest **1.200E+000**) and **1** by **absence** — the **kind named**, because a count is
   not a magnitude. **So the verdict is CLOSED — rank 1**, and the three closures G_093 named are **ABSENT rather than
   generated**, which keeps the verdict about the **surviving sector** and not about completeness. **And G_103 asked the
   question underneath all six** — **are the six negatives measurements about AT, or artefacts of reading AT as a
   NETWORK?** — refusing both ontologies in advance: each surviving structure measured against two numbers (does it
   consume the wiring, and at what **range**) and each assumption **removed** with its residual measured. **18
   structures: 0 NETWORK-LIKE, 6 FIELD-LIKE, 7 BOTH, 5 NEITHER.** The **BOTH** rows consume **no wiring** (the pointwise
   maps and set functionals) and are available to **either** reading; the FIELD-LIKE rows are exactly the ones that
   consume the wiring, and every one at **radius 1**. **The substrate is informationally identical for both readings** —
   the order names the links with **0.000 bits**, the links name the order only up to **192** dihedral relabellings
   (**7.585 bits**, confirmed by **exhaustion** on the 8-ring at **16 = 2N**) — and **no node is distinguished** (one
   vertex orbit). **No path is read:** a shortcut from **24 hops to 1** moves **0 of 8 readouts**. **The assumption count
   decides it:** NETWORK **6 supplied / 3 used / 3 unused** (a path, an orientation — **0 of 96** stored bits — and a
   transport rule, numerator **0.000E+000**); FIELD **3 / 3 / 0** with **no field-only row at all**. **The field reading
   predicts 7 of 7** of the six findings from the law's own properties, and the network reading's complements are
   refuted by the same numbers. **So the verdict is FIELD**, the closure is **ontology-neutral** (rank **96** either
   way) with **2 of 3** absences **entailed by the state's arity**, and the ring is a **DISCRETISATION** whose hop is
   the unsupplied lattice spacing. Referee test: **a surviving structure that reads a distance** (radius > 1 **with** a
   wiring residual), which would make it NETWORK-LIKE and the verdict **HYBRID** — or **an observable that reads the
   flux**, which would give the direction a cost.

  G_080 also **answered** the question that previously stood here ("is connectivity a consequence of the theory or an
  input to it?"): **an input**, at the level of the allowed primitives, with both alternatives (derived, emergent)
  refuted by measurement rather than by argument.


## Reclassified Solved Problems

- **"Is AT a network?" — ANSWERED for the surviving sector: it is a FIELD (G_103).** Neither ontology was assumed;
  the class was computed from each structure's **wiring sensitivity** and **support radius**. **0 of 18** surviving
  structures is network-like, the network reading supplies **6** assumptions and leaves **3 unused** against the field
  reading's **3 / 3 / 0**, the substrate is **informationally identical** for both (the order names the links with
  **0.000 bits**; the links name the order up to **192** coordinate relabellings), and the field reading predicts
  **7 of 7** of G_097–G_102's findings while the network reading's complements are refuted by the same numbers. **The
  six negatives are therefore artefacts of the network framing, not of measurement.** Scope: the surviving
  gravity/clock sector only — the spectral and matter fingerprints, which fix the count **96**, are **not** re-derived
  here. The remaining open part is **not** "which ontology" but **the lattice spacing**, which G_097 recorded as
  unsupplied.

- **"What is the surviving theory in field language?" — ANSWERED: a SCALAR DIFFUSION FIELD (G_104).** The
  reconstruction uses no new primitive. **One real scalar** (96 components, rank 96, kernel 0, total 96, **1**
  conserved direction, **0** vector indices, **0** history arguments); **1** variable, **5** derivatives, **7**
  observables, **1** equation, **2** sampling structures and **3** absent closures over **19** rows (**18**
  independent). The three named "fields" — the potential, the rate kernel, `g00` — are **one number in four
  variables** (closed-form residuals **0.000E+000** and **2.220E-016**); the orientation field and the row called
  "the flux" are the **same first difference**; the row called "the acceleration field" is **0.5 L A**, a **second**
  difference; and the conserved current is the **density flux** `J = −D∇ρ`, not the potential flux (**3.331E-001**
  residual). The law is a **linear, symmetric, mass-conserving diffusion** (imaginary symbol **1.417E-013**, mean
  residual **1.110E-016**, energy change **−7.917E-005**, derived range **0 ≤ ε ≤ 1/2**, with an advection control
  that the diagnostic **does** see: antisymmetry **0.500**, imaginary symbol **1.000**). The continuum limit is
  **second order**; the ring is a **DISCRETISATION**; **15 of 15** previous negatives are field predictions. The
  field reading also records **two naming defects** in G_103 (the "acceleration" row is a Laplacian; the "flux" row
  is a duplicate and not the current) without changing its verdict, and **two refutations**: the physical-space
  reading fails on **d = 3** against a **1-D** coordinate, and the relativistic reading fails on the **parabolic**
  law. What remains open is listed in G_104 §8: **h**, **D**, the dimension mismatch, the coordinate's identity, the
  topology, the source, the action, the count 96, the clock form and the non-local observables.

- **"Does the gravity/clock sector act back on the evolution and oppose diffusion?" — REFUTED: NO BACKREACTION
  (G_105).** The six surviving quantities — `A`, `K`, `g00`, the clock rate, the orientation field and the physical
  acceleration — are **readings of ρ**: **0** enter the evolution directly, **0** indirectly, **6** are
  observational. Varying each at fixed ρ through its own free convention changes Q by **1.527E-001** (A),
  **1.739E-002** (K), **1.368E-001** (g00), **1.170E-001** (clock), **2.138E-003** (orientation) and
  **3.268E-002** (acceleration), and changes the evolution by **0.000E+000** in every case; the feedback path
  `ρ → Q → evolution` is broken at the second arrow. The only live functional channel is `ρ → J → evolution`, the
  field's **own density flux**. The dynamical signatures are absent: the update's anti-diffusion coefficient is
  **0.000E+000**, a localized peak's width² grows as **4.5 + 0.499998 t** with its height falling **0.500 → 0.128**,
  the update's kernel is **1-dimensional** (the constants; **0** non-constant stationary profiles), and removing any
  Q changes evolution, energy decay, spreading and conservation by **0** while the detector control would have seen
  **1.35E-002 … 1.31E-001**. The audit also records a **defect**: the centred acceleration's direct rank is **94/2**
  (the stencil also annihilates the Nyquist mode on an even ring), not the **95/1** G_104 had inherited from the
  forward difference; G_104's structure table is corrected. A backreaction would require a new source, a state-
  dependent coefficient, transport, memory or a second field — all of them absent.

- **"Can the surviving field carry non-constant information indefinitely?" — REFUTED: UNSTABLE (G_106).** The
  update's mode factor is exactly `μ_k = cos²(πk/96)` at **ε = 0.25**, so every one of the **48** real non-constant
  modes (over **95** state dimensions) decays; the slowest is k = 1 with factor **0.998929**, rate **1.071E-003**
  per tick and characteristic time **933.609** ticks. **Zero-decay non-constant modes 0, asymptotically persistent
  0, bounded-decay plateaus 0.** Four independent metrics agree: L2 **4.157 → 9.268E-005**, variance **1.800E-001
  → 8.948E-011**, fundamental amplitude **6.000E-001 → 1.338E-005**, information **9.464E-002 → 4.474E-011** by
  **10 000** ticks, while Shannon entropy rises to the uniform maximum `ln 96 = 4.564348`. The attractor is the
  uniform state, **one per conserved total**, with **0** non-constant fixed points; a localized peak reaches residual
  **8.854E-013** after **30 000** ticks. Memory falls as `exp(−m)`: **3.677E-001 / 4.540E-005 / 3.720E-044 / 0**
  at **1 / 10 / 100 / 1000** characteristic times. Eight admissible states evolved to convergence give max pairwise
  distance **1.246E-012**, **1** distinguishable state per total and **0** non-constant states, while a 1-unit total
  difference remains separated by **1.021E-001**: the state's only surviving datum is the conserved mean, **one real
  number**. **A defect is recorded:** the **6.273E-013** residual at **100 000** ticks is the catastrophic-
  cancellation floor of differencing values near 1 (the analytic decay is **1E-47**), **12 orders** below the initial
  signal and absent at 10 000 ticks; it is a precision artifact, not a persistent mode. The conserved mode is stable;
  the non-constant field is not a memory.

- **"Does any surviving open structure contain a stability source?" — REFUTED: NO STABILITY SOURCE FOUND (G_107).**
  The six candidates are the **memory channel** (ABSENT, G_093), **mode locking** (CLOSED — a locked mode **is** the
  occupancy), the **theta sector** (a SEPARATE sector, ρ-inert, G_011/G_094), the **vector sector** (ABSENT and
  unavailable on the ring, E_004), the **unified action** (ABSENT, G_093) and the **empty-cell regime** (a REGIME,
  G_078). **Every one has 0 surviving degrees of freedom**; the hypothetical arity is **480** components (memory 96
  + theta 96 + vector 288), all new structure. Against the actual update: **0** non-decaying non-constant modes,
  **0** stationary non-constant states, **0** bounded non-constant attractors and a **retention gain of 0.000E+000**
  for all six (baseline **4.540E-005** after 10 characteristic times). The **detector control** (eigenvalues −1 and
  0) yields **1 / 1 / 1**, so the zeros are measurements, and the **counterfactual** conserved datum yields
  **1 / 1 / 1** with a **field gain of 0** — an independent number is not the field. The stationary test is direct:
  kernel **1**, smallest non-zero symbol **4.282E-003**, a localized peak has `max |U| = 1.052E-001`, and an empty
  cell fills in **one step** (minimum **0.5**). The reduction test changes nothing for the six and moves by
  **1.052E-001** for the link-set and step controls. **The earliest surviving stability source is NONE**; the
  earliest **open** candidate is the **memory channel**, and it is absent, its coefficient is free (G_095), and it
  cannot stop the diffusion without exactly the backreaction G_105 refuted.

- **"Can the surviving G-sector support a persistent observer?" — REFUTED: OBSERVER IMPOSSIBLE (G_108).** The
  minimal observer is a **distinguishable non-uniform state**: one bit in the fundamental mode, `A = 1 + 0.6cos`,
  `B = 1 − 0.6cos`, both positive, same total **96**, separated by L2 **8.314**, at a **1e-9 relative** resolution.
  **The observer lifetime is 19 347 ticks** (**20.7** characteristic times) at the slowest rate **1.071E-003** per
  tick (τ = **933.609**); the bit measures **8.318E-009** at the line, memory **1.000E-009**, the clock contrast
  **4.002E-010** and the family spread **8.318E-009**. **Memory** is **1 / 3.677E-001 / 4.540E-005 / 7.581E-010 /
  1.509E-013** at 0 / 1 / 10 / 21 / 100 characteristic times (the last is the arithmetic floor; analytic
  **3.72E-044**). **The clock is not periodic:** its contrast falls **4.427E-001 → 4.002E-010** and the update's
  maximum imaginary symbol is **1.417E-013**, so there is no oscillation — only a monotone transient whose rate is
  a constant after convergence. **After 30 000 ticks** the state is uniform (residual **6.273E-013**), with total
  **96**, Shannon **ln 96** and information **0**; **1** independent survivor (the mean), **5** uniform images of it
  and **0** non-uniform survivors. A **transient** observer exists for about **2×10⁴** ticks; a **persistent** one
  does not — and a number is not an observer. A defect is recorded: the rounded lifetime is one tick short of
  `ln(1e9)/r₁`, so the measured bit is **0.05 %** above the line, and the 100τ retention is the cancellation floor.

- **"Is persistent Difference required by the AT primitives themselves?" — ANSWERED: CONSISTENT (G_109).** The
  surviving definition is **D_039**: **Difference IS DISTINGUISHABILITY** — the act of distinguishing one state from
  another, a property of the **state space**; **QG_007** records that its **quality** survives removal of the count
  normalization because the **95 states remain distinct**. The audit therefore separates the **capacity** — **95**
  non-constant directions with kernel **1**, **invariant** — from the **content** — excess L2 **4.157E+000 →
  6.273E-013**. **Actualization** is the total update map `T(ρ) = ρ + εLρ`, defined on **5** sampled states and the
  **identity** on the uniform state to **0.000E+000**: a fixed point is a valid transition, so the primitive is
  defined with zero content (the update magnitude falls **2.569E-003 → 0**). The **Spectrum** is **96** modes in
  **49** distinct real eigenvalues at **1e-12**; the canonical state occupies **3** complex modes (k = 0, 1, 95) and
  the uniform state **1** (k = 0) — the occupation changes, the spectrum does not. In the asymptotic state all three
  primitives are defined: Difference capacity **95** / content **0**, Actualization the identity, Spectrum **96**
  modes / **1** occupied. **Primitive survival: 3 of 3. Consistency: 5 of 5.** The alternative reading — Difference
  as the occupation contrast — is **refuted** by D_039/QG_007; what decays is the derived **information**, not a
  primitive. **AT remains self-consistent after complete diffusion.**

- **"Does the surviving theory contain a reason the field is not already at equilibrium?" — REFUTED: INITIAL
  CONDITION ONLY (G_110).** **8** non-equilibrium quantities all decay — excess **4.157E+000 → 6.273E-013**,
  variance **1.800E-001 → 4.098E-027**, Dirichlet energy **3.700E-002 → 8.994E-028**, information **9.464E-002 → 0**,
  non-constant occupied modes **2 → 0**, clock contrast **4.427E-001 → 5.818E-014** — and no quantity prevents
  convergence. **9** candidate injection mechanisms are enumerated (source **ABSENT**, memory **ABSENT**, vector
  **ABSENT**, locking **CLOSED**, external forcing **FORBIDDEN**, coefficient **RATE**, link set **OPERATOR**, maps
  **READING**, initial state **INPUT**): **0 PRESENT**, total injection **0.000E+000**. The uniform state is the
  **unique fixed point** (kernel **1**), globally asymptotically stable (slowest factor **0.998929 < 1**, perturbation
  **1.132E-014** after 1000 ticks). The classification is **DERIVED departures 0, ASSUMED 1, EMERGENT 0,
  BOUNDARY/INPUT/ABSENT 4**: the theory's own derived initial condition is the **uniform** state (**QG227**) and the
  count is an initial datum (**G_080**), so a non-uniform current state is an added datum. The reduction test
  identifies the initial non-uniformity as the **only** removal that removes the departure (the link set and step
  freeze it; the lattice, maps and absent source change nothing). **Internal explanation count: 0.** The success
  criterion is not met; all departures from equilibrium are assumed initial conditions.

- **"Does any surviving structure preserve information beyond the field itself?" — REFUTED: INFORMATION ABSENT
  (G_111).** Eight quantities are inventoried. The pointwise maps are **invertible** — ρ, A, K and g00 all rank
  **96** with kernel **0** — so they carry the state's information and no more; the orientation field is rank **95**
  (kernel **1**); the readouts are rank **4** (kernel **92**); the mode occupancy is an invertible DFT. The **operator
  spectrum** is static but carries **0 state information** at every time: it is a property of the ring, not a function
  of the state. **Retention:** every state-derived content is at the arithmetic floor after **30 000** ticks at the
  same slowest rate **1.071E-003** — ρ **4.157 → 6.273E-13**, A **1.562 → 2.091E-13**, K **1.477 → 2.093E-13**,
  g00 **2.839 → 4.180E-13**, orientation **1.069E-1 → 1.414E-14**, readouts **4.807E-1 → 1.259E-13**. **Compression:**
  the invertible maps lose **0** directions, the orientation **1**, the readouts **92**. **Operations:** selection is
  present but lossy; the only filtering is the evolution itself; **error correction and memory are absent**. **The
  information rank never exceeds the state's own 96**; the reduction test changes the state information by **0** for
  every removal. **The only surviving information is the conserved mean** — one real number, part of the field, not a
  store. The success criterion is not met; every information measure is a function of ρ and decays with it.

- **"Is the diffusion law fundamental or effective?" — ANSWERED: EFFECTIVE (G_112).** The surviving G readouts are
  explained by `∂ₜρ = D∂ₓ²ρ`, but the law supplies **none** of its own inputs. **11** inputs are required and **0**
  are derivable from diffusion: ε (**BOUNDARY**, G_095), h (**BOUNDARY**, G_097), N = 96 (**BOUNDARY**, G_103), the
  initial state (**ASSUMED**, G_080/G_110), the clock law (**BOUNDARY**, G_073–G_079), the spectral fingerprints
  (**BOUNDARY**, QM_007–QM_011), the link set (**BOUNDARY**, G_101/G_102), d = 3 (**BOUNDARY**, M_013), the topology
  (**BOUNDARY**), the source (**ABSENT**, G_011) and the unified action (**ABSENT**, G_093) — **8 BOUNDARY, 1 ASSUMED,
  2 ABSENT**. The six named inputs all fail: two valid coefficients give μ₁ **9.991E-001** and **9.989E-001**; the
  continuum equation has no h; the equation converges at N = 48 (residual **1.067E-013**) and N = 192
  (**3.698E-012**); the derived initial state is **uniform**; the clock map is not in the operator (G_105); the
  fingerprints are an input. **11 inputs against 6 outputs** (ratio **1.83**). Assuming diffusion is fundamental gives
  an explanatory coverage of **6 of 12** structures (**0.500**); the unexplained rows are exactly the inputs. The
  reverse test finds a minimum missing structure of **4** items for the law (tick, step, link set, h) and **9** for
  the full sector. The microscopic dynamics is the **actualization tick**, which the theory does not derive. The law
  is exact within the sector and not self-contained: **EFFECTIVE**.

- **"What is the minimal microscopic rule behind the diffusion field?" — ANSWERED: UNIQUE MICRODYNAMICS
  (G_113).** The minimal rule is the **three-point symmetric conservative average**
  `ρ'ᵢ = bρᵢ₋₁ + (1−2b)ρᵢ + bρᵢ₊₁`, applied once per tick, with **0 < b ≤ 1/2** and the continuum limit
  **D = bh²/τ**. The eight inputs split **2 MICROSCOPIC RULE** (ε, the link set), **2 COARSE GRAINING** (h, N) and
  **4 BOUNDARY CONDITIONS** (topology, initial state, clock law, fingerprints). **Hidden state: 0**; free coefficient
  **1**; coarse scales **2**; substrate **1**; state **96**. A **deterministic** rule is **sufficient**; a
  **stochastic** rule is **not required** (the surviving update has no noise; the 1/√⟨N⟩ scale is not dynamical). The
  form is **unique**: **1** admissible form, **1** same family (the nearest-neighbour average is b = 1/2), **3**
  refuted alternatives (spectral cutoff non-local and non-positive, biharmonic non-positive and unstable, identity
  D = 0) and **0 inequivalent forms**. Different parameter triples with the same D — (0.20,1,1) and (0.05,2,1), both
  **0.2** — are a **coarse-graining degeneracy**, not a different rule. The coefficient and the scales are boundaries.

- **"Can the primitives derive the unique microscopic rule?" — ANSWERED: BOUNDARY (G_114).** The primitives derive
  **four of the five structural properties**: conservation (**Difference**, QG_007), positivity (**Difference**), and
  symmetry and constant coefficients (**Spectrum**). They do **not** derive **locality** — no primitive forbids a
  non-local symmetric conservative update — and they do not select the **coefficient**. A symmetric circulant
  conservative positive matrix on 96 cells has **49** first-row values minus one row-sum constraint = **48** free
  parameters; the nearest-neighbour assumption (c_k = 0 for k ≥ 2) reduces the family to **1** (b), and fixing b
  leaves **0**. The reduction confirms it: removing conservation gives **49**, symmetry **95**, locality **48**,
  positivity **48** (with an unbounded range), the coefficient **1**, the tick **0**. The **derivable fraction** is
  **4 of 5 structural properties (0.800)** but **0 of 49 numeric parameters**. **Uniqueness survives only conditional
  on the locality assumption**; the unique rule contains information the primitives do not supply.

- **"Can the primitives derive locality?" — ANSWERED: LOCALITY BOUNDARY (G_115).** Six surviving notions of
  separation are enumerated — the cyclic hop distance (the labelling), the graph distance (the link set), the spectral
  mode index (a global Fourier label, not a spatial separation), the correlation length of ρ (state-dependent), the
  support radius (the coordinate, G_103) and the automorphism orbit (one orbit of 96, transitive) — and **0 are
  derived**. **No primitive distinguishes near from far:** Difference distinguishes states, Actualization is an event,
  Spectrum is global, and all three are permutation-invariant. The family dimensions make the cost explicit:
  **4560** (symmetric doubly stochastic, N(N−1)/2) with the primitives alone; **48** with translation invariance;
  **1** with nearest-neighbour locality; **0** with b fixed. The nearest neighbours cost **96 links**, and the labelled
  cycle is one of **95!/2** labelled 2-regular graphs — **490.7 bits**. **None of conservation, positivity, symmetry or
  the spectrum implies locality:** the all-to-all average and the next-nearest stencil are non-local rules that
  satisfy all of them, and the spectrum does not determine the adjacency. The reduction coverage is **1.0000** with
  locality, **1/48 = 0.0208** without it and **1/4560 = 0.0002** without translation invariance. The derivable fraction
  of the locality information is **0**: locality is independent information.

- **"Can adjacency be reconstructed from spectrum alone?" — ANSWERED: ADJACENCY DERIVED (G_116).** The cycle's full
  spectrum (96 eigenvalues with multiplicities) reconstructs the Laplacian row by inverse DFT with residual
  **1.124E-014** and connection set **{+1, −1}**. The **isospectral count for the cycle is 1**: T_003/T_004 give
  cycle R = **1.0000** (60 graphs at n = 6, **0 degenerate**) and prove the circulant D96 spectrum bijective with the
  connection set via the IDFT; general graphs are not rigid (**4** isospectral pairs at n = 6 among 32 768 graphs,
  720 degenerate). **Eigenvalues only** (49 values) give a residual of **4.082E-002** — close because the mirror
  modes carry the same values, but not exact — and **multiplicities only** carry no values (residual **1.0**); the
  **mode structure** reconstructs exactly. Against G_115's **490.7** required bits, the spectrum recovers **483.1**
  bits (**0.9845** of the labelled information; **1.0** of the unlabelled adjacency), the remaining **7.585** bits
  being the **192**-element dihedral labelling gauge. **Caveat:** the rigidity is special to circulant structure, not
  generic (T_004: ALL R = **0.9780**, bipartite R = **0.9652**); the verdict applies to the surviving ring.

- **"Can the fingerprints be derived from the primitives?" — ANSWERED: FINGERPRINTS BOUNDARY (G_117).** Of the **14**
  surviving fingerprints **5** are DERIVED (the zero mode from Difference's conservation, the reflection pairing from
  its exchange symmetry, the positivity of the symbol from Actualization, `tr L = 2|S|N`, the k² law from the
  operator's order), **5** EMERGENT (the level count **45**, the free room **51**, the signature **1, 2×42, 5, 6**, the
  maximum level **15.837372**, the fold at channel **11**), **3** BOUNDARY (the shell set, the trace **1152**/shell count
  **6**, the coefficient **D = 91**) and **1** ASSUMED (the level tolerance **1e-9**). **All five derived properties
  hold for 63/63 masks**, so the primitive reduction of the family is **zero** — a derived property is universal, and a
  universal property is not a fingerprint. The independent content is the shell weights: `log₂ 63 = 5.977` bits under
  the stated 0/1 assumption, with the **49** free real levels as functions of it. The record pins the mask only
  jointly: the level count leaves **9** masks (**3.170** bits), the trace leaves **1**, the full spectrum leaves **1**.
  The removal test places the load: adjacency returns from the full eigenvalue multiset (**1.124E-014**), not from the
  eigenvalues without multiplicities (**4.082E-002**) or the multiplicities without values (**1.0**), and returns with
  the shell mask **removed** — so **G_116's ADJACENCY DERIVED is conditional on this boundary**. The only removal that
  breaks the nearest-neighbour rule is the **zero mode**, the one fingerprint that carries a law rather than a number.

- **"Can the shell mask be derived from the primitives?" — ANSWERED: SHELL BOUNDARY (G_118).** Five genuine primitive
  constraints (conservation, exchange symmetry, positivity, real non-negative weights, mode completeness) hold for
  **63/63** masks: **zero exclusions**, **0 of 5.977** bits derivable. A sixth constraint would bite — the step-0.25
  stability bound is **8.0** and **42** masks (the native one at **15.837372** included) exceed it — and it is
  **vacuous**, because the evolution operator is the three-point stencil (G_113) and is mask-free. The family is cut by
  **data**: level count 45 → **9** masks, trace 1152 → **1**, mode-indexed spectrum → **1**; with real weights it is a
  **6**-dimensional cone. **Correction of G_116:** the masks **{1}** and **{5}** share one eigenvalue **multiset** to
  **1.07E-014** (5 is a unit of ℤ₉₆), and there are **φ(96) = 32** units giving **16** distinct undirected connection
  sets `{±u}`, all isospectral with the cycle — so **no function of the multiset determines the adjacency**, the
  multiset's isospectral count is **16** and not **1**, and G_116's derivation holds for the **mode-indexed** spectrum
  (what its code used). **Reach:** the recorded mode table changes **62** times; adjacency, locality, dynamics and
  observables change **zero** times — the 5.977 bits are a kinematic bookkeeping device.

- **"Do the shell-mask bits carry physical information?" — ANSWERED: GAUGE INFORMATION (G_119).** Of the **13** surviving
  claims **9** are mask-sensitive and **2** are observable-typed (the clock rate and the redshift) and **no claim is
  both** — the intersection is empty. A counterfactual one-tick update built from the mask's own symbol changes the
  state for **62 of 63** masks, so the mask *could* move the dynamics and does not (the operator is the three-point
  stencil, which the singleton reproduces exactly); the probe is stated, because the count is probe-dependent (peak
  **62**, alternating **39**, near-uniform **0**). The quotients: by the observables, the dynamics and the adjacency
  each **1 class / 0.000 bits**; by the level count **14** (**3.807**); by `(coefficient, fold)` **63** (**5.977**,
  injective); by the multiset **62** (**5.954**); by the labelled table **63** (**5.977**). The ladder resolves the bits
  to **EFFECTIVE** — real, non-redundant, unobservable — and the binary verdict to **GAUGE**.

- **"Does the theory derive the existence of an actualization step?" — ANSWERED: ACTUALIZATION BOUNDARY (G_120).**
  **14** surviving references name a tick (**3** the step itself, **4** per-tick rates, **4** tick counts, **2** limits)
  and exactly **1** class is tick-free: the readouts. Replacing the update by the identity leaves **15 of 27**
  structures — the static sector exactly — and **flips five verdicts**: G_106 UNSTABLE→STABLE, G_108 OBSERVER
  IMPOSSIBLE→POSSIBLE, G_111 INFORMATION ABSENT→PRESENT, G_110 INITIAL CONDITION ONLY→NO EQUILIBRIUM, G_105
  spreading→none. The theory's negative results are therefore **step-conditional**, not structural. Neither primitive
  supplies the step: **Difference** is sign-symmetric (b = ±0.25 both conserve the mean; two signs admissible, none
  chosen) and **Spectrum** is static (a rate needs the unit τ, boundary since G_112); **only Actualization** does, by its
  own content — **1 of 3**. The step's unique information is **1 bit of existence + the coefficient + an unbounded
  index**, with **0.000** of it derivable and **15/27 = 0.556** of the structures surviving without it.

- **"What is the minimal mathematical content of Actualization?" — ANSWERED: ACTUALIZATION OPEN (G_121).** With no
  locality and no diffusion assumption, Actualization separates into **four independent parts** — step existence
  (**1 bit**), the update rule (the operator), the coefficient (a real), the iteration count (an unbounded integer) — and
  the **17** surviving consequences split **2** needing no step, **3** any non-identity step, **7** a specific step and
  **5** repeated steps. The primitives force exactly symmetry, conservation and positivity, i.e. the symmetric doubly
  stochastic matrices with `N(N−1)/2 = 4560` free weights — **and the identity is a member**, so a null update is not
  excluded. Every collapse is an input: **4560 → 48** (translation invariance) **→ 1** (locality, **~491 bits**, G_115)
  **→ 0** (the coefficient, G_114). Measured across the admissible grid: **τ spans 25.4 → 4670.0 ticks (factor 184)**
  while the asymptotic count stays **1** for every admissible member — the freedom is in the rates. So **G_113's
  uniqueness is conditional on locality**, and the derivable fraction is **2/17 = 0.118** of the consequences and
  **0.000** of the weights. Note the same inequality that was vacuous on the shell mask (`ε λ_max ≤ 2`, G_118) is
  binding here, where it is the positivity of the diagonal.

- **"Do the surviving primitives require change at all?" — ANSWERED: CHANGE NOT REQUIRED (G_122).** Change is defined as
  a non-zero one-tick displacement (**0.000E+000** for the identity, **2.500E-001** for the sector's step). **10** items
  could require it and **0** do; the sharpest is Difference's **content**, *preserved exactly* by the identity
  (**7.071E-001** at t = 0 and at t = 1000) and decayed **44×** by the step (**1.594E-002**), while its capacity **95**
  is invariant (G_109) — the changing operator is the one that destroys Difference. **0 of 3** primitives require change
  (Difference is a relation, Spectrum is operator data, Actualization admits the identity). **6** requirements, **0**
  violations under the identity and **0** under the step. With no updates ever: **15 of 27** structures, **0**
  violations, **96** conserved modes — consistent, complete for the readout sector, empty of dynamics. The cost is **12**
  structures and **5** verdicts: content, not consistency. **New open item: why any step occurs at all.**

- **"Can AT derive a quantized radial energy flux causing gravity and a measurable directional light-speed
  asymmetry?" — ANSWERED: FAILURE (G_123).** What exists is a **density** current (mass residual 0, continuity 0) whose
  energy decays **62.5 %/tick** — not an energy flux; J is linear and unbounded (no 0..1 fraction); ΣJ = **0**
  identically and the law is reflection-covariant (no direction; the asymmetric state has **0** reflection centres); the
  flux is a **continuum** (11/11 and 101/101 samples; spacing 5E-2→5E-3) and the only quantum is the **holonomy phase
  2π/96**; the **gravity-coupling gain at fixed ρ is 0.000E+000** (K, g00, 1+z pointwise in ρ — G_105); and the one-way
  light-speed asymmetry is **COORDINATE** (a synchronization shift moves it by ±2f′ while the round trip 2/K = 1.747161
  is invariant and symmetric): the synchronization-independent effect is **ZERO**. Removing flux, direction or
  quantization loses **0** observables. Classification: **6 DERIVED / 3 ABSENT / 2 ASSUMED / 1 COORDINATE**.

- **"Why three generations?" — REMOVED from open problems.**

Reason:

QG138 derives

familyCount =
floor(log2(ωmax/ωmin)) + 1

and explains the observable 3-family sector.

## Generation Count

Status: LARGELY DERIVED

Origin:

Observable-sector octave quantization.

Key Results:

- QG135: family index emerges from intra-sector octave structure
- QG137: family count follows effective size N/K
- QG138: familyCount = floor(log2(ωmax/ωmin)) + 1 (fundamental)

## Mass Hierarchy

Status: PARTIALLY DERIVED

Origin:

- QG140: mass hierarchy amplification
- QG141: spectral-density exponent origin
- QG149: sector exponents from occupation-weighted access (supersedes QG147 fit)
- QG150: mode access from isospin selection
- QG154: neutrino sector neutral-charge origin

Chain:

octave structure
→ mode density
→ hierarchy exponents
→ occupation-weighted mode access
→ sector hierarchies


## Key Open Problems

- "Why three generations?" → REMOVED (solved: QG138 derives familyCount = floor(log2(ωmax/ωmin)) + 1).
- "Generic fermion hierarchy origin" → REMOVED (largely derived: QG140/141 spectral-density amplification; QG149 occupation-weighted access; QG154 neutrino neutral-charge origin).
- "Origin of lepton hierarchy" → REPLACED by "Sector-dependent hierarchy amplification."

Open Questions:

- current working hypothesis: the minimal base is Difference → Actualization → Spectrum → Physics; Q-events and the rest of the network hierarchy are downstream realizations, and the V2.0 audit pass classifies the first-peak 5/4 factor as a documented FIT (QG297, removable QG289, no mechanism) — only ℓ₁ carries it while peak ratios are pure spectral correspondences; dimensional observables still require imported calibration anchors (v, m_e, and standard unit conversion), so units are fixed by measurement/convention rather than derived from the spectrum; N=96 is inevitable within the accepted structural class (period-3 seed, Z2 half-shift, three-family octave window), but a global proof excluding every conceivable alternative closure remains open; the ResearchY QG_008/QG_009 audits pin the state-space finiteness: finite N is a BOUNDARY required only for the AT uniform-reference information observable chain (I_occ = KL(ρ‖uniform), ΩΛ), while a CONVERGENT infinite state space is internally consistent for normalization, realized entropy (geometric ρ_k = (1−r)r^k gives Σρ = 1 and H = 2.0 bits), measurement, geometry, and gravity — the first genuine failure of infinite N is the uniform reference (no normalized uniform measure exists on a countable set), refining the "information breaks first" reading of QG_008; and QG_010 RESOLVES the finiteness question in the observable direction: observability itself requires finite distinguishability (the measurement event M_001 is a finite act with finite information capacity log₂(N_obs), M_004 — an infinite observable alphabet would need log₂(N) → ∞ bits per event), so the OBSERVABLE state space is DERIVED-finite while the underlying state-space finiteness remains BOUNDARY (QG_008); and QG_011 CLOSES the chain: finite event resolution is DERIVED from Actualization's discreteness (an event is one tick Δθ = 2πk/N, D_041, producing one outcome M_001) — the final remaining boundary is the discreteness of the actualization tick itself (canonical structure); and the S_001 capstone synthesis reconstructs the whole theory as ONE object — the count density ρ (Difference → Distinguishability → event → spectrum → complex state → ρ → {Information, Geometry}), with measurement as its readout face and gravity as its geometric face; final boundary set = 5 canonical inputs (R_001) + 3 structural (QG_008/009/011), deepest single boundary = the discrete tick; and the G_001–G_011b gravity-source chain now closes the SOURCE question from both sides: ρ is the source of gravity (G_001) and NOTHING in the theory is the source of ρ (G_011 — five of the seven candidate quantities are exact functions of ρ and the two that are independent of it, phase and synchronization, are exactly ρ-inert to 1e-15), yet ρ is completely controllable in the control-theoretic sense (the hold-drive s = (I − W)ρ* is count-neutral, unique and finite in every direction), so the missing ingredient is an IMPORTED source rather than a handle; the same operator is the suppressing term (G_006/G_007, with the derived range 0 ≤ d ≤ ½ IDENTICAL to the CFL stability bound of the explicit scheme, G_011b), the realised band is set by the Poisson counting law (G_005, Δlnρ ≤ 4.8867e-6) and not by entropy, energy or any thermodynamic cost, and the laboratory realisation (G_011b) is PRACTICAL as dynamics, ASTROPHYSICAL as a clock/gravity readout, and REFUTED as a bench metric effect because AT's prediction for any real mass arrangement is exactly Newton's; and G_012 supplies the group's FIRST ACTUATOR — a three-point, count-neutral, primitive-free INCREMENTAL LOCAL FEEDBACK (s = ρ − Wρ) that freezes ANY density configuration exactly (the closed loop is the identity, so it is the unique non-trivial member of its three-point family), yet is MARGINAL (a memory with no restoring force) so it can hold a configuration but never create one, while every creating channel is excluded: the restoring family is limited to the smoothest mode (λ ≤ 1 − μ_1), compact masks are spectrally smooth (HighKShare ≤ 2.8666657e-7·D_high/w_1²), phase locking is exactly ρ-inert even locally, and the driven lattice and any non-equilibrium steady state are the MEDIUM rather than the source (a NESS is *defined* by s = (I − W)ρ*).
- the authoritative frontier catalog is now the QG295–QG300 closure run: QG296 reconstruction completes the QG223–295 map, QG297 isolates the 5/4 exception, QG298 resolves the first peak, and the remaining frontier is primarily experimental — P1 106 GeV, P2 0νββ, P3 ladder; no gravity item remains
- CORRECTION OF RECORD (V2.0 audit pass): the QG298/QG299 "5/4 = structural boundary projection (occ₀ + zero_mode)/occ₀" reading is REJECTED — that identity is a label identity without a mechanism (the same standard used to reject Bekenstein 1/occ₀ = 1/4); the registry classifies 5/4 as FIT (QG297, removable QG289). This supersedes the QG298 DETERMINATION and the QG299 "R4 5/4 CLOSED" entry; see Docs/Research/ATQG_AUDIT_MILESTONE_V20.md
- P1 (106 GeV) status after QG199: PENDING — window 99–114 GeV neither confirmed nor excluded; 95 GeV cluster = 91.19 rung; new 152 GeV excess = 151.98 rung (P3, not P1); HL-LHC decisive
- sector ladder (P3) after QG200/QG201: 12 rungs audited — CONFIRMED 3 (SM anchors Z/H/t), SUPPORTED 1 (151.98 = ~152 GeV excess, MODERATE SUPPORT alignment 2.80σ, 1-in-386), PENDING 8, none falsified
- the anti-fit reaudit (QG214) confirms the methodology is clean: QG190-213 added 3 PRE-REGISTERED + 1 REGISTRY LOCK + 20 PREDICTION, zero retro-fit/overfit; RETRO-FIT=2 (QG140/146), OVERFIT=1 (QG147) still correct; risk confined to the fitting era QG140-148
- the QG closure audits culminated: QG215 PARTIAL QG → QG219 EFFECTIVE QG (after QG216/218: amplitude magnitude + complex structure) → QG221 NEAR-COMPLETE QG (after QG220: phase θ = 2πk/N derived) → QG223 COMPLETE QG (after QG222: native metric dynamics; ψ adjudicated as an ontological boundary + tensor-sector question, NOT a blocker); QG224 confirms MONOGRAPH READY (7/7 readiness checks, paper outline generated); QG225 verifies the phase derivation DAG is ACYCLIC (226 nodes, 1349 forward edges, no cycles, 10 correction annotations only); MONO001 assembles the complete 18-chapter monograph structure (161 distinct phases referenced); MONO003 runs a hostile-referee objection audit — STRONG (38/50 closed, 12 partial, 0 open, no FATAL survives); QG226 TOE audit: PARTIAL TOE (6.5/10); QG227 derives the INITIAL CONDITIONS (uniform critical state ρ_k = 1/K — INITIAL-CONDITION ORIGIN); QG228 derives the INFORMATION CONTENT (I = ln K − H = KL(ρ‖uniform) > 0 — INFORMATION ORIGIN); QG229 cosmology closure audit: PARTIAL COSMOLOGY (2.0/6); QG230 derives Λ (LAMBDA ORIGIN); QG231 derives STRUCTURE FORMATION (STRUCTURE ORIGIN); QG232 parameter completeness audit: PARTIAL COMPLETE (37 parameters: 29 derived / 8 partial / 0 open); QG233 remaining parameter closure audit: 6 of 8 partials resolved, remaining exact gaps = Ω_Λ and Ω_m; QG234 derives the COSMOLOGICAL DENSITY FRACTIONS (FRACTION ORIGIN — Ω_Λ = I_occ/ln K = 0.6839 (0.12%), Ω_m = 0.3161 (0.26%)) — every fundamental parameter is now DERIVED or a documented BOUNDARY; QG235 external TOE checklist audit: on GENERIC TOE requirements 23 DERIVED / 1 COMPATIBLE / 6 PARTIAL / 1 OPEN (74.2% derived, 83.9% weighted) — MISSING: Inflation; QG236 inflation necessity audit: PARTIAL INFLATION — all five motive problems are SOLVED BY AT, the epoch is REPLACED; QG237 CMB spectrum origin: PARTIAL ORIGIN — n_s = 0.96497 (0.007%) DERIVED with running = 0; QG238 acoustic peak origin: PARTIAL ORIGIN — ℓ₁ = 220.48 (0.008%), r₂₁ = 2.4368 (0.035%), r₃₁ = 3.6965 (0.058%) derived from the D96 octave hierarchy; QG239 formula selection audit: 1 UNIQUE (Λ scaling) / 3 PREFERRED / 2 RETRO-SELECTION RISK (n_s, acoustic peaks); QG240 cosmology blind reproduction: BLIND SUCCESS — n_s, ℓ₁, ℓ₂/ℓ₁, ℓ₃/ℓ₁ recomputed from D96 quantities alone, max dev 0.058%; QG241 TOE closure audit: NEAR-COMPLETE TOE (8.5/10 — 6 DERIVED / 2 PARTIAL / 2 BOUNDARY / 0 OPEN); QG242 SM dynamics audit: the gauge SYMMETRY is DERIVED (QG161) but the gauge DYNAMICS (Lagrangian, vertices, propagators) is HOSTED/OPEN; QG243 gauge dynamics origin: PARTIAL ORIGIN — the interaction dynamics IS the D96 generator action, QED/weak/strong equations derived; QG244 Lagrangian origin: LAGRANGIAN ORIGIN — L = −(1/4)F^aF^a + iψ̄γ^μD_μψ − mψ̄ψ derived from the D96 generator algebra + actualization-flow energy; QG245 Higgs Yukawa audit: SM DYNAMICS NOT COMPLETE — Higgs field PARTIAL (collective scalar QG84/169), fermion mass VALUES DERIVED but the mechanism (m_f = y_f·v) PARTIAL, Yukawa interaction OPEN, Higgs potential OPEN — these are the exact remaining SM dynamics components; the theory is complete within the minimal hierarchy (Difference → Actualization → Spectrum → Physics) as a QG theory, and a near-complete TOE

