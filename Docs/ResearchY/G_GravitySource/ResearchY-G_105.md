# ResearchY-G_105 — Backreaction Audit

**Group:** G (Gravity Source) · **Suite:** `AT.Tests/ResearchY/G_GravitySource/Y_G_105_Tests.cs` ·
**Core:** `AT.Core/ResearchXH/BackreactionAudit.cs` ·
**Registry:** `TemporalIndependenceAudit` (`Y_G_105`) · **Verdict:** **NO BACKREACTION**

---

## Question

G_104 reconstructed the surviving sector as a scalar diffusion field: `ρ → ρ + εLρ`, with the gravity and clock
quantities (`A`, `K`, `g00`, the clock rate, the orientation field and the acceleration) as readings of `ρ`. The
hypothesis under test is the one that would overturn that verdict:

> **Can the existing gravity/clock sector act BACK on the evolution and oppose diffusion — anti-diffusion, confinement,
> a sharpening peak, a bounded width, a non-constant stationary profile?**

**Constraints:** no new fields, primitives, source terms, memory channels, vector sectors or transport rules. Only
structures already surviving are used. Every count is on the canonical **96-cell ring**; the **cubic substrate is
forbidden** and is not named in the code. **Prefer refutation.**

---

## Answer

**NO BACKREACTION.** All six gravity/clock quantities are **observational readings of ρ**. The feedback path
`ρ → Q → evolution` is **broken at the second arrow** in every case: varying `Q` at fixed `ρ` changes the evolution by
**exactly 0**, and every dynamical signature of a backreaction is absent.

| Output | Measured |
|---|---|
| **Feedback table** | **6** quantities; **0** direct, **0** indirect; **6** observational; **6** paths broken at `Q → evolution` |
| **Coupling classification** | **NO GRAVITY/CLOCK QUANTITY REACHES THE EVOLUTION** — the only live functional channel is `ρ → J → evolution`, the field's own kinetic current |
| **Stationary profiles** | kernel **1** (the constants); **0** non-constant solutions at **1e-12**; smallest non-zero symbol **4.282E-003** |
| **Anti-diffusion** | max real symbol **0.000E+000** ⇒ coefficient **0.000E+000**; Q-variant slope change **0.000E+000** |
| **Peak-width evolution** | width² **4.500000 → 8.500000 → 20.500000 → 68.499755** at ticks 0, 8, 32, 128; slope **0.499998** against the diffusive **0.500000**; height **0.500000 → 0.128044** |
| **Reduction test** | removing any Q changes evolution / energy decay / spreading / conservation by **0.000E+000**; the detector could see **1.35E-002 … 1.31E-001**; the link-set and step controls move by **1.052E-001** |
| **Verdict** | **NO BACKREACTION** |

---

## 1. The six quantities (task 1)

| Quantity | Kind | Rank / kernel | Dynamical? |
|---|---|---|---|
| `A = (1/d) ln ρ` | pointwise map | 96 / 0 | no |
| `K = exp(A)` | pointwise map | 96 / 0 | no |
| `g00 = −ρ^(2/d)` | pointwise map | 96 / 0 | no |
| the clock rate `ρ^(1/d)` | pointwise map | 96 / 0 | no |
| the orientation field `∇A` | first derivative | 95 / 1 | no |
| the physical acceleration `−∇A` | first derivative | **94 / 2** | no |

The ranks are Jacobian ranks at G_101's rule **1e-8**. The four maps are invertible reparametrisations of ρ. The
forward orientation field loses the constant. The **centred** acceleration loses the constant **and** the **Nyquist
mode** on an even ring — a discretisation detail, not a channel. (This corrects a label G_104 inherited from G_101's
*link-averaged* object; the field reading is unchanged. See §7.)

---

## 2. Direct, indirect, or not at all (tasks 2–4)

**Direct:** the update `U(ρ) = Lρ` takes the state; it takes no `Q`. **Indirect:** the first arrow `ρ → Q` is live for
all six, but the second arrow `Q → evolution` is dead, so the composition carries nothing.

| quantity | variant at fixed ρ | ΔQ | ΔU |
|---|---|---|---|
| `A` | `d = 2` against `d = 3` | **1.527E-001** | **0.000E+000** |
| `K` | `λ = 0.5` in the G_085 map family | **1.739E-002** | **0.000E+000** |
| `g00` | scale **1.1** | **1.368E-001** | **0.000E+000** |
| clock rate | scale **1.1** | **1.170E-001** | **0.000E+000** |
| orientation | backward against forward stencil | **2.138E-003** | **0.000E+000** |
| acceleration | sign flipped | **3.268E-002** | **0.000E+000** |

Each variation is real — `Q` changes — and each is a change of an **existing free convention** (the exponent, the
kernel parameter, the scale, the stencil), not a new primitive. The evolution is bit-identical in all six cases.

**Feedback table.** `ρ → A/K/g00/clock/orientation/acceleration → evolution`: first arrow **live**, second arrow
**dead**, gain **0**. Live paths: `ρ → evolution` and `ρ → J → evolution`, where `J = −D∇ρ` is the **density flux**.
`J` is the field's own kinetic current, not a gravity/clock quantity. **Coupling classification: 0 direct, 0 indirect,
6 observational, 1 kinetic channel.**

---

## 3. Anti-diffusion, confinement, sharpening, bounded width (task 5)

The update's real symbol is non-positive everywhere, so the anti-diffusion coefficient `max(0, λ_max)` is **exactly
0.000E+000**. The localized peak `1 + 0.5 exp(−((i−48)/3)²)` evolves as

| tick | width² | height | minimum | total |
|---|---|---|---|---|
| 0 | **4.500000** | **0.500000** | 1.000000 | 98.658681 |
| 8 | **8.500000** | **0.362520** | 1.000000 | 98.658681 |
| 32 | **20.500000** | **0.233702** | 1.000000 | 98.658681 |
| 128 | **68.499755** | **0.128044** | 1.000000 | 98.658681 |

The width law is `width² = 4.5 + 0.499998·t` — the diffusive `2εt` with `ε = 0.25` to **2e-6**. The height falls, the
total is conserved, and the width is **unbounded**. **CONFINES: no. SHARPENS: no. BOUNDED WIDTH: no.** No Q variant
moves the slope (change **0.000E+000**).

---

## 4. Non-trivial stationary profiles (task 6)

`∂ₜρ = 0` is `Lρ = 0`. The kernel is **one-dimensional** — the constants — at **1e-12**; the smallest non-zero symbol
is **4.282E-003**, so **non-constant stationary solutions: 0**. A localized peak is not stationary: `max |U| =
1.052E-001`. No Q variant changes the operator, so the count is invariant under every variation.

---

## 5. The reduction test (task 7)

Removing each Q individually changes the evolution, the energy decay, the peak spreading and the conservation by
**0.000E+000**; a detector-control injection at gain **0.1** would have been seen at **1.352E-002** (`A`),
**1.145E-001** (`K`), **1.310E-001** (`g00`), **1.145E-001** (clock), **3.641E-003** (orientation) and
**3.349E-003** (acceleration). The zero is therefore measured, not blind.

The two **controls** remove structures the law *does* take:

| removed | ΔU | ΔE decay | Δwidth | Δtotal |
|---|---|---|---|---|
| the link set | **1.052E-001** | **4.855E-002** | **3.200E+001** | 0.000E+000 |
| the step ε | **1.052E-001** | **4.855E-002** | **3.200E+001** | 0.000E+000 |

The instrument sees a real removal; it does **not** see any gravity/clock quantity.

---

## 6. Why the hypothesis fails

A backreaction needs a second arrow `Q → evolution`. The surviving law has none: `U` is `Lρ`, a function of ρ alone.
The six Q are functions of ρ, so they are **downstream** of the state and cannot act on it. The only feedback that
exists is the field's own diffusive current, and it **produces** the spreading rather than opposing it. Every route a
backreaction could take is separately refuted: a state-dependent coefficient (the step is constant, G_095), a source
term (absent, G_011), a transport rule (asymmetry 0, G_098), a memory channel (0 history arguments, G_093), a vector
sector (0 vector indices, G_093), and a second field (none exists, G_101/G_102).

---

## 7. Defect found while building this audit

**The centred acceleration has a two-dimensional kernel on an even ring.** A direct Jacobian rank of the **centred**
difference `−∇A` at the **1e-8** rule gives **94 / 2**, not **95 / 1**: the stencil annihilates the constant **and the
Nyquist mode**. G_104 had inherited **95 / 1** from G_101's *link-averaged* object (which is `0.5 L A`, a second
difference, and does lose only the constant). The correction is recorded in G_104's structure table; it changes no
verdict — the acceleration remains a local, observational reading at radius 1 — and G_105 measures it directly. The
forward orientation field remains **95 / 1**.

A second, smaller point: the reduction test's **Q rows are exact zeros** because the law has no Q argument. To keep the
zero meaningful, each row carries a **detector sensitivity** — the update movement a hypothetical injection at gain
**0.1** would produce — and the controls show the instrument does respond to a real removal.

---

## Classification

**FINAL VERDICT: NO BACKREACTION.** Six gravity/clock quantities; **0** direct and **0** indirect entries into the
evolution; **6** paths broken at the second arrow; **0** anti-diffusion; **0** non-constant stationary profiles;
**0** confinement, sharpening or bounded width; **0** change under every removal. The only live functional channel is
the density flux, the field's own kinetic term.

**Status.** COMPLETE. Tests `Y_G_105_Tests` **9/9**. Core `AT.Core/ResearchXH/BackreactionAudit.cs`; doc
`Docs/ResearchY/G_GravitySource/ResearchY-G_105.md`. Registry: added as **Derived** (`backreaction-audit`).
**Group-G count guards bumped:** `Y_G_033` without **73 → 74** (this suite names no substrate token anywhere),
with-substrate 24, comment-only 6; `Y_G_035` **105 → 106** with survives **91 → 92** and MinimalTimeSector
**91 → 92**. AT.App gained a Theory Book chapter, a Research News entry and a suite-table row; AT.Book gained the
registry object. G_104's structure table was corrected for the centred acceleration's Nyquist kernel.

**Substrate and equality rules.** The canonical **96-cell ring** (D96): cells = 96, links = `LinksOf(96, 1)`,
evolution = `UpdateAt`. Equality: **1e-12** on a computed value, **1e-12** on the fixed-ρ gain and the update's kernel,
and the detector control at gain **0.1** is a **sensitivity check**, not a structure of the theory. **No spectral
quantity is quoted.** The cubic substrate is forbidden and is not named in the code.

**What would refute the verdict:** a Q that changes the update when varied at fixed ρ; a positive real symbol of the
update; a non-constant solution of `Lρ = 0`; a width² that fails to grow; or a removal that moves the evolution.
