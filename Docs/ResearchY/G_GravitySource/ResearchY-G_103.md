# ResearchY-G_103 — Network versus Field Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_103_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/NetworkVersusFieldAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_103`) · **Verdict:** **FIELD**

---

## Question

AT has been read as a **network**: nodes, links, paths, adjacency, transport over connections. Six audits then measured,
one after another, that the surviving structure does not have what a network is supposed to have — transport (G_097,
G_098), a direction (G_098), an actuated orientation field (G_099, G_100), more than one degree of freedom (G_101) or
any internal generation of a second one (G_102).

> **Are those six negatives measurements about AT, or artefacts of reading AT as a network?**

**Constraints:** neither ontology is assumed. Every count is on the **96-cell ring alone**; the **cubic substrate is
forbidden**; **no new primitive, field, source term, topology axiom, action, Lagrangian, carrier or coordinate** is
introduced. The surviving structure is **reinterpreted, not extended**. **Prefer refutation.**

---

## Answer

**FIELD.** The surviving structure is a **scalar field on a periodic coordinate**. The network vocabulary describes an
**interpretation** of it, and the three objects that vocabulary requires — a path metric, a link orientation and a
transport rule — are **supplied and unused**.

| Required output | Measured |
|---|---|
| **Network dependency table** | **0** of **18** surviving structures is NETWORK-LIKE |
| **Field dependency table** | **6** FIELD-LIKE · **7** BOTH (consume no wiring) · **5** NEITHER (the substrate and the absent closures) |
| **Assumption count** | NETWORK **6** supplied / **3** used / **3 unused** · FIELD **3 / 3 / 0** |
| **Closure impact** | rank **96** under either reading, difference **0** — the closure is ontology-neutral; **2 of 3** absences are entailed by the state's arity |
| **Substrate information** | the order determines the links exactly (**0.000 bits**); the links determine the order up to **192** automorphisms (**7.585 bits** of coordinate gauge) |
| **Path requirement** | a shortcut from **24 hops to 1** moves **0 of 8** readouts; the deepest read of any readout is **1 hop** |
| **Ring status** | **DISCRETISATION** — **6 of 8** readouts are sampling-invariant, **2** scale as `h^p` |
| **Recommended ontology** | **FIELD** |

---

## 1. The surviving structure inventory (task 1)

The class is computed from two measurements — does the structure **consume the wiring**, and at what **range** — so no
row is a declaration.

- **Support radius:** one cell is perturbed at a **1e-6 relative** step and the structure recomputed; the largest hop
  distance at which anything moves above a **1e-9** detection rule is the range it reads.
- **Wiring sensitivity:** `max |structure(ring) − structure(no links at all)|`.

| structure | form | comps | radius | wiring | class |
|---|---|---|---|---|---|
| the state (the occupation) | state | 96 | 0 | 0.000E+000 | BOTH |
| the potential map `A = (1/d) ln ρ` | map | 96 | 0 | 0.000E+000 | BOTH |
| the rate kernel `K = exp(A)` | map | 96 | 0 | 0.000E+000 | BOTH |
| `g00 = −ρ^(2/d)` | map | 96 | 0 | 0.000E+000 | BOTH |
| the clock rate `ρ^(1/d)` | map | 96 | 0 | 0.000E+000 | BOTH |
| the acceleration field | functional | 96 | **1** | **1.069E-003** | **FIELD-LIKE** |
| the orientation field (signed difference) | functional | 96 | **1** | **1.635E-002** | **FIELD-LIKE** |
| the excess over the flat background | functional | 96 | 48 | 0.000E+000 | BOTH |
| the total count (conserved) | functional | 1 | — | 0.000E+000 | BOTH |
| the flux's divergence (the update's value) | functional | 96 | **1** | **2.569E-003** | **FIELD-LIKE** |
| the flux (the transport's own variable) | functional | 96 | **1** | **1.635E-002** | **FIELD-LIKE** |
| the update law (the Laplacian action) | operator | 96 | **1** | **2.569E-003** | **FIELD-LIKE** |
| the surviving readouts (8 functionals) | functional | 8 | **1** | **1.069E-003** | **FIELD-LIKE** |
| the link set (the adjacency) | substrate | 96 | — | 0.000E+000 | NEITHER |
| the coordinate (the cell index) | substrate | 96 | — | 0.000E+000 | NEITHER |
| the memory channel · the vector sector · the unified action | absent | 0 | — | 0.000E+000 | NEITHER |

**0 NETWORK-LIKE · 6 FIELD-LIKE · 7 BOTH · 5 NEITHER**, out of 18.

The **BOTH** rows are the structures that consume **no wiring at all** — the pointwise maps and the set functionals.
They are available to either reading, which is exactly why the classification cannot be accused of being rigged for the
field: it hands seven of the eighteen rows to "either". The **FIELD-LIKE** rows are precisely the ones that consume the
wiring, and **every one of them consumes it at radius 1** — the finite-difference stencil.

**The two most network-flavoured objects classify as FIELD-LIKE.** The **flux** — the transport's own variable — is a
first difference (radius 1) read by **0** observables; the **update law** is the second difference (radius 1). A network
that had a flux would have it as an *edge* variable with a *path* semantics; here it is `J = −∇ρ`, a local current.

---

## 2. The two dependency tables

### 2.1 Network dependencies (task 2)

| network primitive | required by a surviving result? | measured |
|---|---|---|
| **nodes** | **no — no node is distinguished** | the orbit of cell 0 under the dihedral maps is **96 of 96** cells: one vertex orbit, so a site's individuality is its coordinate |
| **links** | **as a stencil only** | the update's wiring sensitivity is **2.569E-003**, and removing the wiring entirely is the only way to change it |
| **adjacency as independent information** | **no** | the cyclic order determines the link set with **0 links different** and **0.000 bits**; the link set determines the order only up to **192** automorphisms |
| **path structure** | **no** | shortening cells 36–60 from **24 hops to 1** moves **0 of 8** readouts by **0.000E+000** |
| **transport over links** | **no** | the first moment of the update is **0.000E+000** on the localised pattern over 8 ticks; the transport numerator is **0.000E+000** |
| **orientation per link** | **no** | **0 of 96** stored links carry an orientation |

**The information result refutes the reading on which "adding links adds structure."** The order determines the
adjacency exactly (`0.000` bits) and the adjacency determines the order only up to the cycle's **192** automorphisms
(`7.585` bits) — and the **192** are exactly the dihedral relabellings that a choice of coordinate absorbs (origin and
sense). Confirmed by **exhaustion** on the 8-cell ring: `8! = 40 320` permutations give **16 = 2N** automorphisms. So
the network substrate and the field substrate carry **the same physics**, and neither ontology can claim the substrate.

### 2.2 Field dependencies (task 3)

| field structure | present? | measured |
|---|---|---|
| **one scalar per site** `ρ(x)` | **yes** | 96 components, one value per cell |
| **local gradients** `∂ρ` | **yes** | the signed first difference, radius 1, wiring **1.635E-002** |
| **a local evolution** `∂ₜρ = ε∇²ρ` | **yes** | radius 1, wiring **2.569E-003**, symbol `−(2 − 2cos k)` |
| **a coordinate** | **yes** | relabelling moves the readouts by **7.218E-001** |
| **a rate** | **yes** | one tick moves the state by **6.423E-004** |
| **observables as local functionals of ρ** | **yes** | **6 of 8** readouts are index-free; the other **2** read a one-hop stencil |

**Every surviving result is expressible as a local functional of one scalar field.** That is the answer to task 3, and
it is a measurement: the **6** FIELD-LIKE structures are exactly the ones that consume the wiring, all at radius 1, and
the **7** BOTH structures consume none.

---

## 3. The assumption count (task 6)

Each assumption is **removed** and its residual measured. An assumption with residual **0** is *supplied and unused* —
cost without benefit.

| assumption | ontology | dim | removal residual | used |
|---|---|---|---|---|
| the neighbourhood relation (the stencil) | shared | 1 | **1.200E+000** | yes |
| the coordinate order (the labelling) | shared | 1 | **7.218E-001** | yes |
| the rate at which the law is applied | shared | 1 | **6.423E-004** | yes |
| a path structure (a distance between distant sites) | **network-only** | 1 | **0.000E+000** | **NO** |
| an orientation per link (which way a transfer goes) | **network-only** | 97 | **0.000E+000** | **NO** |
| a transport rule (which transfer happens) | **network-only** | 1 | **0.000E+000** | **NO** |

**NETWORK: 6 supplied, 3 used, 3 unused. FIELD: 3 supplied, 3 used, 0 unused.** There is **no field-only assumption**
— a measured zero, not an omission — because the field reading's chain (`state → local gradients → evolution`) is
**carried entirely by the three shared rows**.

The difference between the two readings is therefore **exactly the network chain's extra links**, and every one of them
measures zero use:

- **path** — costs a metric on the substrate and buys **0** readouts while the diameter of **48** hops is read by
  nothing;
- **orientation** — the substrate stores **0 of 96** bits, so the reading must supply the bit itself; G_099 measured an
  added bit as buying **0** observables and reducing **0** degeneracy;
- **transport** — the ratio is **0** and G_101 measured removing the transport operator as costing **0** readouts and
  **0** update.

---

## 4. Which negatives are artefacts of the network reading (tasks 4 and 5)

The two readings make **opposite** predictions about the same measured numbers, so the six negatives become
**discriminating evidence** rather than deficits. Each prediction below is **computed from a property of the law**, and
each measured value comes from a **different** construction.

| finding | audit | measured | the FIELD reading predicts | agrees |
|---|---|---|---|---|
| the pattern's centroid shift | G_097 | 0.000E+000 | 0.000E+000 — `Σ i (Lρ)_i = 0` by summation by parts | yes |
| the growth law of the width | G_097 | 2.500E-001 | 2.500E-001 — a diffusive field obeys `width² = 2εt` | yes |
| the transport/diffusion ratio | G_098 | 0.000E+000 | 0.000E+000 — the operator's asymmetry is 0 | yes |
| the orientation bits supplied | G_098/099 | 0.000E+000 | 0.000E+000 — **0 of 96** stored links carry a bit | yes |
| the automorphisms the law preserves | G_099 | 1.920E+002 | **192** — an isotropic second difference | yes |
| the conserved directions | G_101 | 1 | **1** — the divergence form; zero modes `1`, smallest non-zero symbol **4.282E-003** | yes |
| the rank a candidate can add | G_102 | 0.000E+000 | **0** — the maximum rank is the state's own | yes |

**7 of 7.** The network reading's prediction for each row is the **complement** — non-zero drift, a stored orientation,
an asymmetric operator, more than one degree of freedom — and **every complement is refuted by the same measurement**.

> **So G_097–G_102 are not artefacts of measurement. They are artefacts of the *network framing*: under the field
> reading they are not missing structures, they are the theory's kinetic term and its field content, measured.**

Two further measurements make the point sharper.

**The seam.** The centroid is a **coordinate** quantity, and on a linear index the identity `Σ i (Lρ)_i = 0` carries a
boundary term `N(ρ_0 − ρ_{N−1})`: the audit measures **0.000E+000** on the localised pattern and **1.233E-001** on the
global cosine. This is G_098's "the transport measure does not survive its own coordinate" appearing as arithmetic.

**The two "gradients" are one differential order apart.** Sampling the same continuum profile at `N = 24, 48, 96, 192`
gives a measured exponent `p` in `value ∝ h^p`:

| readout | N=24 | N=96 | N=192 | ratio | exponent |
|---|---|---|---|---|---|
| the source acceleration of the field | 6.389E-002 | 1.634E-002 | 8.178E-003 | 0.500 | **0.999** |
| the gradient (acceleration) along a link | 4.415E-003 | 2.760E-004 | 6.901E-005 | 0.250 | **2.000** |

The readout named *"the source acceleration of the field"* is a **first difference** (`p = 1`) — `−∇A`, the acceleration
of the Newtonian claim. The readout named *"the gradient (acceleration) along a link"* is a **second difference**
(`p = 2`), because the object it computes, `−mean_j (A_j − A_i)`, is the **degree-normalised graph Laplacian**.
**Under the network reading that object reads idiomatically as "average the differences along the links" — a gradient.
Under the field reading it is visibly a Laplacian.** This is the one place where the field vocabulary exposes a defect
the network vocabulary hides.

---

## 5. The closure impact

| object | under the field reading | under the network reading | difference |
|---|---|---|---|
| maximum state-space rank | **96** | **96** | **0** |
| independent coordinates beyond the state | 1 | 1 | 0 |
| scalar components per cell | 1 | 1 | 0 |
| vector components in the state | **0** | 0 | 0 |
| history arguments the law takes | **0** | 0 | 0 |

**The closure does not move.** A 96-cell network and a 96-point field have the same state space, so G_102's rank-1
result is **ontology-neutral**. What moves is its **meaning**: *"one independent coordinate"* is *"one field"*, and
G_101's own warning — one degree of freedom is not one number — is the field reading's content.

**Two of the three absences G_093 named are entailed by the state's own arity, not missing.** The state is **one scalar
per cell**, so **no vector index exists** and no vector sector can exist; the law takes **0 history arguments**, so no
memory channel can exist. **2 of 3 entailed, 1 genuinely open** (the unified action).

And the one genuinely missing unit converts from one problem into another, known one: G_097's *"the link's length is
supplied by nothing"* is, under the field reading, **the lattice spacing** — the standard input of any discretisation,
and exactly the quantity a continuum limit would supply.

---

## 6. The ring's status (task 7)

**DISCRETISATION — of a periodic 1-D coordinate; the hop is the lattice spacing.**

The same continuum profile `1 + 0.6 cos 2πx` sampled at `N = 24, 48, 96, 192` and read at the same continuum point
gives **6 of 8** readouts **invariant to 1e-9** and **2** scaling as `h^p` with the exponent measured above. So the
gravity sector **cannot see the sampling** except through the two per-hop readouts, and those see it only through the
**spacing**.

The ring is therefore **not a physical graph**: its adjacency is the finite-difference stencil (**0.000 bits** given the
order), its diameter of **48** hops is read by nothing, and no node is distinguished. The advisory finding — that the
*count* 96 is load-bearing for the spectral and matter sector — belongs to the QM/QG fingerprints, which this audit
**does not re-derive and does not quote**; within the G sector the sampling is unobservable, which is why the answer is
*discretisation* rather than *physical structure*.

---

## Defects found while building this audit

1. **A cell-indexed radius applied to a scalar readout measured the ring's diameter.** `SupportRadius` pairs an output
   component index with a perturbed cell index, so for a **scalar** readout it computed the distance from component
   `0` to cell `j` — reporting **48** for every aggregate. That read the readout *"the source acceleration of the
   field"* — a **maximum over the field** — as a **path**, and a single such row was enough to flip the **final verdict**
   from FIELD to HYBRID. Fixed by measuring the readout's **support set** and its radius against its own **named
   sites**; the scalar case never enters the radius helper.
2. **A two-site readout measured against one of its sites reports their separation.** The two-site redshift read cells
   12 and 24, so a radius measured to cell 12 read **12** — the coordinate again. Fixed by measuring to the **nearest**
   named site, which is what makes "reads two values, not the distance between them" a measurement.
3. **The orientation field was copied from the averaged object.** The first draft used the same averaged directed
   difference as the acceleration field, which is the Laplacian. Corrected to the **signed first difference** G_099
   defines — and the correction is what made defect 4 visible.
4. **"The drift is zero for every ρ" was refuted by the audit's own instrument.** `Σ i (Lρ)_i = N(ρ_0 − ρ_{N−1})` on a
   linear index, so the identity holds only for a state whose excess vanishes at the seam: **0.000E+000** on the
   localised pattern and **1.233E-001** on the global cosine. The audit now **reports the seam term** rather than
   claiming a universal zero.
5. **The "gradient along a link" is a second difference.** Measured `p = 2.000` against `p = 0.999` for the true first
   difference. The object is `−mean_j (A_j − A_i)`, the degree-normalised Laplacian; the name and the operator differ
   by one differential order and by one factor of the lattice spacing.
6. **A "gradient" readout whose peak is sampled, not stationary.** The source acceleration's exponent is **0.999**
   rather than 1.000 because the field's maximum is attained near `cos s = −0.6`, which the sampling grid does not hit;
   the residual is **4.295E-004** and is attributed to the sampling of the peak, not to the law.
7. **The network ontology is asserted, not computed — and G_027 cannot see it.** A live scan of `AT.Core` finds **100**
   literal-returning boolean methods in files whose **code** names a network, including
   `NetworkPrimitiveAudit.OneNetworkPrimitive() => true`, `FinalNetworkPrimitive.OneCompleteLink() => true` and
   `NetworkAngles.LinkOrientationAnglesExist() => true`. G_027 scans literal-to-verdict paths at **record construction
   sites**, so a verdict typed into a **method body** is outside its reach. The audit reports the count and excludes
   its own files (the G_033/G_035 self-scan rule).

---

## What this does and does not establish

**Establishes:** that **0 of 18** surviving structures is network-like and **6** are field-like; that every structure
that consumes the wiring consumes it at **radius 1**; that the order determines the adjacency with **0.000 bits** and
the adjacency determines the order only up to **192** dihedral relabellings; that **no node is distinguished** (one
vertex orbit); that a shortcut from **24 hops to 1** moves **0 of 8** readouts; that the network reading supplies **6**
assumptions and leaves **3** unused while the field reading supplies **3** and leaves **0**; that the field reading
predicts **7 of 7** of the G_097–G_102 findings from the law's own properties; that the closure is **ontology-neutral**
(rank 96 either way) and **2 of 3** absences are entailed by the state's arity; that **6 of 8** readouts are
sampling-invariant and the **2** that are not reveal their differential order; and that the network ontology is encoded
in **100** literal-returning methods that no existing scanner reaches.

**Does not establish** that the theory is a continuum field, or that the ring is dispensable: **96** is load-bearing for
the spectral and matter sector, which this audit does not re-derive. Nor that a **network interpretation is wrong about
the mathematics** — a cycle graph *is* the cycle's adjacency — only that the network reading's **extra** objects (path,
orientation, transport) are supplied, unused, and responsible for reading six measurements as six deficits.

**Why this is not a restatement of G_097–G_102:** those audits each measured one absence inside the network vocabulary.
This one changes the **vocabulary** and asks whether the absences survive the change. They do not: the same seven
numbers are **predictions met** under the field reading, the assumption count goes **6 → 3**, and the two ontologies are
shown to be **informationally identical on this substrate** — which is why the decision had to be made on assumption
cost and prediction, not on structure.

---

## Where it stands

**Substrate:** the canonical **96-cell ring**, cells = 96, links = `LinksOf(96, 1)`, evolution = `UpdateAt`. **Equality
rules:** **1e-12** on a computed value, **exact** where an identity holds (the uniform mode's symbol is exactly 0.0, the
stored orientation is exactly 0 bits), **1e-9** for the support-radius detection rule at a **1e-6 relative** perturbation
step, and **1e-2** for the width law, which carries the discrete correction G_097 already measured. **No spectral
quantity is quoted.** The **cubic substrate is forbidden and is not named**. No new primitive is introduced: every
object is one G_075–G_102 already measured, re-read.

**Guards:** `Y_G_033` — `without` **71 → 72**; `Y_G_035` — **103 → 104**, survives **89 → 90**. Registry entry:
**derived**.

**What would change the verdict:** a surviving structure that reads a **distance** (radius > 1 **with** a wiring
residual), which would make it NETWORK-LIKE and the verdict HYBRID; an **observable that reads the flux**, which would
give the direction a cost; an **asymmetric link set**, which would make the operator carry transport; or a **second
field** the readouts depended on.

**REFINED BY G_104 (Field Reconstruction Audit).** Two row NAMES in this audit's inventory do not survive the field
reconstruction, although its verdict does: the row called **"the acceleration field"** is exactly **0.5 L A** — a
second difference, not an acceleration (the physical acceleration is the orientation field negated) — and the row
called **"the flux"** is **bit-for-bit the orientation field**, a duplicate that is **not** the conserved current
(the current is `J = −D∇ρ`, residual **3.331E-001** against the potential flux). The headline **0 NETWORK-LIKE**
stands: both objects remain local, at radius 1. The corrected inventory, the minimal field formulation and the
continuum limit are in [G_104](ResearchY-G_104.md).
