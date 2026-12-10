# ResearchY-G_107 — Stability Source Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_107_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/StabilitySourceAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_107`) · **Verdict:** **NO STABILITY SOURCE FOUND**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field, G_105 measured that nothing acts back on it, and
G_106 measured that every non-constant mode decays (**UNSTABLE**). This audit asks the question that leaves:

> **Does any surviving OPEN structure contain the first mathematically valid source of stability?**

**Candidates:** the memory channel, mode locking, the theta sector, the vector sector, the unified action and the
empty-cell regime.

**Constraints:** no new primitives, fields or dynamics. Only structures already present in surviving documents are
used. Every count is on the canonical **96-cell ring**; the **cubic substrate is forbidden** and is not named in the
code. **Prefer refutation.**

---

## Answer

**NO STABILITY SOURCE FOUND.** Every candidate is **absent**, **closed**, a **separate sector** or a **regime**, and
every one has **0 surviving degrees of freedom**. None adds a term to the update, so none changes a decay rate, a
stationary state, an attractor or the retention.

| Output | Measured |
|---|---|
| **Stability source table** | **6** candidates; **0** surviving DOF; **0** non-decaying non-constant modes; **0** stationary non-constant states; **0** bounded non-constant attractors; retention gain **0.000E+000** |
| **Information-retention table** | baseline **4.540E-005** after 10 characteristic times; every candidate's gain **0.000E+000** |
| **DOF table** | surviving **0**; hypothetical arity **480** components (memory 96 + theta 96 + vector 288), all new structure |
| **Attractor table** | **1** uniform attractor per conserved total; **0** non-constant bounded attractors; kernel **1** |
| **Earliest surviving stability source** | **NONE** — the earliest **open** candidate is the **memory channel**, and it is **absent** |
| **Verdict** | **NO STABILITY SOURCE FOUND** |

---

## 1. The six structures and their status (task 1)

| candidate | status | surviving DOF | hypothetical arity | could preserve the field? | could carry an independent datum? |
|---|---|---|---|---|---|
| the memory channel | **ABSENT** (G_093) | 0 | 96 | **no** | yes (one number, coefficient free — G_095) |
| mode locking | **CLOSED** (G_093) | 0 | 0 | **no** | no |
| the theta sector | **SEPARATE SECTOR** (G_011/G_094) | 0 | 96 | **no** | yes (a phase datum) |
| the vector sector | **ABSENT** (G_093/E_004) | 0 | 288 | **no** | yes (a vector field's own modes) |
| the unified action | **ABSENT** (G_093) | 0 | 0 | **no** | no |
| the empty-cell regime | **REGIME** (G_078) | 0 | 0 | **no** | no |

**Mode locking is not open:** G_093 closed it because **a locked mode IS the occupancy**. **The theta sector is not a
field channel:** G_094 measured that it moves no value (the interference term is set by the phase difference) and
G_011 measured phase as exactly **ρ-inert**. **The vector sector is unavailable on the ring:** E_004 refutes the
needed 3-dimensional irrep on this substrate. **The empty-cell regime is a regime, not a structure:** every G_078
bound is conditional on it and no surviving datum probes it.

---

## 2. Degrees of freedom (task 3)

```
surviving DOF:              0
hypothetical arity:       480  (memory 96 + theta 96 + vector 288; action, locking and empty cell 0)
independent-datum carriers: 3  (memory, theta, vector — each its OWN number)
```

The hypothetical arity is a **cost**, not a resource: it would be new structure, which the constraints forbid, and
none of it is present in the surviving state (the state has **0** history arguments and **0** vector indices).

---

## 3. The stability-source table (tasks 3–5)

| candidate | non-decaying non-constant modes | stationary non-constant states | bounded non-constant attractors | capacity gain |
|---|---|---|---|---|
| all six | **0** | **0** | **0** | **0.000E+000** |
| **detector control** (eigenvalues −1, 0) | **1** | **1** | **1** | **1.000E+000** |
| **counterfactual** (a conserved datum beside the field) | **1** | **1** | **1** | **0.000E+000** |

The **detector control** proves the instrument can see persistence: a two-mode operator with eigenvalues −1 and 0
yields exactly one non-decaying, stationary, bounded mode. The surviving update yields none. The **counterfactual**
makes the decisive distinction: one conserved coordinate beside the diffusing field keeps its value, **but the
field's non-constant content still decays** — an independent number is not the field.

The stationary test is direct: the update's kernel is **1** (the constants), the smallest non-zero symbol is
**4.282E-003**, and a localized peak has `max |U| = 1.052E-001`. The **empty-cell** test is also direct: one empty
cell in a uniform background fills in **one step** (the minimum after the step is **0.5**), so an empty cell cannot
pin a non-constant configuration.

---

## 4. The information-retention table (task 2)

The baseline is the surviving field's retention after **10 characteristic times** (**9 336 ticks**):

| candidate | baseline | with the candidate | field gain | independent datum |
|---|---|---|---|---|
| memory channel | **4.540E-005** | **4.540E-005** | **0.000E+000** | 1 (its own number) |
| mode locking | 4.540E-005 | 4.540E-005 | 0.000E+000 | 0 |
| theta sector | 4.540E-005 | 4.540E-005 | 0.000E+000 | 1 (a phase) |
| vector sector | 4.540E-005 | 4.540E-005 | 0.000E+000 | 1 (a vector mode) |
| unified action | 4.540E-005 | 4.540E-005 | 0.000E+000 | 0 |
| empty-cell regime | 4.540E-005 | 4.540E-005 | 0.000E+000 | 0 |
| **counterfactual** | 4.540E-005 | 4.540E-005 | **0.000E+000** | **1** |

No candidate moves the field's retention, because none is in the law. The counterfactual's datum survives at **1**;
the field's retention is unchanged at **4.540E-005**.

---

## 5. The attractor table (task 6)

| quantity | value |
|---|---|
| attractors per conserved total | **1** (the uniform state) |
| non-constant bounded attractors | **0** |
| kernel dimension | **1** |
| smallest non-zero symbol | **4.282E-003** |

No candidate changes the kernel, so the table is invariant across all six.

---

## 6. The reduction test (task 7)

| removed | capacity change | evolution change |
|---|---|---|
| each of the six candidates | **0.000E+000** | **0.000E+000** (already absent) |
| **the link set (control)** | 0.000E+000 | **1.052E-001** |
| **the diffusion step (control)** | 0.000E+000 | **1.052E-001** |

The controls show the comparison can see a real removal. Stopping the dynamics (removing the links or setting
**ε = 0**) is **not** a stability source: it prevents decay by preventing evolution, and no structure does it.

---

## 7. The earliest surviving stability source

**Surviving sources: 0.** The earliest **open** candidate with the capacity to carry an independent datum is the
**memory channel** — and it is **absent** (G_093), its coefficient is **free** (G_095), and a conserved datum does not
stop the field's diffusion without a coupling. Backreaction is refuted (G_105), so the coupling that would make the
memory channel a source is exactly the structure the surviving sector lacks. The earliest **surviving** source is
therefore **NONE**.

**A note on the counterfactuals.** A vector field would carry its own modes and a theta phase would carry its own
angle, but neither is the scalar field's information; neither is present; and the vector sector is unavailable on the
ring (E_004). The unified action is a functional, not a state; a non-constant minimum would require a new potential
and new dynamics. The empty-cell regime is refuted by the fill test. Mode locking is closed by definition.

---

## Classification

**FINAL VERDICT: NO STABILITY SOURCE FOUND.** Six open structures; **0 surviving degrees of freedom**; **0
non-decaying non-constant modes**; **0 stationary non-constant states**; **0 bounded non-constant attractors**; **0**
retention gain. The detector control sees persistence when it exists, and the counterfactual shows that an independent
conserved datum is not the field. No surviving open structure prevents asymptotic diffusion.

**Status.** COMPLETE. Tests `Y_G_107_Tests` **9/9**. Core `AT.Core/ResearchXH/StabilitySourceAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_107.md`. Registry: added as **Derived** (`stability-source-audit`).
**Group-G count guards bumped:** `Y_G_033` without **75 → 76** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **107 → 108** with survives **93 → 94** and MinimalTimeSector
**93 → 94**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value, on the kernel and on the retention gain. The update
coefficient is **ε = 0.25**, so `μ_k = cos²(πk/N)`. **No spectral quantity is quoted.** The cubic substrate is
forbidden and is not named in the code.

**What would refute the verdict:** a candidate with a non-zero surviving degree of freedom; a non-constant mode with
factor 1; a non-constant solution of `Lρ = 0`; a retention gain; or a bounded non-constant attractor.
